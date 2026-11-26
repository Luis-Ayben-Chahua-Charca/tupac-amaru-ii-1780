using System;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Equipar material (casilla 7 del panel; #32, decisión 26-11 P4). Habilitada si la unidad puede cambiar su equipo
    /// (<see cref="DepotEquipping.CanChange"/>); si no, con su razón para el tooltip. No apunta a una casilla: el objeto se elige en la
    /// lista del Depósito (#33) y se aplica con <see cref="DepotEquipping.Equip"/> o <see cref="DepotEquipping.Unequip"/>.
    /// Necesita <see cref="ActionContext.Map"/>.
    /// </summary>
    public sealed class EquipAction : IUnitAction
    {
        private readonly DepotEquipping _equipping;

        public EquipAction(DepotEquipping equipping)
        {
            _equipping = equipping ?? throw new ArgumentNullException(nameof(equipping));
        }

        public UnitActionId Id => UnitActionId.Equip;

        public ValidationResult CanExecute(Unit unit, ActionContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            if (context.Map == null)
                throw new InvalidOperationException("Equipar necesita el mapa con sus pueblos en el contexto de acciones (ActionContext.Map).");
            return _equipping.CanChange(unit, context.Map);
        }

        /// <summary>La casilla no importa: vale lo mismo que <see cref="CanExecute"/>.</summary>
        public ValidationResult CanTarget(Unit unit, HexCoord target, ActionContext context) => CanExecute(unit, context);

        public ICommand ToCommand(Unit unit, HexCoord target) =>
            throw new NotSupportedException("Equipar no se ordena sobre una casilla: se elige el objeto del Depósito (DepotEquipping).");
    }
}
