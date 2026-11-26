using System;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Mover (casilla 1 del panel). Dispone de movimiento, o falla con <c>move.noMovementLeft</c> (TC-CMD-02); sobre una casilla vale lo
    /// que dice <see cref="MovePlanner"/>, la misma función que la previsualización, la ejecución y <see cref="CommandValidator"/>
    /// (TC-CMD-09).
    /// </summary>
    public sealed class MoveAction : IUnitAction
    {
        public UnitActionId Id => UnitActionId.Move;

        public ValidationResult CanExecute(Unit unit, ActionContext context)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (unit.IsBusy) return ValidationResult.Fail(Unit.BusyReason); // TC-CMD-02 «Ocupada» (#32)
            return unit.MovementLeft > Fixed4.Zero ? ValidationResult.Ok : ValidationResult.Fail(MovePlanner.NoMovementLeft);
        }

        public ValidationResult CanTarget(Unit unit, HexCoord target, ActionContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            return Check(unit, target, context.Planner, out _);
        }

        public ICommand ToCommand(Unit unit, HexCoord target)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return new MoveCommand(unit.Id, target);
        }

        /// <summary>
        /// El movimiento de <paramref name="unit"/> a <paramref name="target"/> y el plan que se ejecutaría. Lo usan esta acción y
        /// <see cref="CommandValidator"/>: una sola comprobación.
        /// </summary>
        public static ValidationResult Check(Unit unit, HexCoord target, MovePlanner planner, out MovePlan plan)
        {
            if (planner == null) throw new ArgumentNullException(nameof(planner));
            plan = planner.Plan(unit, target);
            return plan.IsValid ? ValidationResult.Ok : ValidationResult.Fail(plan.ReasonKey);
        }
    }
}
