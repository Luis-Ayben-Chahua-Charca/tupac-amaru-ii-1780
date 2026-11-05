using System;
using TupacAmaru.Core.Commands;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Text;
using TupacAmaru.Domain.Units;
using TupacAmaru.Presentation.Views;
using UnityEngine;

namespace TupacAmaru.Presentation.Controllers
{
    /// <summary>
    /// Orden de mover (US-05, decisión 25-10): la casilla «Mover» del panel inicia la orden pendiente (el botón y la tecla los atiende
    /// <see cref="CommandPanelController"/>, US-30, que llama a <see cref="BeginMove"/>); el primer clic izquierdo
    /// elige el destino y muestra la ruta y el costo; un segundo clic en la MISMA casilla confirma; un clic en otra casilla
    /// cambia el destino; <c>Esc</c> cancela (01 §18.1). El mensaje de la orden pendiente sale del catálogo de textos
    /// (<c>ui.order.pickTarget</c>). <see cref="BeginMove"/> y <see cref="ChooseTarget"/> son públicos para que el panel reutilice
    /// el mismo flujo.
    /// Solo traduce la entrada: planifica con <see cref="MovePlanner"/> (la misma función que la ejecución) y manda el
    /// <see cref="MoveCommand"/> por <see cref="CommandRunner"/>. Muestra la rejilla mientras la orden está pendiente.
    /// </summary>
    public sealed class MoveController : MonoBehaviour
    {
        /// <summary>Id de la acción «Mover» en <see cref="SelectionState.PendingOrder"/>; el panel de US-30 usa el mismo.</summary>
        public const string MoveActionId = "move";

        [SerializeField] private SelectionController _selectionController;
        [SerializeField] private PathPreviewView _preview;
        [Tooltip("Rejilla que se muestra mientras la orden está pendiente; opcional.")]
        [SerializeField] private GridOverlayView _gridOverlay;

        private UnitRoster _roster;
        private SelectionState _selection;
        private Faction _playerSide;
        private MovePlanner _planner;
        private CommandRunner _runner;
        private Func<int> _currentTurn = () => 0;
        private ITextProvider _texts;
        private UnitId? _orderUnit;
        private HexCoord? _target;
        private bool _gridWasVisible;

        /// <summary>Hay una orden de mover pendiente.</summary>
        public bool IsActive => _orderUnit.HasValue;

        /// <param name="currentTurn">Turno actual para los hechos que se publican; por defecto 0 hasta US-08.</param>
        public void Configure(
            UnitRoster roster, SelectionState selection, Faction playerSide, MovePlanner planner, CommandRunner runner,
            Func<int> currentTurn = null, ITextProvider texts = null)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _planner = planner ?? throw new ArgumentNullException(nameof(planner));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _playerSide = playerSide;
            if (currentTurn != null) _currentTurn = currentTurn;
            _texts = texts;
        }

        private void OnEnable()
        {
            if (_selectionController != null) _selectionController.OrderTargetClicked += OnOrderTargetClicked;
        }

        private void OnDisable()
        {
            if (_selectionController != null) _selectionController.OrderTargetClicked -= OnOrderTargetClicked;
            if (IsActive) EndOrder();
        }

        private void Update()
        {
            // Esc, o cambiar de unidad, descarta la orden pendiente en SelectionState: la vista se limpia aquí.
            if (IsActive && (!_selection.HasPendingOrder || _selection.Selected != _orderUnit)) EndOrder();
        }

        /// <summary>Inicia la orden de mover de la unidad seleccionada, si es del jugador y le queda movimiento.</summary>
        public void BeginMove()
        {
            if (_selection == null) return;
            if (!_selection.Selected.HasValue || !_roster.TryGet(_selection.Selected.Value, out Unit unit))
            {
                Debug.Log("Mover: no hay una unidad seleccionada.", this);
                return;
            }
            if (unit.Side != _playerSide)
            {
                Debug.Log($"Mover: {unit.Id} no es una unidad del jugador.", this);
                return;
            }
            if (unit.MovementLeft <= Fixed4.Zero)
            {
                Debug.Log($"Mover: {unit.Id} no tiene movimiento.", this);
                return;
            }

            _selection.BeginOrder(MoveActionId);
            _orderUnit = unit.Id;
            _target = null;
            if (_preview != null) _preview.ShowMessage(PickTargetText());
            if (_gridOverlay != null)
            {
                _gridWasVisible = _gridOverlay.IsVisible;
                _gridOverlay.SetVisible(true);
            }
        }

        /// <summary>
        /// Clic sobre una casilla con la orden pendiente: el primero muestra la ruta, el segundo en la misma casilla confirma, y
        /// uno en otra casilla cambia el destino. Un destino inválido muestra su razón y deja la orden pendiente.
        /// </summary>
        public void ChooseTarget(HexCoord coord)
        {
            if (!IsActive || !_roster.TryGet(_orderUnit.Value, out Unit unit)) return;

            MovePlan plan = _planner.Plan(unit, coord);
            if (!plan.IsValid)
            {
                _target = null;
                _preview.ShowRejected(plan.ReasonKey, coord);
                return;
            }

            if (_target.HasValue && _target.Value == coord)
            {
                Confirm(unit, coord);
                return;
            }
            _target = coord;
            _preview.Show(plan, coord);
        }

        /// <summary>Cancela la orden pendiente sin cambiar la partida.</summary>
        public void Cancel()
        {
            if (!IsActive) return;
            _selection.ClearPendingOrder();
            EndOrder();
        }

        private void Confirm(Unit unit, HexCoord coord)
        {
            CommandResult result = _runner.Run(new MoveCommand(unit.Id, coord), _currentTurn());
            if (!result.IsValid)
            {
                _target = null;
                _preview.ShowRejected(result.ReasonKey, coord);
                return;
            }
            _selection.ClearPendingOrder();
            EndOrder();
        }

        private string PickTargetText() =>
            _texts != null ? _texts.Resolve(ActionTextKeys.PickTarget) : TextTemplate.Missing(ActionTextKeys.PickTarget);

        private void EndOrder()
        {
            _orderUnit = null;
            _target = null;
            if (_preview != null) _preview.Hide();
            if (_gridOverlay != null) _gridOverlay.SetVisible(_gridWasVisible);
        }

        private void OnOrderTargetClicked(HexCoord coord, string actionId)
        {
            if (actionId == MoveActionId) ChooseTarget(coord);
        }
    }
}
