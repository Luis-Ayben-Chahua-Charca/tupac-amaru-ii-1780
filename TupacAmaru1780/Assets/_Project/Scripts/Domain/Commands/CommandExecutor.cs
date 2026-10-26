using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Commands
{
    /// <summary>
    /// Aplica una orden ya validada y devuelve los hechos que produjo. Mover: la unidad pasa a la casilla de destino (I23: su
    /// casilla la cambia solo <see cref="UnitRoster"/>), gasta el costo del plan, queda con «tiene órdenes» y se informa con
    /// <see cref="UnitMoved"/>. Aplica exactamente el plan que la previsualización mostró (TC-MOV-09). Si el destino se ocupó
    /// entre la validación y la ejecución, rechaza sin cambiar nada. La parada por emboscada llega con US-06.
    /// </summary>
    public sealed class CommandExecutor
    {
        private const string MoveCause = "El jugador ordenó mover la unidad";

        private readonly UnitRoster _roster;
        private readonly CommandValidator _validator;

        public CommandExecutor(UnitRoster roster, CommandValidator validator)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        public CommandResult Execute(ICommand command, int turn)
        {
            if (command is MoveCommand move) return ExecuteMove(move, turn);
            throw new NotSupportedException($"No hay ejecución para la orden '{command?.GetType().Name}'.");
        }

        private CommandResult ExecuteMove(MoveCommand command, int turn)
        {
            ValidationResult valid = _validator.ValidateMove(command, out MovePlan plan);
            if (!valid.IsValid) return CommandResult.Rejected(valid.ReasonKey);

            _roster.TryGet(command.Unit, out Unit unit);
            ValidationResult moved = _roster.TryMove(unit.Id, plan.Destination);
            if (!moved.IsValid) return CommandResult.Rejected(moved.ReasonKey);

            unit.MovementLeft = plan.MovementAfter;
            unit.HasOrders = true;
            return CommandResult.Applied(new UnitMoved(turn, MoveCause, unit.Id, plan.Path, plan.Spent, plan.MovementAfter));
        }
    }
}
