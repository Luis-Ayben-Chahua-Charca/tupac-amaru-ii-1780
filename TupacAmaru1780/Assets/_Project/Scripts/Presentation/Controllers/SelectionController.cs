using System;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Units;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TupacAmaru.Presentation.Controllers
{
    /// <summary>
    /// Conecta la entrada con la selección (TC-UNIT-04): el clic izquierdo sobre una casilla (<see cref="HexPointerInput"/>),
    /// <c>Tab</c> (siguiente unidad sin órdenes) y <c>Esc</c> (cancela la orden pendiente o deselecciona). Solo traduce la
    /// entrada: las reglas viven en <see cref="SelectionState"/>. Lee <see cref="InputAction"/>s, no <c>KeyCode</c>, para
    /// poder reasignar las teclas más adelante. No dibuja nada: el anillo de selección y las vistas de unidad son
    /// <c>SelectionRingView</c> y <c>UnitViews</c> (US-05); cada cambio se escribe también en la consola. Con una orden
    /// pendiente, el clic izquierdo se entrega en <see cref="OrderTargetClicked"/> a quien la ejecuta (p. ej.
    /// <c>MoveController</c>). Ver 11_TDD §6.20 y 13_Wireframes §5.
    /// </summary>
    public sealed class SelectionController : MonoBehaviour
    {
        [SerializeField] private HexPointerInput _pointerInput;

        private UnitRoster _roster;
        private SelectionState _selection;
        private Faction _playerSide;
        private InputAction _selectNext;
        private InputAction _cancel;

        public SelectionState Selection => _selection;

        /// <summary>
        /// El clic izquierdo cayó en una casilla con una orden pendiente: entrega la casilla y el id de la acción. Quien ejecuta
        /// la orden (US-05 mover, US-30 el resto) se suscribe; sin suscriptores solo se escribe en la consola.
        /// </summary>
        public event Action<HexCoord, string> OrderTargetClicked;

        /// <summary>Da al controlador las unidades, el estado de selección y el bando del jugador.</summary>
        public void Configure(UnitRoster roster, SelectionState selection, Faction playerSide)
        {
            Unsubscribe();
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _playerSide = playerSide;
            if (isActiveAndEnabled) Subscribe();
        }

        private void OnEnable()
        {
            _selectNext = new InputAction("SelectNextUnit", InputActionType.Button, "<Keyboard>/tab");
            _cancel = new InputAction("CancelOrDeselect", InputActionType.Button, "<Keyboard>/escape");
            _selectNext.performed += OnSelectNext;
            _cancel.performed += OnCancel;
            _selectNext.Enable();
            _cancel.Enable();
            if (_selection != null) Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
            _selectNext.performed -= OnSelectNext;
            _cancel.performed -= OnCancel;
            _selectNext.Dispose();
            _cancel.Dispose();
        }

        private void Subscribe()
        {
            if (_pointerInput != null) _pointerInput.HexClicked += OnHexClicked;
            _selection.Changed += OnSelectionChanged;
        }

        private void Unsubscribe()
        {
            if (_pointerInput != null) _pointerInput.HexClicked -= OnHexClicked;
            if (_selection != null) _selection.Changed -= OnSelectionChanged;
        }

        private void OnHexClicked(HexCoord coord, PointerButton button)
        {
            // El botón derecho es la acción por defecto (US-30); la selección solo usa el izquierdo.
            if (button != PointerButton.Left) return;

            SelectionClickResult result = _selection.OnLeftClick(coord, _roster);
            if (result != SelectionClickResult.OrderTarget) return;

            if (OrderTargetClicked != null) OrderTargetClicked(coord, _selection.PendingOrder);
            else Debug.Log($"El clic en {Describe(coord)} es el objetivo de la orden '{_selection.PendingOrder}' (nadie la ejecuta).", this);
        }

        private void OnSelectNext(InputAction.CallbackContext context)
        {
            if (!_selection.SelectNextWithoutOrders(_roster, _playerSide))
                Debug.Log("Tab: no queda ninguna unidad sin órdenes.", this);
        }

        private void OnCancel(InputAction.CallbackContext context)
        {
            SelectionEscapeResult result = _selection.OnEscape();
            if (result == SelectionEscapeResult.OrderCancelled) Debug.Log("Esc: orden pendiente cancelada.", this);
        }

        private void OnSelectionChanged(UnitId? id)
        {
            if (!id.HasValue || !_roster.TryGet(id.Value, out Unit unit))
            {
                Debug.Log("Selección: ninguna.", this);
                return;
            }
            Debug.Log($"Selección: {unit.Id} ({unit.DefinitionId}) en {Describe(unit.Position)} · {unit.Stats}", this);
        }

        private static string Describe(HexCoord coord)
        {
            OffsetCoord offset = OffsetCoord.FromHex(coord);
            return $"{offset.Col},{offset.Row}";
        }
    }
}
