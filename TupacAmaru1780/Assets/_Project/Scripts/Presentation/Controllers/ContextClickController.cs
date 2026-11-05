using System;
using TupacAmaru.Core.Commands;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Text;
using TupacAmaru.Domain.Units;
using TupacAmaru.Presentation.Views;
using UnityEngine;

namespace TupacAmaru.Presentation.Controllers
{
    /// <summary>
    /// Clic derecho contextual (US-30; 01_GDD §18.7, TC-CMD-04 y TC-CMD-07), en dos tiempos como la orden explícita: el primer clic derecho
    /// sobre una casilla <b>previsualiza</b> lo que haría la unidad seleccionada del jugador (hoy la ruta y el costo de <i>Mover</i>, según
    /// <see cref="DefaultActionResolver"/> y lo que el bando ve); un segundo clic derecho sobre la <b>misma</b> casilla confirma y lo
    /// ejecuta con el mismo <see cref="CommandRunner"/> (la ruta ejecutada es la previsualizada); un clic derecho en otra casilla cambia el
    /// objetivo. <c>Esc</c>, un clic izquierdo, cambiar de unidad o empezar otra orden descartan la previsualización sin cambiar la
    /// partida. Si no hay acción, muestra la razón sobre la casilla unos segundos. Mientras espera confirmación es la orden pendiente de
    /// <see cref="SelectionState"/> (<see cref="ContextMoveActionId"/>), igual que <c>MoveController</c>; con otra orden explícita
    /// esperando objetivo el clic derecho no hace nada. Solo traduce la entrada: no contiene reglas.
    /// </summary>
    public sealed class ContextClickController : MonoBehaviour
    {
        /// <summary>Id de la orden pendiente mientras el clic derecho espera su confirmación.</summary>
        public const string ContextMoveActionId = "contextMove";

        [SerializeField] private HexPointerInput _pointerInput;
        [SerializeField] private PathPreviewView _preview;
        [Tooltip("Segundos que se muestra la razón cuando el clic derecho no tiene acción.")]
        [SerializeField] private float _reasonSeconds = 2f;

        private UnitRoster _roster;
        private SelectionState _selection;
        private Faction _playerSide;
        private DefaultActionResolver _resolver;
        private ActionContext _context;
        private CommandRunner _runner;
        private SelectionController _selectionController;
        private ITextProvider _texts;
        private Func<int> _currentTurn = () => 0;
        private UnitId? _pendingUnit;
        private HexCoord _pendingTarget;
        private float _hideAt;

        /// <summary>Hay una previsualización esperando el segundo clic derecho.</summary>
        public bool IsPending => _pendingUnit.HasValue;

        public void Configure(
            UnitRoster roster, SelectionState selection, Faction playerSide, DefaultActionResolver resolver, ActionContext context,
            CommandRunner runner, SelectionController selectionController, Func<int> currentTurn = null,
            ITextProvider texts = null)
        {
            if (_selectionController != null) _selectionController.OrderTargetClicked -= OnOrderTargetClicked;

            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _playerSide = playerSide;
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _selectionController = selectionController != null ? selectionController : throw new ArgumentNullException(nameof(selectionController));
            if (currentTurn != null) _currentTurn = currentTurn;
            _texts = texts;

            if (isActiveAndEnabled) _selectionController.OrderTargetClicked += OnOrderTargetClicked;
        }

        private void OnEnable()
        {
            if (_pointerInput != null) _pointerInput.HexClicked += OnHexClicked;
            if (_selectionController != null) _selectionController.OrderTargetClicked += OnOrderTargetClicked;
        }

        private void OnDisable()
        {
            if (_pointerInput != null) _pointerInput.HexClicked -= OnHexClicked;
            if (_selectionController != null) _selectionController.OrderTargetClicked -= OnOrderTargetClicked;
            ClearPending();
        }

        private void Update()
        {
            // Esc, otra orden, terminar el turno o cambiar de unidad descartan la orden pendiente en SelectionState: la vista se limpia aquí.
            if (IsPending && (_selection.PendingOrder != ContextMoveActionId || _selection.Selected != _pendingUnit)) ClearPending();

            if (_hideAt > 0f && Time.unscaledTime >= _hideAt)
            {
                _hideAt = 0f;
                if (_preview != null) _preview.Hide();
            }
        }

        private void OnHexClicked(HexCoord coord, PointerButton button)
        {
            if (button != PointerButton.Right || _resolver == null) return;
            if (_selection.HasPendingOrder && _selection.PendingOrder != ContextMoveActionId) return;

            Unit unit = SelectedPlayerUnit();
            if (unit == null) return;

            ActionResolution resolution = _resolver.Resolve(unit, coord, _context);
            if (!resolution.HasAction)
            {
                ClearPending();
                ShowReason(resolution.ReasonKey, coord);
                return;
            }

            if (IsPending && _pendingUnit == unit.Id && _pendingTarget == coord)
            {
                Confirm(resolution, coord);
                return;
            }

            Preview(unit, resolution, coord);
        }

        // Un clic izquierdo mientras espera confirmación: se descarta la previsualización y el clic hace lo de siempre (seleccionar).
        private void OnOrderTargetClicked(HexCoord coord, string actionId)
        {
            if (actionId != ContextMoveActionId) return;

            ClearPending();
            _selection.OnLeftClick(coord, _roster);
        }

        private void Preview(Unit unit, ActionResolution resolution, HexCoord coord)
        {
            _selection.BeginOrder(ContextMoveActionId);
            _pendingUnit = unit.Id;
            _pendingTarget = coord;
            _hideAt = 0f;

            if (_preview == null) return;
            if (resolution.Action == UnitActionId.Move) _preview.Show(_context.Planner.Plan(unit, coord), coord);
            else _preview.Hide();
            _preview.ShowMessage(ConfirmText());
        }

        private void Confirm(ActionResolution resolution, HexCoord coord)
        {
            CommandResult result = _runner.Run(resolution.Command, _currentTurn());
            ClearPending();
            if (!result.IsValid) ShowReason(result.ReasonKey, coord);
        }

        private string ConfirmText() =>
            _texts != null ? _texts.Resolve(ActionTextKeys.ConfirmTarget) : TextTemplate.Missing(ActionTextKeys.ConfirmTarget);

        private void ClearPending()
        {
            if (!IsPending) return;

            _pendingUnit = null;
            if (_selection != null && _selection.PendingOrder == ContextMoveActionId) _selection.ClearPendingOrder();
            if (_preview != null) _preview.Hide();
        }

        private void ShowReason(string reasonKey, HexCoord coord)
        {
            if (_preview == null) return;
            _preview.ShowRejected(reasonKey, coord);
            _hideAt = Time.unscaledTime + _reasonSeconds;
        }

        private Unit SelectedPlayerUnit()
        {
            if (_selection == null || !_selection.Selected.HasValue) return null;
            return _roster.TryGet(_selection.Selected.Value, out Unit unit) && unit.Side == _playerSide ? unit : null;
        }
    }
}
