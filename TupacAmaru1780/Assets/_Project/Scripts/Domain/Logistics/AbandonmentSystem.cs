using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Logistics
{
    /// <summary>
    /// Paso 1f · Abandono (11_TDD §6.1 y §6.4; 03_Balance §7.2; TC-RAT-04, 06, 07; TC-ACT-07). Usa las banderas del paso 3 del turno
    /// anterior: +<c>desertionPerTurn</c> a quien terminó forrajeando o Sin víveres, salvo en el aura de la Maestra de suministros (su
    /// abandono no sube). Después, toda unidad con abandono ≥ <c>desertionLimit</c> se retira: sale del roster, deja su trabajo y su pueblo
    /// de origen pierde <c>retiredQuotaLoss</c> de cupo. Al terminar el paso no queda ninguna unidad con abandono ≥ límite (I13).
    /// </summary>
    public sealed class AbandonmentSystem : ITurnStepHandler
    {
        private const string RaiseCause = "Abandono";
        private const string RetireCause = "Se retira a su pueblo por abandono";

        private readonly UnitRoster _roster;
        private readonly MapData _map;
        private readonly SupplyRules _supply;
        private readonly QuotaLedger _quotas;
        private readonly List<Unit> _retiring = new List<Unit>();

        public AbandonmentSystem(UnitRoster roster, MapData map, SupplyRules supply, QuotaLedger quotas)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _map = map ?? throw new ArgumentNullException(nameof(map));
            _supply = supply ?? throw new ArgumentNullException(nameof(supply));
            _quotas = quotas ?? throw new ArgumentNullException(nameof(quotas));
        }

        public TurnStep Step => TurnStep.Abandonment;

        public void Run(int turn, List<DomainEvent> output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            LogisticsSettings settings = _supply.Settings;
            _retiring.Clear();

            foreach (Unit unit in _roster.Units)
            {
                bool raise = unit.ForagedLastTurn || unit.StarvedLastTurn;
                unit.ForagedLastTurn = false;
                unit.StarvedLastTurn = false;
                if (!_supply.Consumes(unit)) continue;

                if (raise && settings.DesertionPerTurn > 0 && !_supply.IsInSuppliesAura(unit))
                {
                    unit.Abandonment += settings.DesertionPerTurn;
                    output.Add(new UnitSupplyChanged(turn, Step, RaiseCause, unit.Id));
                }
                if (unit.Abandonment >= settings.DesertionLimit) _retiring.Add(unit);
            }

            foreach (Unit unit in _retiring) Retire(turn, unit, output);
        }

        /// <summary>
        /// Suma abandono a una unidad que consume raciones (hito T20: +2 a las desplegadas, 03 §3; modo depuración «forzar abandono»,
        /// 11 §13). No la retira: eso pasa en el paso 1f. Devuelve el abandono nuevo.
        /// </summary>
        public int Raise(Unit unit, int amount)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), "El abandono no se resta: solo vuelve a 0 con raciones del mando.");
            if (_supply.Consumes(unit)) unit.Abandonment += amount;
            return unit.Abandonment;
        }

        /// <summary>Retira la unidad por abandono (también lo usará el hito T40 con las 2 de más abandono, 11_TDD §6.2).</summary>
        public void Retire(int turn, Unit unit, List<DomainEvent> output)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (output == null) throw new ArgumentNullException(nameof(output));
            HexCoord at = unit.Position;
            if (_map.Grid.TryGet(at, out Tile tile) && tile.Work != null && tile.Work.Worker == unit.Id) tile.Work = null;

            int loss = _supply.Settings.RetiredQuotaLoss;
            int lost = unit.OriginSettlement.HasValue ? _quotas.Reduce(unit.OriginSettlement.Value, loss) : 0;
            _roster.Remove(unit.Id);
            output.Add(new UnitRetired(turn, Step, RetireCause, unit.Id, unit.Side, unit.DefinitionId, at, unit.OriginSettlement, lost));
        }
    }
}
