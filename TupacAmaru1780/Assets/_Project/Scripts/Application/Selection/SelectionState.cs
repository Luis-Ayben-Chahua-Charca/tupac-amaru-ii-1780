using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Core.Selection
{
    /// <summary>Qué pasó con un clic izquierdo sobre una casilla.</summary>
    public enum SelectionClickResult
    {
        /// <summary>Hay una unidad seleccionable en la casilla y quedó seleccionada.</summary>
        Selected,

        /// <summary>No hay nada seleccionable: se deseleccionó, como en un RTS.</summary>
        Deselected,

        /// <summary>Hay una orden pendiente: el clic es su objetivo y no cambia la selección.</summary>
        OrderTarget
    }

    /// <summary>Qué pasó con la tecla <c>Esc</c>.</summary>
    public enum SelectionEscapeResult
    {
        OrderCancelled,
        Deselected,
        Nothing
    }

    /// <summary>
    /// Estado de la selección del jugador: qué unidad está seleccionada y si hay una orden pendiente (un botón del panel
    /// pulsado que espera su objetivo). Es estado de interfaz, no de partida: no entra en <c>GameState</c> ni en el
    /// guardado, y solo lee el <see cref="UnitRoster"/>. C# puro (sin UnityEngine). Reglas (decisión 23-10):
    /// clic izquierdo en algo no seleccionable deselecciona; con una orden pendiente, el clic es su objetivo;
    /// <c>Esc</c> cancela la orden y, si no hay ninguna, deselecciona. Ver 01_GDD §18.1 y 13_Wireframes §5.
    /// </summary>
    public sealed class SelectionState
    {
        public UnitId? Selected { get; private set; }

        /// <summary>Id de la acción que espera su objetivo (lo da el panel de órdenes, US-30); <c>null</c> = ninguna.</summary>
        public string PendingOrder { get; private set; }

        public bool HasPendingOrder => PendingOrder != null;

        /// <summary>
        /// La selección cambió (<c>null</c> = nada seleccionado). Es un evento de interfaz, no un <c>DomainEvent</c>:
        /// la selección no es un hecho de la partida.
        /// </summary>
        public event Action<UnitId?> Changed;

        /// <summary>
        /// <c>Tab</c> (o «Revisar» del aviso de fin de turno) eligió la siguiente unidad sin órdenes: la cámara se centra en ella. Un clic sobre una
        /// unidad cambia la selección pero no dispara este evento. Se publica después de <see cref="Changed"/>.
        /// </summary>
        public event Action<UnitId> NextUnitSelected;

        /// <summary>
        /// Clic izquierdo sobre la casilla. <paramref name="canSelect"/> decide qué unidades se pueden seleccionar
        /// (p. ej. solo las visibles, US-06); <c>null</c> = todas.
        /// </summary>
        public SelectionClickResult OnLeftClick(HexCoord hex, UnitRoster roster, Func<Unit, bool> canSelect = null)
        {
            if (roster == null) throw new ArgumentNullException(nameof(roster));
            if (HasPendingOrder) return SelectionClickResult.OrderTarget;

            if (roster.TryGetAt(hex, out Unit unit) && (canSelect == null || canSelect(unit)))
            {
                SetSelected(unit.Id);
                return SelectionClickResult.Selected;
            }

            SetSelected(null);
            return SelectionClickResult.Deselected;
        }

        public SelectionEscapeResult OnEscape()
        {
            if (HasPendingOrder)
            {
                PendingOrder = null;
                return SelectionEscapeResult.OrderCancelled;
            }
            if (!Selected.HasValue) return SelectionEscapeResult.Nothing;

            SetSelected(null);
            return SelectionEscapeResult.Deselected;
        }

        /// <summary>
        /// Tab: selecciona la siguiente unidad del bando sin órdenes. Devuelve falso, sin cambiar nada, si no queda
        /// ninguna. Cambiar de unidad descarta la orden pendiente de la anterior.
        /// </summary>
        public bool SelectNextWithoutOrders(UnitRoster roster, Faction side)
        {
            if (roster == null) throw new ArgumentNullException(nameof(roster));
            Unit next = UnitCycle.NextWithoutOrders(roster.Units, Selected, side);
            if (next == null) return false;

            SetSelected(next.Id);
            NextUnitSelected?.Invoke(next.Id);
            return true;
        }

        /// <summary>El jugador pulsó un botón del panel: la unidad seleccionada espera el objetivo de esa acción.</summary>
        public void BeginOrder(string actionId)
        {
            if (string.IsNullOrEmpty(actionId))
                throw new ArgumentException("La orden necesita un id de acción.", nameof(actionId));
            if (!Selected.HasValue)
                throw new InvalidOperationException("No hay una unidad seleccionada para darle una orden.");
            PendingOrder = actionId;
        }

        /// <summary>La orden se ejecutó (o se descartó por otra vía): ya no espera objetivo.</summary>
        public void ClearPendingOrder() => PendingOrder = null;

        /// <summary>La unidad se retiró de la partida: si era la seleccionada, se deselecciona.</summary>
        public void OnUnitRemoved(UnitId id)
        {
            if (Selected.HasValue && Selected.Value == id) SetSelected(null);
        }

        private void SetSelected(UnitId? id)
        {
            bool same = Selected.HasValue == id.HasValue && (!id.HasValue || Selected.Value == id.Value);
            if (same) return;

            Selected = id;
            PendingOrder = null;
            Changed?.Invoke(Selected);
        }
    }
}
