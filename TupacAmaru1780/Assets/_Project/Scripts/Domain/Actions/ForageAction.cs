using System;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Forrajear ⇄ Abastecerse (casilla 5 del panel; 01 §18.7; 11 §6.22; #30). Con un Depósito propio a ≤ <c>resupplyRange</c> la casilla es
    /// <i>Abastecerse</i> (<see cref="DepotResupply"/>); si no, <i>Forrajear</i> (<see cref="ForageSystem"/>). No apunta a una casilla: se
    /// aplica con <see cref="Apply"/>.
    /// </summary>
    public sealed class ForageAction : IUnitAction, IUnitActionLabel
    {
        private readonly ForageSystem _forage;
        private readonly DepotResupply _resupply;

        public ForageAction(ForageSystem forage, DepotResupply resupply)
        {
            _forage = forage ?? throw new ArgumentNullException(nameof(forage));
            _resupply = resupply ?? throw new ArgumentNullException(nameof(resupply));
        }

        public UnitActionId Id => UnitActionId.Forage;

        /// <summary>Comida que daría forrajear donde está (la interfaz avisa con <see cref="ForageSystem.MountainZero"/> si es 0).</summary>
        public Fixed4 ForageAmount(Unit unit) => _forage.ForageAmount(unit);

        /// <summary>Si la casilla 5 es Abastecerse para esta unidad ahora.</summary>
        public bool IsResupply(Unit unit) => _resupply.IsNearDepot(unit);

        public ValidationResult CanExecute(Unit unit, ActionContext context)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return IsResupply(unit) ? _resupply.CanResupply(unit) : _forage.CanForage(unit);
        }

        /// <summary>La casilla no importa: vale lo mismo que <see cref="CanExecute"/>.</summary>
        public ValidationResult CanTarget(Unit unit, HexCoord target, ActionContext context) => CanExecute(unit, context);

        public ICommand ToCommand(Unit unit, HexCoord target) =>
            throw new NotSupportedException("Forrajear y Abastecerse no se ordenan sobre una casilla: se aplican con ForageAction.Apply.");

        /// <summary><c>action.resupply</c> junto a un Depósito propio; si no, <c>action.forage</c> (04 §12.20).</summary>
        public string NameKeyFor(Unit unit) =>
            IsResupply(unit) ? ActionTextKeys.Resupply : ActionTextKeys.NameOf(UnitActionId.Forage);

        /// <summary>Lo que hace pulsar la orden: abastece o empieza a forrajear. Devuelve la razón si no pudo.</summary>
        public ValidationResult Apply(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return IsResupply(unit) ? _resupply.TryResupply(unit, out _) : _forage.TryForage(unit);
        }
    }
}
