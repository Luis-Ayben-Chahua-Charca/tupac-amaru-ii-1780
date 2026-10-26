using System;
using TupacAmaru.Core.Commands;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Units;
using TupacAmaru.Presentation.Views;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TupacAmaru.Presentation.Controllers
{
    /// <summary>
    /// Orden de mover (US-05, decisión 25-10): la tecla de la casilla «Mover» inicia la orden pendiente; el primer clic izquierdo
    /// elige el destino y muestra la ruta y el costo; un segundo clic en la MISMA casilla confirma; un clic en otra casilla
    /// cambia el destino; <c>Esc</c> cancela (01 §18.1). La tecla es un <see cref="InputAction"/> (no un <c>KeyCode</c>), así
    /// reasignarla o añadirle otra es cambiar un solo <see cref="BeginMoveBinding"/>. <see cref="BeginMove"/> y
    /// <see cref="ChooseTarget"/> son públicos para que el botón del panel y el clic derecho de US-30 reutilicen el mismo flujo.
    /// Solo traduce la entrada: planifica con <see cref="MovePlanner"/> (la misma función que la ejecución) y manda el
    /// <see cref="MoveCommand"/> por <see cref="CommandRunner"/>. Muestra la rejilla mientras la orden está pendiente.
    /// </summary>
    public sealed class MoveController : MonoBehaviour
    {
        /// <summary>Mensaje de la orden pendiente (13_Wireframes §6, flujo de una orden explícita).</summary>
        private const string PendingMessage = "Elige el objetivo · Esc cancela";

        /// <summary>Id de la acción «Mover» en <see cref="SelectionState.PendingOrder"/>; el panel de US-30 usa el mismo.</summary>
        public const string MoveActionId = "move";

        /// <summary>Tecla de la casilla 1 del panel de órdenes (Mover), decisión 22-10. Cambiarla es cambiar esta ruta.</summary>
        public const string BeginMoveBinding = "<Keyboard>/1";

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
        private InputAction _beginMove;
        private UnitId? _orderUnit;
        private HexCoord? _target;
        private bool _gridWasVisible;

        /// <summary>Hay una orden de mover pendiente.</summary>
        public bool IsActive => _orderUnit.HasValue;

        /// <param name="currentTurn">Turno actual para los hechos que se publican; por defecto 0 hasta US-08.</param>
        public void Configure(
            UnitRoster roster, SelectionState selection, Faction playerSide, MovePlanner planner, CommandRunner runner,
            Func<int> currentTurn = null)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _planner = planner ?? throw new ArgumentNullException(nameof(planner));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _playerSide = playerSide;
            if (currentTurn != null) _currentTurn = currentTurn;
        }

        private void OnEnable()
        {
            _beginMove = new InputAction("BeginMove", InputActionType.Button, BeginMoveBinding);
            _beginMove.performed += OnBeginMovePressed;
            _beginMove.Enable();
            if (_selectionController != null) _selectionController.OrderTargetClicked += OnOrderTargetClicked;
        }

        private void OnDisable()
        {
            if (_selectionController != null) _selectionController.OrderTargetClicked -= OnOrderTargetClicked;
            _beginMove.performed -= OnBeginMovePressed;
            _beginMove.Dispose();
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
            if (_preview != null) _preview.ShowMessage(PendingMessage);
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

        private void EndOrder()
        {
            _orderUnit = null;
            _target = null;
            if (_preview != null) _preview.Hide();
            if (_gridOverlay != null) _gridOverlay.SetVisible(_gridWasVisible);
        }

        private void OnBeginMovePressed(InputAction.CallbackContext context) => BeginMove();

        private void OnOrderTargetClicked(HexCoord coord, string actionId)
        {
            if (actionId == MoveActionId) ChooseTarget(coord);
        }
    }
}
