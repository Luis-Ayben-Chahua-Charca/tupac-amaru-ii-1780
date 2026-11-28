using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Territory;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Logistics
{
    /// <summary>
    /// Calcula el estado de suministro de una unidad (11_TDD §6.4): Abastecido en la zona de un pueblo con <c>isSupplyBase</c> controlado
    /// por su bando o en el aura de la Maestra de suministros; si no, Desplegado con carga mayor que 0 y Sin víveres con carga 0. Una unidad
    /// a la que la reserva no alcanzó en el paso 1e cuenta como Sin víveres ese turno (TC-RAT-11). Solo consumen las unidades cuya
    /// definición tiene <c>consumesRations</c> (decisión del humano, 28-11). No cambia nada.
    /// </summary>
    public sealed class SupplyRules
    {
        private readonly MapData _map;
        private readonly UnitCatalog _catalog;
        private readonly ISupplyAuras _auras;

        public SupplyRules(MapData map, UnitCatalog catalog, ISupplyAuras auras, LogisticsSettings settings)
        {
            _map = map ?? throw new ArgumentNullException(nameof(map));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _auras = auras ?? throw new ArgumentNullException(nameof(auras));
            Settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public LogisticsSettings Settings { get; }

        /// <summary>Si la unidad consume raciones y acumula abandono (dato de su definición).</summary>
        public bool Consumes(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return _catalog.GetUnit(unit.DefinitionId).ConsumesRations;
        }

        /// <summary>En la zona de un pueblo con <c>isSupplyBase</c> que controla su bando.</summary>
        public bool IsInSupplyBase(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return IsSupplyBaseOf(unit.Side, unit.Position);
        }

        /// <summary>La casilla está en la zona de una base de abastecimiento controlada por <paramref name="faction"/>.</summary>
        public bool IsSupplyBaseOf(Faction faction, HexCoord at)
        {
            if (!_map.Grid.TryGet(at, out Tile tile) || !tile.SettlementId.HasValue) return false;
            if (!_map.TryGetSettlement(tile.SettlementId.Value, out Settlement settlement) || !settlement.IsSupplyBase) return false;
            return ControlledBy(settlement.Control, faction);
        }

        /// <summary>En el aura de la Maestra de suministros.</summary>
        public bool IsInSuppliesAura(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return _auras.HasSuppliesAura(unit.Side, unit.Position);
        }

        /// <summary>Estado de suministro ahora.</summary>
        public SupplyState StateOf(Unit unit)
        {
            if (!Consumes(unit)) return SupplyState.None;
            if (IsInSupplyBase(unit) || IsInSuppliesAura(unit)) return unit.ShortOfReserve ? SupplyState.Starving : SupplyState.Supplied;
            return unit.Rations > Fixed4.Zero ? SupplyState.Deployed : SupplyState.Starving;
        }

        private static bool ControlledBy(SettlementControl control, Faction faction) =>
            (control == SettlementControl.Rebel && faction == Faction.Rebel)
            || (control == SettlementControl.Realist && faction == Faction.Realist);
    }
}
