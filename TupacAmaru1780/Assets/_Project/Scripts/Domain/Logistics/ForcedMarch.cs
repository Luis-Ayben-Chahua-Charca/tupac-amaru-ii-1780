using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Logistics
{
    /// <summary>
    /// Marcha forzada (03_Balance §6.2; 11_TDD §6.4; TC-RAT-09; casilla 8, decisión 28-11): cuesta <c>forcedMarchCost</c> raciones de la
    /// carga y suma ese turno el <c>forcedMarchBonus</c> del movimiento total, redondeado hacia abajo a la unidad (Q7a: con 3 da +1, con 5
    /// da +2). 1 vez por turno, solo antes de moverse y con carga ≥ 2 (Q7b). Si deja la carga en 0, el bono vale todo el turno: el límite
    /// de Sin víveres solo mira cómo empezó el turno (Q13), y el abandono sube en el 1f siguiente (decisiones del humano, 28-11).
    /// </summary>
    public sealed class ForcedMarch
    {
        /// <summary>No le alcanzan las raciones de la carga.</summary>
        public const string NoRations = "march.noRations";

        /// <summary>Ya hizo marcha forzada este turno.</summary>
        public const string Used = "march.used";

        /// <summary>Ya se movió este turno: la marcha es solo antes de moverse.</summary>
        public const string AlreadyMoved = "march.alreadyMoved";

        private readonly SupplyRules _supply;

        public ForcedMarch(SupplyRules supply)
        {
            _supply = supply ?? throw new ArgumentNullException(nameof(supply));
        }

        /// <summary>Movimiento que suma la marcha forzada a esta unidad.</summary>
        public Fixed4 BonusFor(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            int quarters = unit.Stats.Movement.Quarters * _supply.Settings.ForcedMarchBonusPercent / 100;
            return Fixed4.FromUnits(quarters / Fixed4.One.Quarters);
        }

        /// <summary>En este orden: no consume, Ocupada, Forrajeando, ya la usó, ya se movió y raciones de la carga.</summary>
        public ValidationResult CanUse(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (!_supply.Consumes(unit)) return ValidationResult.Fail(ForageSystem.NotNeeded);
            if (unit.IsBusy) return ValidationResult.Fail(Unit.BusyReason);
            if (unit.IsForaging) return ValidationResult.Fail(ForageSystem.Already);
            if (unit.ForcedMarchThisTurn) return ValidationResult.Fail(Used);
            if (!unit.HasFullMovement) return ValidationResult.Fail(AlreadyMoved);
            if (unit.Rations < _supply.Settings.ForcedMarchCost) return ValidationResult.Fail(NoRations);
            return ValidationResult.Ok;
        }

        /// <summary>Gasta las raciones y suma el movimiento. Si algo falla, nada cambia.</summary>
        public ValidationResult TryUse(Unit unit)
        {
            ValidationResult result = CanUse(unit);
            if (!result.IsValid) return result;
            unit.Rations -= _supply.Settings.ForcedMarchCost;
            unit.MovementLeft += BonusFor(unit);
            unit.ForcedMarchThisTurn = true;
            return ValidationResult.Ok;
        }
    }
}
