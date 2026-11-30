using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Horses;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Commands
{
    /// <summary>
    /// Aplica una orden ya validada y devuelve los hechos que produjo. Mover: la unidad pasa a la casilla de destino (I23: su
    /// casilla la cambia solo <see cref="UnitRoster"/>), gasta el costo del plan, queda con «tiene órdenes» y se informa con
    /// <see cref="UnitMoved"/>. Aplica exactamente el plan que la previsualización mostró (TC-MOV-09). Si el destino se ocupó
    /// entre la validación y la ejecución, rechaza sin cambiar nada. <b>Parada por emboscada</b> (11_TDD §5.6, decisión 26-10):
    /// la validación solo usa lo que el bando ve, así que un enemigo no visto en la ruta no rechaza la orden; al ejecutar,
    /// la ruta se recorre casilla a casilla y, si la siguiente tiene un enemigo, la unidad se detiene en la última casilla libre
    /// anterior (una casilla con aliado no sirve para terminar). La emboscada termina el movimiento del turno: la unidad
    /// queda con <c>MovementLeft</c> = 0 y puede hacer las acciones que no cuestan movimiento (decisión 29-10).
    /// Montar (<see cref="MountCommand"/>, clic derecho; #34): con <see cref="HorseRiding"/> monta el caballo suelto ensillado de la casilla
    /// y se informa con <see cref="UnitLoadoutChanged"/> y <see cref="HorsesChanged"/>.
    /// </summary>
    public sealed class CommandExecutor
    {
        private const string MoveCause = "El jugador ordenó mover la unidad";
        private const string AmbushCause = "La unidad se detuvo: había un enemigo que no veía en su ruta";

        private readonly UnitRoster _roster;
        private readonly CommandValidator _validator;
        private readonly HorseRiding _riding;
        private const string MountCause = "El jugador ordenó montar el caballo";

        /// <param name="riding">Reglas de los caballos; sin ellas, <see cref="MountCommand"/> no se puede ejecutar.</param>
        public CommandExecutor(UnitRoster roster, CommandValidator validator, HorseRiding riding = null)
        {
            _riding = riding;
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        public CommandResult Execute(ICommand command, int turn)
        {
            if (command is MoveCommand move) return ExecuteMove(move, turn);
            if (command is MountCommand mount && _riding != null) return ExecuteMount(mount, turn);
            throw new NotSupportedException($"No hay ejecución para la orden '{command?.GetType().Name}'.");
        }

        private CommandResult ExecuteMount(MountCommand command, int turn)
        {
            if (!_roster.TryGet(command.Unit, out Unit unit)) return CommandResult.Rejected(CommandValidator.UnknownUnit);
            ValidationResult mounted = _riding.TryMountAt(unit, command.Target);
            if (!mounted.IsValid) return CommandResult.Rejected(mounted.ReasonKey);
            unit.HasOrders = true;
            return CommandResult.Applied(
                new UnitLoadoutChanged(turn, MountCause, unit.Id),
                new HorsesChanged(turn, Turns.TurnStep.PlayerPhase, MountCause, unit.Side));
        }

        private CommandResult ExecuteMove(MoveCommand command, int turn)
        {
            ValidationResult valid = _validator.ValidateMove(command, out MovePlan plan);
            if (!valid.IsValid) return CommandResult.Rejected(valid.ReasonKey);

            _roster.TryGet(command.Unit, out Unit unit);
            int stopIndex = StopIndex(unit, plan.Path);
            bool ambushed = stopIndex < plan.Path.Count - 1;
            IReadOnlyList<HexCoord> walked = ambushed ? Take(plan.Path, stopIndex + 1) : plan.Path;

            if (stopIndex > 0)
            {
                ValidationResult moved = _roster.TryMove(unit.Id, walked[walked.Count - 1]);
                if (!moved.IsValid) return CommandResult.Rejected(moved.ReasonKey);
            }

            Fixed4 spent = ambushed ? unit.MovementLeft : plan.Spent;
            Fixed4 left = ambushed ? Fixed4.Zero : plan.MovementAfter;
            unit.MovementLeft = left;
            unit.HasOrders = true;
            return CommandResult.Applied(new UnitMoved(
                turn, ambushed ? AmbushCause : MoveCause, unit.Id, walked, spent, left, ambushed));
        }

        // Índice de la ruta donde termina la unidad: el último si nada la frena; si no, la última casilla libre antes del
        // primer enemigo (los aliados se atraviesan, pero no se termina sobre ellos: I23). El 0 es el origen (no se mueve).
        private int StopIndex(Unit unit, IReadOnlyList<HexCoord> path)
        {
            for (int i = 1; i < path.Count; i++)
            {
                if (!_roster.TryGetAt(path[i], out Unit occupant) || occupant.Side == unit.Side) continue;

                int stop = i - 1;
                while (stop > 0 && _roster.TryGetAt(path[stop], out _)) stop--;
                return stop;
            }
            return path.Count - 1;
        }

        private static IReadOnlyList<HexCoord> Take(IReadOnlyList<HexCoord> path, int count)
        {
            var prefix = new List<HexCoord>(count);
            for (int i = 0; i < count; i++) prefix.Add(path[i]);
            return prefix;
        }
    }
}
