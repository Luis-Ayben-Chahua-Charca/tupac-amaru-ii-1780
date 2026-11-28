using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Logistics
{
    /// <summary>
    /// Forrajeo (11_TDD §6.4; 03_Balance §7.3; TC-RAT-05, 10; TC-WORK-14) y banderas del cierre del turno. La orden se da en el paso 2,
    /// solo sin haberse movido; la unidad queda Forrajeando y no puede moverse. En el paso 3 (<see cref="Run"/>) suma a su carga, con tope:
    /// <list type="bullet">
    /// <item>Valor de trabajador: el del edificio de la casilla si tiene (chacra, corral); si no, el del relieve si lo reemplaza (montaña 0);
    /// si no, el del terreno.</item>
    /// <item>Profesión: si su herramienta concede el trabajo del edificio (Agricultor en chacra, Pastor en corral), ×<c>yieldMultiplier</c>,
    /// también si va armado (03 §4.4). Se redondea hacia abajo al cuarto (pendiente del humano: Q3).</item>
    /// <item>Armado (su equipamiento da ataque, decisión 28-11, Q5): ×<c>armedForageFactor</c>.</item>
    /// </list>
    /// Después marca para el paso 1f del turno siguiente: forrajeó, o terminó Sin víveres. No se forrajea en terreno Ciudad/pueblo, en una
    /// zona de ciudad ni en una base de abastecimiento: ahí se come de la reserva (decisión 22-10).
    /// </summary>
    public sealed class ForageSystem : ITurnStepHandler
    {
        /// <summary>En la ciudad se come de la reserva (01 §18.7, 11 §6.22).</summary>
        public const string InCity = "forage.inCity";

        /// <summary>Ya se movió este turno: forrajear es sin moverse.</summary>
        public const string Moved = "forage.moved";

        /// <summary>Hizo marcha forzada este turno: con marcha forzada no se forrajea.</summary>
        public const string AfterMarch = "forage.afterMarch";

        /// <summary>Aviso, no razón: en la montaña se puede forrajear, pero da 0.</summary>
        public const string MountainZero = "forage.mountain0";

        /// <summary>Ya está forrajeando este turno.</summary>
        public const string Already = "forage.already";

        /// <summary>La unidad no consume raciones (líderes y realistas): no forrajea.</summary>
        public const string NotNeeded = "forage.notNeeded";

        private const string Cause = "Forrajeo";
        private const string CloseCause = "Cierre del turno";

        private readonly Dictionary<string, TerrainRules> _terrains = new Dictionary<string, TerrainRules>();
        private readonly Dictionary<Relief, ReliefRules> _reliefs = new Dictionary<Relief, ReliefRules>();
        private readonly Dictionary<string, BuildingRules> _buildings = new Dictionary<string, BuildingRules>();
        private readonly UnitRoster _roster;
        private readonly MapData _map;
        private readonly UnitCatalog _catalog;
        private readonly SupplyRules _supply;

        public ForageSystem(
            UnitRoster roster, MapData map, UnitCatalog catalog, SupplyRules supply, IEnumerable<TerrainRules> terrains,
            IEnumerable<ReliefRules> reliefs, IEnumerable<BuildingRules> buildings)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _map = map ?? throw new ArgumentNullException(nameof(map));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _supply = supply ?? throw new ArgumentNullException(nameof(supply));
            foreach (TerrainRules rules in terrains ?? throw new ArgumentNullException(nameof(terrains))) _terrains[rules.Id] = rules;
            foreach (ReliefRules rules in reliefs ?? throw new ArgumentNullException(nameof(reliefs))) _reliefs[rules.Relief] = rules;
            foreach (BuildingRules rules in buildings ?? throw new ArgumentNullException(nameof(buildings))) _buildings[rules.Id] = rules;
        }

        public TurnStep Step => TurnStep.EndPlayerTurn;

        /// <summary>
        /// Si la unidad puede forrajear donde está. En este orden: no consume, Ocupada, ya forrajea, hizo marcha forzada, se movió y en la
        /// ciudad. En montaña
        /// se puede (da 0): la interfaz lo avisa con <see cref="ForageAmount"/>.
        /// </summary>
        public ValidationResult CanForage(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (!_supply.Consumes(unit)) return ValidationResult.Fail(NotNeeded);
            if (unit.IsBusy) return ValidationResult.Fail(Unit.BusyReason);
            if (unit.IsForaging) return ValidationResult.Fail(Already);
            if (unit.ForcedMarchThisTurn) return ValidationResult.Fail(AfterMarch);
            if (!unit.HasFullMovement) return ValidationResult.Fail(Moved);
            if (IsCity(unit)) return ValidationResult.Fail(InCity);
            return ValidationResult.Ok;
        }

        /// <summary>Da la orden: la unidad queda Forrajeando hasta el cierre del turno. Si algo falla, nada cambia.</summary>
        public ValidationResult TryForage(Unit unit)
        {
            ValidationResult result = CanForage(unit);
            if (!result.IsValid) return result;
            unit.IsForaging = true;
            unit.HasOrders = true;
            return ValidationResult.Ok;
        }

        /// <summary>Comida que daría forrajear ahora en su casilla (antes del tope de la carga).</summary>
        public Fixed4 ForageAmount(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (!_map.Grid.TryGet(unit.Position, out Tile tile)) return Fixed4.Zero;

            Fixed4 amount = Fixed4.Zero;
            BuildingRules building = null;
            if (tile.Building != null && _buildings.TryGetValue(tile.Building.DefinitionId, out BuildingRules rules) && rules.ForageWorker.HasValue)
            {
                building = rules;
                amount = rules.ForageWorker.Value;
            }
            else if (_reliefs.TryGetValue(tile.Relief, out ReliefRules relief) && relief.ForageOverride.HasValue)
                amount = relief.ForageOverride.Value;
            else if (_terrains.TryGetValue(tile.Terrain, out TerrainRules terrain) && terrain.ForageWorker.HasValue)
                amount = terrain.ForageWorker.Value;

            if (building != null) amount = amount.ScalePercent(ProfessionPercent(unit, building));
            if (IsArmed(unit)) amount = amount.ScalePercent(_supply.Settings.ArmedForagePercent);
            return amount;
        }

        /// <summary>Paso 3: resuelve los forrajeos y marca las banderas que usa el paso 1f del turno siguiente.</summary>
        public void Run(int turn, List<DomainEvent> output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            Fixed4 capacity = _supply.Settings.RationCapacity;
            foreach (Unit unit in _roster.Units)
            {
                if (!_supply.Consumes(unit)) continue;
                if (unit.IsForaging)
                {
                    Fixed4 gained = ForageAmount(unit);
                    unit.Rations = Fixed4.Min(capacity, unit.Rations + gained);
                    unit.ForagedLastTurn = true;
                    output.Add(new UnitSupplyChanged(turn, Step, Cause, unit.Id));
                }
                unit.StarvedLastTurn = _supply.StateOf(unit) == SupplyState.Starving;
                if (unit.StarvedLastTurn) output.Add(new UnitSupplyChanged(turn, Step, CloseCause, unit.Id));
            }
        }

        private bool IsCity(Unit unit)
        {
            if (!_map.Grid.TryGet(unit.Position, out Tile tile)) return false;
            if (tile.Zone == ZoneKind.City) return true;
            if (_supply.IsSupplyBaseOf(unit.Side, unit.Position)) return true;
            return !_terrains.TryGetValue(tile.Terrain, out TerrainRules terrain) || !terrain.ForageWorker.HasValue;
        }

        private bool IsArmed(Unit unit) =>
            _catalog.TryGetEquipment(unit.Loadout.EquipmentId, out EquipmentRules equipment) && equipment.AttackBonus > 0;

        // Profesión cuya herramienta concede el trabajo del edificio: su multiplicador, aunque no lleve la herramienta (03 §4.4).
        private int ProfessionPercent(Unit unit, BuildingRules building)
        {
            if (!building.RequiredWorkKind.HasValue) return 100;
            if (!_catalog.TryGetProfession(unit.Loadout.ProfessionId, out ProfessionRules profession)) return 100;
            if (!_catalog.TryGetEquipment(profession.AssociatedTool, out EquipmentRules tool)) return 100;
            return tool.GrantsWork == building.RequiredWorkKind ? profession.YieldPercent : 100;
        }
    }
}
