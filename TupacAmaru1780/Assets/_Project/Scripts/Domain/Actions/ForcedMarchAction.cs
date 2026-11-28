using System;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Marcha forzada (casilla 8 del panel, decisión 28-11; 03 §6.2; #30). No apunta a una casilla: se aplica con <see cref="Apply"/> y
    /// después la unidad se mueve con <i>Mover</i>, con el movimiento extra.
    /// </summary>
    public sealed class ForcedMarchAction : IUnitAction
    {
        private readonly ForcedMarch _march;

        public ForcedMarchAction(ForcedMarch march)
        {
            _march = march ?? throw new ArgumentNullException(nameof(march));
        }

        public UnitActionId Id => UnitActionId.ForcedMarch;

        public ValidationResult CanExecute(Unit unit, ActionContext context) => _march.CanUse(unit);

        /// <summary>La casilla no importa: vale lo mismo que <see cref="CanExecute"/>.</summary>
        public ValidationResult CanTarget(Unit unit, HexCoord target, ActionContext context) => CanExecute(unit, context);

        public ICommand ToCommand(Unit unit, HexCoord target) =>
            throw new NotSupportedException("La marcha forzada no se ordena sobre una casilla: se aplica con ForcedMarchAction.Apply.");

        /// <summary>Gasta las raciones y suma el movimiento. Devuelve la razón si no pudo.</summary>
        public ValidationResult Apply(Unit unit) => _march.TryUse(unit);
    }
}
