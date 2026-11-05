using System;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Commands
{
    /// <summary>
    /// Valida una orden con las mismas reglas que usan el panel y la IA (11_TDD §6.22): para un movimiento, la misma comprobación
    /// que <see cref="MoveAction"/> (<see cref="MoveAction.Check"/>, sobre el mismo <see cref="MovePlanner"/> que la previsualización),
    /// así lo que se muestra es lo que se acepta y se rechaza con la misma razón (TC-CMD-09). Mínimo de US-05: solo conoce
    /// <see cref="MoveCommand"/>.
    /// </summary>
    public sealed class CommandValidator
    {
        /// <summary>La orden nombra una unidad que no existe.</summary>
        public const string UnknownUnit = "command.unknownUnit";

        private readonly UnitRoster _roster;
        private readonly MovePlanner _planner;

        public CommandValidator(UnitRoster roster, MovePlanner planner)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _planner = planner ?? throw new ArgumentNullException(nameof(planner));
        }

        public ValidationResult Validate(ICommand command)
        {
            if (command is MoveCommand move) return ValidateMove(move, out _);
            throw new NotSupportedException($"No hay validación para la orden '{command?.GetType().Name}'.");
        }

        /// <summary>Valida el movimiento y entrega el plan que se ejecutaría (<c>null</c> si la unidad no existe).</summary>
        public ValidationResult ValidateMove(MoveCommand command, out MovePlan plan)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            plan = null;
            if (!_roster.TryGet(command.Unit, out Unit unit)) return ValidationResult.Fail(UnknownUnit);

            return MoveAction.Check(unit, command.Destination, _planner, out plan);
        }
    }
}
