using System;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Horses;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Montar ⇄ Desmontar (casilla 6 del panel; 01 §18.7; #34). A pie es <i>Montar</i> (<see cref="HorseRiding.CanMount"/>); montada es
    /// <i>Desmontar</i>. No apunta a una casilla: se aplica con <see cref="Toggle"/>. El clic derecho sobre un caballo suelto ensillado usa
    /// la misma regla.
    /// </summary>
    public sealed class MountAction : IUnitAction, IUnitActionLabel
    {
        private readonly HorseRiding _riding;

        public MountAction(HorseRiding riding)
        {
            _riding = riding ?? throw new ArgumentNullException(nameof(riding));
        }

        public UnitActionId Id => UnitActionId.Mount;

        public ValidationResult CanExecute(Unit unit, ActionContext context)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return _riding.IsMounted(unit) ? _riding.CanDismount(unit) : _riding.CanMount(unit);
        }

        /// <summary>Clic derecho (01 §18.7, TC-CMD-06): un caballo propio suelto y ensillado en la casilla, la suya o una vecina.</summary>
        public ValidationResult CanTarget(Unit unit, HexCoord target, ActionContext context)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return _riding.CanMountAt(unit, target);
        }

        /// <summary>La orden del clic derecho: montar el caballo de esa casilla (<see cref="MountCommand"/>).</summary>
        public ICommand ToCommand(Unit unit, HexCoord target)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return new MountCommand(unit.Id, target);
        }

        /// <summary><c>action.dismount</c> si va montada; si no, <c>action.mount</c> (04 §12.21).</summary>
        public string NameKeyFor(Unit unit) =>
            _riding.IsMounted(unit) ? ActionTextKeys.Dismount : ActionTextKeys.NameOf(UnitActionId.Mount);

        /// <summary>Desmonta si va montada; si no, monta. Devuelve la razón si no pudo.</summary>
        public ValidationResult Toggle(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return _riding.IsMounted(unit) ? _riding.TryDismount(unit, out _) : _riding.TryMount(unit);
        }
    }
}
