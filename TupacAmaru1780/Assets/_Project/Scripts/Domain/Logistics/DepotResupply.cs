using System;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Logistics
{
    /// <summary>
    /// <i>Abastecerse</i> en el Depósito (03_Balance §7.1; 11_TDD §6.22, decisión 22-10; TC-RAT-08): a ≤ <c>resupplyRange</c> de un edificio
    /// propio con la habilidad <c>Resupply</c>, llena la carga hasta el tope desde la reserva de su bando y reinicia el abandono
    /// (<see cref="CommandSupply"/>). Sin costo de movimiento, 1 vez por turno y no termina el turno de la unidad.
    /// </summary>
    public sealed class DepotResupply
    {
        /// <summary>Ya se abasteció este turno.</summary>
        public const string Used = "resupply.used";

        /// <summary>La carga está llena y el abandono en 0: no hay nada que recibir.</summary>
        public const string Full = "resupply.full";

        /// <summary>La reserva no tiene Comida.</summary>
        public const string NoReserve = "resupply.noReserve";

        private readonly MapData _map;
        private readonly BuildingLocator _locator;
        private readonly FactionStockpiles _stockpiles;
        private readonly SupplyRules _supply;

        public DepotResupply(MapData map, BuildingLocator locator, FactionStockpiles stockpiles, SupplyRules supply)
        {
            _map = map ?? throw new ArgumentNullException(nameof(map));
            _locator = locator ?? throw new ArgumentNullException(nameof(locator));
            _stockpiles = stockpiles ?? throw new ArgumentNullException(nameof(stockpiles));
            _supply = supply ?? throw new ArgumentNullException(nameof(supply));
        }

        /// <summary>Si hay un Depósito propio a su alcance (entonces la casilla 5 del panel es Abastecerse y no Forrajear).</summary>
        public bool IsNearDepot(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return _locator.CanUse(_map, unit.Side, BuildingAbilityKind.Resupply, unit.Position, _supply.Settings.ResupplyRange).IsValid;
        }

        /// <summary>
        /// Si puede abastecerse ahora. En este orden: no consume, Ocupada, Depósito a su alcance, ya se abasteció, nada que recibir y
        /// reserva vacía.
        /// </summary>
        public ValidationResult CanResupply(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (!_supply.Consumes(unit)) return ValidationResult.Fail(ForageSystem.NotNeeded);
            if (unit.IsBusy) return ValidationResult.Fail(Unit.BusyReason);
            ValidationResult near = _locator.CanUse(
                _map, unit.Side, BuildingAbilityKind.Resupply, unit.Position, _supply.Settings.ResupplyRange);
            if (!near.IsValid) return near;
            if (unit.ResuppliedThisTurn) return ValidationResult.Fail(Used);
            bool hasRoom = unit.Rations < _supply.Settings.RationCapacity;
            if (!hasRoom && unit.Abandonment == 0) return ValidationResult.Fail(Full);
            if (hasRoom && Reserve(unit).Get(ResourceType.Food) <= Fixed4.Zero && unit.Abandonment == 0)
                return ValidationResult.Fail(NoReserve);
            return ValidationResult.Ok;
        }

        /// <summary>Abastece: toma de la reserva lo que cabe (o lo que haya) y reinicia el abandono. Devuelve la razón si no pudo.</summary>
        public ValidationResult TryResupply(Unit unit, out Fixed4 received)
        {
            received = Fixed4.Zero;
            ValidationResult result = CanResupply(unit);
            if (!result.IsValid) return result;

            Economy.ResourcePool reserve = Reserve(unit);
            Fixed4 room = Fixed4.Max(Fixed4.Zero, _supply.Settings.RationCapacity - unit.Rations);
            Fixed4 amount = Fixed4.Min(room, reserve.Get(ResourceType.Food));
            if (amount > Fixed4.Zero && !reserve.TrySpend(ResourceCost.None.With(ResourceType.Food, amount)))
                throw new InvalidOperationException("La reserva cambió mientras la unidad se abastecía.");

            received = CommandSupply.ResupplyFromCommand(unit, amount, _supply.Settings.RationCapacity);
            unit.ResuppliedThisTurn = true;
            unit.StartedTurnStarving = _supply.StateOf(unit) == SupplyState.Starving; // se recalcula al abastecerse (Q8, Q13)
            return ValidationResult.Ok;
        }

        private Economy.ResourcePool Reserve(Unit unit) => _stockpiles.Get(unit.Side).Resources;
    }
}
