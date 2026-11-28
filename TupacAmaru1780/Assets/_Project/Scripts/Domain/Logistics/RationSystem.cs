using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Logistics
{
    /// <summary>
    /// Paso 1e · Raciones (11_TDD §6.1 y §6.4; 03_Balance §7.1; TC-RAT-01, 02, 11). Recorre las unidades que consumen por orden de
    /// <c>UnitId</c>:
    /// <list type="bullet">
    /// <item>Abastecida (base propia o aura de la Maestra de suministros): come <c>suppliedConsumption</c> de la reserva de su bando; si no
    /// alcanza, la reserva no cambia y la unidad cuenta como Sin víveres este turno (<see cref="Unit.ShortOfReserve"/>; la reserva nunca
    /// queda negativa, I2). En el aura, además, su abandono vuelve a 0 (decisión 28-11, Q9).</item>
    /// <item>Desplegada: come <c>deployedConsumption</c> de su carga; si tiene menos, come lo que tiene y queda en 0 (decisión 28-11, Q6).</item>
    /// <item>Sin víveres: no come nada.</item>
    /// </list>
    /// </summary>
    public sealed class RationSystem : ITurnStepHandler
    {
        private const string Cause = "Raciones";

        private readonly UnitRoster _roster;
        private readonly FactionStockpiles _stockpiles;
        private readonly SupplyRules _supply;
        private readonly HashSet<Faction> _changedReserves = new HashSet<Faction>();

        public RationSystem(UnitRoster roster, FactionStockpiles stockpiles, SupplyRules supply)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _stockpiles = stockpiles ?? throw new ArgumentNullException(nameof(stockpiles));
            _supply = supply ?? throw new ArgumentNullException(nameof(supply));
        }

        public TurnStep Step => TurnStep.Rations;

        public void Run(int turn, List<DomainEvent> output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            _changedReserves.Clear();
            LogisticsSettings settings = _supply.Settings;

            // El roster guarda las unidades en el orden en que se crearon: el de UnitId (TC-RAT-11).
            foreach (Unit unit in _roster.Units)
            {
                if (!_supply.Consumes(unit)) continue;
                unit.ShortOfReserve = false;
                Feed(unit, settings);
                unit.StartedTurnStarving = _supply.StateOf(unit) == SupplyState.Starving;
                output.Add(new UnitSupplyChanged(turn, Step, Cause, unit.Id));
            }

            foreach (Faction faction in FactionOrder)
                if (_changedReserves.Contains(faction)) output.Add(new ResourcesChanged(turn, Cause, faction));
        }

        private void Feed(Unit unit, LogisticsSettings settings)
        {
            bool inAura = _supply.IsInSuppliesAura(unit);
            if (inAura || _supply.IsInSupplyBase(unit))
            {
                ResourcePool reserve = _stockpiles.Get(unit.Side).Resources;
                ResourceCost meal = ResourceCost.None.With(ResourceType.Food, settings.SuppliedConsumption);
                if (reserve.TrySpend(meal)) _changedReserves.Add(unit.Side);
                else unit.ShortOfReserve = true;
                if (inAura) unit.Abandonment = 0;
                return;
            }
            unit.Rations -= Fixed4.Min(unit.Rations, settings.DeployedConsumption);
        }

        private static readonly Faction[] FactionOrder = { Faction.Rebel, Faction.Realist };
    }
}
