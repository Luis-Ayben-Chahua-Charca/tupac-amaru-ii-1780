using System;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Trabajar en bucle (casilla 11 del panel; #9, decisión del humano, 26-11 P5). Con la unidad libre es <i>Trabajar</i> la casilla donde
    /// está (<see cref="WorkSystem.CanStart"/>); con la unidad trabajando es <i>Dejar el trabajo</i>, la única orden habilitada de una unidad
    /// Ocupada por trabajo en bucle. Una unidad Ocupada por una orden de fabricación se libera cancelando la orden (#32). No apunta a una
    /// casilla: se aplica con <see cref="WorkSystem.TryStart"/> o <see cref="WorkSystem.Stop"/>.
    /// </summary>
    public sealed class WorkAction : IUnitAction, IUnitActionLabel
    {
        private readonly WorkSystem _work;

        public WorkAction(WorkSystem work)
        {
            _work = work ?? throw new ArgumentNullException(nameof(work));
        }

        public UnitActionId Id => UnitActionId.Work;

        public ValidationResult CanExecute(Unit unit, ActionContext context)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return _work.IsWorking(unit) ? ValidationResult.Ok : _work.CanStart(unit);
        }

        /// <summary>La casilla no importa: vale lo mismo que <see cref="CanExecute"/>.</summary>
        public ValidationResult CanTarget(Unit unit, HexCoord target, ActionContext context) => CanExecute(unit, context);

        public ICommand ToCommand(Unit unit, HexCoord target) =>
            throw new NotSupportedException("Trabajar no se ordena sobre una casilla: se aplica con WorkSystem.TryStart o WorkSystem.Stop.");

        /// <summary><c>action.stopWork</c> si la unidad está trabajando; si no, <c>action.work</c> (04 §12.19).</summary>
        public string NameKeyFor(Unit unit) =>
            _work.IsWorking(unit) ? ActionTextKeys.StopWork : ActionTextKeys.NameOf(UnitActionId.Work);

        /// <summary>Lo que hace pulsar la orden: deja el trabajo si está trabajando; si no, lo empieza. Devuelve la razón si no pudo.</summary>
        public ValidationResult Toggle(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return _work.Stop(unit) ? ValidationResult.Ok : _work.TryStart(unit);
        }
    }
}
