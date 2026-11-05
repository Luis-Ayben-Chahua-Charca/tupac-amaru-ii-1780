using System;
using TupacAmaru.Core.Selection;
using TupacAmaru.Core.Turns;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Units;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TupacAmaru.Presentation.Controllers
{
    /// <summary>
    /// «Terminar turno» (US-08; 13_Wireframes §7, TC-TURN-02 y TC-TURN-03): el botón y <c>Espacio</c> piden terminar el turno. Si quedan
    /// unidades del jugador sin órdenes, primero avisa («Hay n unidades sin órdenes.») y deja elegir entre <b>revisar</b> (<c>Tab</c>
    /// salta a la siguiente) o <b>confirmar</b> igual; un segundo <c>Espacio</c> también confirma y <c>Esc</c> cierra el aviso. La tecla
    /// es un <see cref="InputAction"/> (no un <c>KeyCode</c>): reasignarla es cambiar <see cref="EndTurnBinding"/>. Solo traduce la entrada:
    /// el turno lo corre <see cref="TurnRunner"/>. Terminar el turno descarta la orden pendiente.
    /// </summary>
    public sealed class EndTurnController : MonoBehaviour
    {
        /// <summary>Tecla de «Terminar turno» (01_GDD §18: botón · Espacio). Cambiarla es cambiar esta ruta.</summary>
        public const string EndTurnBinding = "<Keyboard>/space";

        private TurnRunner _runner;
        private UnitRoster _roster;
        private SelectionState _selection;
        private Faction _playerSide;
        private InputAction _endTurn;
        private InputAction _review;
        private InputAction _cancel;

        /// <summary>El aviso de unidades sin órdenes está abierto.</summary>
        public bool IsConfirming { get; private set; }

        /// <summary>Cuántas unidades sin órdenes mostró el aviso.</summary>
        public int UnitsWithoutOrders { get; private set; }

        /// <summary>El jugador puede terminar el turno: el botón se deshabilita si es falso.</summary>
        public bool CanEndTurn => _runner != null && _runner.CanEndTurn;

        public void Configure(TurnRunner runner, UnitRoster roster, SelectionState selection, Faction playerSide)
        {
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _playerSide = playerSide;
        }

        private void OnEnable()
        {
            _endTurn = new InputAction("EndTurn", InputActionType.Button, EndTurnBinding);
            _review = new InputAction("ReviewUnits", InputActionType.Button, "<Keyboard>/tab");
            _cancel = new InputAction("CancelEndTurnPrompt", InputActionType.Button, "<Keyboard>/escape");
            _endTurn.performed += OnEndTurnPressed;
            _review.performed += OnReviewPressed;
            _cancel.performed += OnCancelPressed;
            _endTurn.Enable();
            _review.Enable();
            _cancel.Enable();
        }

        private void OnDisable()
        {
            _endTurn.performed -= OnEndTurnPressed;
            _review.performed -= OnReviewPressed;
            _cancel.performed -= OnCancelPressed;
            _endTurn.Dispose();
            _review.Dispose();
            _cancel.Dispose();
            IsConfirming = false;
        }

        /// <summary>El jugador pidió terminar el turno: avisa si hay unidades sin órdenes; si el aviso ya está abierto, confirma.</summary>
        public void RequestEndTurn()
        {
            if (!CanEndTurn) return;
            if (IsConfirming)
            {
                Confirm();
                return;
            }

            UnitsWithoutOrders = _runner.UnitsWithoutOrders(_playerSide);
            if (UnitsWithoutOrders > 0) IsConfirming = true;
            else Confirm();
        }

        /// <summary>Termina el turno sin más avisos (TC-TURN-03: se puede confirmar igual).</summary>
        public void Confirm()
        {
            IsConfirming = false;
            if (!CanEndTurn) return;

            _selection.ClearPendingOrder();
            _runner.EndTurn();
        }

        /// <summary>«Revisar»: cierra el aviso y salta a la siguiente unidad sin órdenes, como <c>Tab</c>.</summary>
        public void Review()
        {
            IsConfirming = false;
            _selection.SelectNextWithoutOrders(_roster, _playerSide);
        }

        /// <summary>Cierra el aviso sin terminar el turno.</summary>
        public void CancelPrompt() => IsConfirming = false;

        private void OnEndTurnPressed(InputAction.CallbackContext context) => RequestEndTurn();

        // Tab ya lo trata SelectionController (selecciona la siguiente sin órdenes): aquí solo se cierra el aviso.
        private void OnReviewPressed(InputAction.CallbackContext context) => IsConfirming = false;

        private void OnCancelPressed(InputAction.CallbackContext context) => IsConfirming = false;
    }
}
