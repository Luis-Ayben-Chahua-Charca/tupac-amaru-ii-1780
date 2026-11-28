using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Territory;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Raciones, abandono, forrajeo, Abastecerse y marcha forzada (#30, US-13; 11_TDD §6.1 y §6.4; 03_Balance §6.2 y §7.1–§7.3;
    /// decisiones del humano, 28-11): TC-RAT-01…11, TC-WORK-14 y TC-ACT-07. Mapa de 10 × 4 en valle: Tinta (base de abastecimiento rebelde,
    /// cupo 4) con su Depósito en la fila 0; chacra, corral, puna, montaña y frutales en la fila 2; Pomacanchi (cupo 3) y el Cusco en la fila 3.
    /// El estado se lleva por caminos del Dominio: raciones con <see cref="CommandSupply"/>, abandono con <see cref="AbandonmentSystem.Raise"/>
    /// y movimiento con <see cref="MoveCommand"/>.
    /// </summary>
    public class LogisticsTests
    {
        private const int Width = 10;
        private const int Height = 4;

        private static readonly HexCoord TintaCity = Hex(0, 0);   // terreno Ciudad, zona de Tinta
        private static readonly HexCoord Depot = Hex(1, 0);       // Depósito de Tinta (en su zona)
        private static readonly HexCoord NearDepot = Hex(2, 0);   // fuera de la zona, a 1 del Depósito
        private static readonly HexCoord Field = Hex(3, 2);       // Chacra sobre maíz
        private static readonly HexCoord Pen = Hex(4, 2);         // Corral sobre ovejas
        private static readonly HexCoord Puna = Hex(5, 2);
        private static readonly HexCoord Mountain = Hex(6, 2);
        private static readonly HexCoord Orchard = Hex(7, 2);     // frutales, stock 12
        private static readonly HexCoord Pomacanchi = Hex(0, 3);
        private static readonly HexCoord Cusco = Hex(9, 3);
        private static readonly HexCoord Open = Hex(4, 1);        // valle sin nada

        private static readonly SettlementId TintaId = new SettlementId("tinta");
        private static readonly SettlementId PomacanchiId = new SettlementId("pomacanchi");

        private const string Leader = "lider_t";
        private const string Farmer = "agricultor_t";
        private const string Shepherd = "pastor_t";

        private static Fixed4 U(int units) => Fixed4.FromUnits(units);
        private static Fixed4 Q(int quarters) => Fixed4.FromQuarters(quarters);
        private static HexCoord Hex(int col, int row) => new OffsetCoord(col, row).ToHex();

        private static int Index(HexCoord at)
        {
            OffsetCoord offset = OffsetCoord.FromHex(at);
            return offset.Row * Width + offset.Col;
        }

        // 03_Balance §7.1–§7.3 y §6.2: consumo 0,5 / 1, carga 8, abandono +1 y límite 4, cupo −1, marcha 2 → +50 %, rango 1, armado ×0,5.
        private static LogisticsSettings Settings() =>
            new LogisticsSettings(Fixed4.Half, Fixed4.One, U(8), 1, 4, 1, U(2), 50, 1, 50);

        private MapData _map;
        private UnitRoster _roster;
        private FactionStockpiles _stockpiles;
        private SimulatedWorkAuras _auras;
        private SupplyRules _supply;
        private QuotaLedger _quotas;
        private RationSystem _rations;
        private AbandonmentSystem _abandonment;
        private ForageSystem _forage;
        private DepotResupply _resupply;
        private ForcedMarch _march;
        private WorkSystem _work;
        private MovePlanner _planner;
        private CommandExecutor _executor;

        private static UnitCatalog Catalog()
        {
            var units = new[]
            {
                // 03_Balance §4.1: comunero PV 10, Atq 3, Def 1, Mov 3; consume raciones (decisión del humano, 28-11)
                new UnitRules(UnitIds.Comunero, Faction.Rebel, 10, 3, 1, U(3), 2, 1, true, consumesRations: true),
                // Líder y realista: no consumen ni acumulan abandono (decisión del humano, 28-11)
                new UnitRules(Leader, Faction.Rebel, 10, 2, 1, U(3), 3, 1, true),
                new UnitRules(UnitIds.Militia, Faction.Realist, 9, 3, 1, U(3), 2, 1, true)
            };
            var equipment = new[]
            {
                Item(UnitTestCatalog.Taclla, 0, WorkKind.Harvest),   // 03 §4.2: +0
                Item(UnitTestCatalog.Lasso, 0, WorkKind.Herd),       // 03 §4.2: +0
                Item(UnitTestCatalog.Spear, 2, null),                 // 03 §4.2: lanza +2 Atq → armado
                // 03 §4.2: equipo de explorador −1 Atq → no armado (Q5)
                new EquipmentRules(UnitTestCatalog.ScoutKit, EquipmentSlot.Equipment, -1, 0, 1, U(1), null, 0, 5, true)
            };
            var professions = new[]
            {
                // 03 §4.4: yieldMultiplier = 1.5 con su herramienta
                new ProfessionRules(Farmer, 0, 0, Fixed4.Zero, null, false, UnitTestCatalog.Taclla, 0, 150),
                new ProfessionRules(Shepherd, 0, 0, Fixed4.Zero, null, false, UnitTestCatalog.Lasso, 0, 150)
            };
            return new UnitCatalog(units, equipment, professions);
        }

        private static EquipmentRules Item(string id, int attack, WorkKind? grants) =>
            new EquipmentRules(id, EquipmentSlot.Equipment, attack, 0, 1, Fixed4.Zero, null, 0, null, false, grants);

        // 03_Balance §6.1 y §7.3: valle mov 1 y forrajeo +1, puna mov 2 y +0,5, Ciudad no forrajea; montaña 3 fijo y forrajeo 0.
        private static TerrainRules[] Terrains() => new[]
        {
            new TerrainRules(TerrainIds.Valle, false, false, U(1), false, U(1)),
            new TerrainRules(TerrainIds.Puna, false, false, U(2), false, Fixed4.Half),
            new TerrainRules(TerrainIds.Ciudad, false, false, U(1), true)
        };

        private static ReliefRules[] Reliefs() => new[]
        {
            new ReliefRules(Relief.Flat, true, true, MoveMode.Add, Fixed4.Zero, 0, false, false),
            new ReliefRules(Relief.Mountain, false, false, MoveMode.Fixed, U(3), 2, true, true, Fixed4.Zero)
        };

        private static CoverRules[] Covers() => new[] { new CoverRules(CoverType.None, Fixed4.Zero) };

        // 03_Balance §7.3: chacra y corral +3 para el trabajador (BuildingDefinition.forageWorker, decisión 28-11).
        private static BuildingRules[] Buildings() => new[]
        {
            new BuildingRules("chacra", new[] { TerrainIds.Valle }, new[] { Relief.Flat }, WorkKind.Harvest, null, U(3)),
            new BuildingRules("corral", new[] { TerrainIds.Valle }, new[] { Relief.Flat }, WorkKind.Herd, null, U(3)),
            new BuildingRules("deposito", new[] { TerrainIds.Valle }, new[] { Relief.Flat }, null,
                new[] { BuildingAbility.Of(BuildingAbilityKind.Resupply) })
        };

        // 03_Balance §7.5: frutales, ciclo 2, +4 a la carga, stock 12.
        private static ResourceRules[] Resources() => new[]
        {
            new ResourceRules("maiz", WorkKind.Harvest, Fixed4.Zero),
            new ResourceRules("ovejas", WorkKind.Herd, Fixed4.Zero),
            new ResourceRules("frutales", WorkKind.Gather, U(12), new WorkYield(2, ResourceCost.None.With(ResourceType.Food, U(4)), true))
        };

        [SetUp]
        public void SetUp()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            tiles[Index(TintaCity)] = new TileSpec { Terrain = TerrainIds.Ciudad, SettlementId = "tinta", Zone = ZoneKind.Town };
            tiles[Index(Depot)] = new TileSpec
                { Terrain = TerrainIds.Valle, SettlementId = "tinta", Zone = ZoneKind.Town, BuildingId = "deposito" };
            tiles[Index(Field)].ResourceId = "maiz";
            tiles[Index(Field)].BuildingId = "chacra";
            tiles[Index(Pen)].ResourceId = "ovejas";
            tiles[Index(Pen)].BuildingId = "corral";
            tiles[Index(Puna)].Terrain = TerrainIds.Puna;
            tiles[Index(Mountain)].Relief = Relief.Mountain;
            tiles[Index(Orchard)].ResourceId = "frutales";
            tiles[Index(Pomacanchi)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = "pomacanchi", Zone = ZoneKind.Town };
            tiles[Index(Cusco)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = "cusco", Zone = ZoneKind.City };
            var settlements = new[]
            {
                // 03 §8.1: Tinta cupo 4; base de abastecimiento (11 §5.4)
                new SettlementSpec
                    { Id = "tinta", NameKey = "place.tinta", NeutralQuota = 4, InitialControl = SettlementControl.Rebel, IsSupplyBase = true },
                new SettlementSpec { Id = "pomacanchi", NameKey = "place.pomacanchi", NeutralQuota = 3 },
                new SettlementSpec { Id = "cusco", NameKey = "place.cusco", IsIndestructible = true, InitialControl = SettlementControl.Realist }
            };
            _map = MapLoader.Load(new MapSpec(Width, Height, tiles, null, settlements), Resources());

            UnitCatalog catalog = Catalog();
            _roster = new UnitRoster(catalog);
            _stockpiles = new FactionStockpiles(EconomyFixture.Caps());
            _auras = new SimulatedWorkAuras();
            _supply = new SupplyRules(_map, catalog, _auras, Settings());
            _quotas = new QuotaLedger(_map);
            _rations = new RationSystem(_roster, _stockpiles, _supply);
            _abandonment = new AbandonmentSystem(_roster, _map, _supply, _quotas);
            _forage = new ForageSystem(_roster, _map, catalog, _supply, Terrains(), Reliefs(), Buildings());
            _resupply = new DepotResupply(_map, new BuildingLocator(Buildings()), _stockpiles, _supply);
            _march = new ForcedMarch(_supply);
            _work = new WorkSystem(_map, _roster, catalog, Buildings(), Resources(), Covers(), _stockpiles, _auras,
                new WorkSettings(1, Fixed4.One, U(8)));
            var cost = new MovementCost(Terrains(), Reliefs(), Covers(), TestConfigBuilder.Roads(), TestConfigBuilder.Movement());
            _planner = new MovePlanner(_map.Grid, cost, _roster);
            _executor = new CommandExecutor(_roster, new CommandValidator(_roster, _planner));
        }

        private Unit Add(HexCoord at, int rations = 0, string definition = UnitIds.Comunero, string equipment = null,
            string profession = null)
        {
            Assert.IsTrue(_roster.TryAdd(definition, at, out Unit unit).IsValid);
            if (equipment != null) Assert.IsTrue(unit.TryEquip(equipment).IsValid);
            if (profession != null) Assert.IsTrue(unit.TryAssignProfession(profession).IsValid);
            if (rations > 0) CommandSupply.ResupplyFromCommand(unit, U(rations), U(8));
            return unit;
        }

        private Unit At(HexCoord at)
        {
            Assert.IsTrue(_roster.TryGetAt(at, out Unit unit));
            return unit;
        }

        private void Walk(Unit unit, HexCoord to)
        {
            CommandResult result = _executor.Execute(new MoveCommand(unit.Id, to), 1);
            Assert.IsTrue(result.IsValid, result.ReasonKey);
        }

        private ResourcePool Reserve => _stockpiles.Get(Faction.Rebel).Resources;

        private void SetReserveFood(int food) => Reserve.Restore(ResourceType.Food, U(food));

        // Cierre del turno (paso 3) y el inicio del siguiente (1e, 1f y 1h), en el orden del pipeline.
        private List<DomainEvent> EndAndBegin(int nextTurn = 2)
        {
            var output = new List<DomainEvent>();
            _forage.Run(nextTurn - 1, output);
            _rations.Run(nextTurn, output);
            _abandonment.Run(nextTurn, output);
            foreach (Unit unit in _roster.Units) unit.ResetTurnState();
            return output;
        }

        // ── Estado de suministro ─────────────────────────────────────────────────────────────

        [Test]
        public void StateOf_InTintaZone_IsSupplied()
        {
            Assert.AreEqual(SupplyState.Supplied, _supply.StateOf(Add(TintaCity)));
        }

        [Test]
        public void StateOf_OutsideWithRations_IsDeployed_AndWithZero_IsStarving()
        {
            Assert.AreEqual(SupplyState.Deployed, _supply.StateOf(Add(Open, 1)));
            Assert.AreEqual(SupplyState.Starving, _supply.StateOf(Add(Puna)));
        }

        [Test] // Q1: solo los comuneros rebeldes consumen (dato consumesRations)
        public void StateOf_LeaderOrRealist_IsNone()
        {
            Assert.AreEqual(SupplyState.None, _supply.StateOf(Add(Open, definition: Leader)));
            Assert.AreEqual(SupplyState.None, _supply.StateOf(Add(Puna, definition: UnitIds.Militia)));
        }

        [Test]
        public void StateOf_InRealistCusco_IsNotSupplied()
        {
            Assert.AreEqual(SupplyState.Starving, _supply.StateOf(Add(Cusco)));
        }

        [Test]
        public void StateOf_SuppliesAura_IsSuppliedOutsideTinta()
        {
            _auras.Supplies = true;
            Assert.AreEqual(SupplyState.Supplied, _supply.StateOf(Add(Open)));
        }

        // ── Paso 1e · Raciones ────────────────────────────────────────────────────────────────

        [Test] // TC-RAT-01
        public void Rations_Supplied_EatsHalfFromReserve_CarryUnchanged()
        {
            SetReserveFood(10);
            Unit unit = Add(TintaCity, 3);
            var output = new List<DomainEvent>();
            _rations.Run(2, output);
            Assert.AreEqual(U(10) - Fixed4.Half, Reserve.Get(ResourceType.Food));   // 03 §7.1: 0,5 de la reserva
            Assert.AreEqual(U(3), unit.Rations);
            Assert.IsTrue(output.Exists(e => e is ResourcesChanged));
        }

        [Test] // TC-RES-01 con unidades: 10 en la ciudad, 1 turno → Comida −5
        public void Rations_TenSuppliedUnits_ReserveDropsByFive()
        {
            SetReserveFood(40);
            Add(TintaCity);
            Add(Depot);
            for (int i = 1; i <= 8; i++) Add(Hex(i, 1));
            _auras.Supplies = true; // las 8 de la fila 1 comen como Abastecidas (simula estar en la ciudad)
            _rations.Run(2, new List<DomainEvent>());
            Assert.AreEqual(U(35), Reserve.Get(ResourceType.Food));
        }

        [Test] // TC-RAT-02
        public void Rations_Deployed_EatsOneFromCarry_ReserveUnchanged()
        {
            SetReserveFood(10);
            Unit unit = Add(Open, 3);
            var output = new List<DomainEvent>();
            _rations.Run(2, output);
            Assert.AreEqual(U(2), unit.Rations);                                     // 03 §7.1: 1 de su carga
            Assert.AreEqual(U(10), Reserve.Get(ResourceType.Food));
            Assert.IsFalse(output.Exists(e => e is ResourcesChanged));
        }

        [Test] // Q6: come lo que tiene y queda en 0
        public void Rations_DeployedWithHalf_EatsHalf_StartsTurnStarving()
        {
            Unit unit = Add(Field);
            Assert.IsTrue(_forage.TryForage(Add(Hex(3, 3), equipment: UnitTestCatalog.Spear)).IsValid);  // 0,5 de valle armado
            Unit armed = At(Hex(3, 3));
            _forage.Run(1, new List<DomainEvent>());
            Assert.AreEqual(Fixed4.Half, armed.Rations);

            _rations.Run(2, new List<DomainEvent>());
            Assert.AreEqual(Fixed4.Zero, armed.Rations);
            Assert.AreEqual(SupplyState.Starving, _supply.StateOf(armed));
            Assert.IsTrue(armed.StartedTurnStarving);
            Assert.IsTrue(unit.StartedTurnStarving);
        }

        [Test]
        public void Rations_LeaderAndRealist_DoNotEat()
        {
            Unit leader = Add(Open, 3, Leader);
            Unit realist = Add(Puna, 3, UnitIds.Militia);
            _rations.Run(2, new List<DomainEvent>());
            Assert.AreEqual(U(3), leader.Rations);
            Assert.AreEqual(U(3), realist.Rations);
        }

        [Test] // TC-RAT-11
        public void Rations_ReserveShort_FeedsByUnitId_OthersStarve_ReserveNeverNegative()
        {
            Reserve.Restore(ResourceType.Food, Fixed4.Half);
            Unit first = Add(TintaCity);
            Unit second = Add(Depot);
            _rations.Run(2, new List<DomainEvent>());
            Assert.AreEqual(Fixed4.Zero, Reserve.Get(ResourceType.Food));
            Assert.AreEqual(SupplyState.Supplied, _supply.StateOf(first));
            Assert.AreEqual(SupplyState.Starving, _supply.StateOf(second));
            Assert.IsTrue(second.ShortOfReserve);
        }

        [Test] // TC-RAT-08 (Micaela simulada) y Q9
        public void Rations_SuppliesAura_EatsFromReserve_AndResetsAbandonment()
        {
            SetReserveFood(5);
            Unit unit = Add(Open, 2);
            _abandonment.Raise(unit, 3);
            _auras.Supplies = true;
            _rations.Run(2, new List<DomainEvent>());
            Assert.AreEqual(U(5) - Fixed4.Half, Reserve.Get(ResourceType.Food));
            Assert.AreEqual(U(2), unit.Rations);
            Assert.AreEqual(0, unit.Abandonment);
        }

        // ── Paso 1f · Abandono ────────────────────────────────────────────────────────────────

        [Test] // TC-RAT-04
        public void Abandonment_EndedTurnStarving_RisesByOneInNextStep1f()
        {
            Unit unit = Add(Open);
            EndAndBegin();
            Assert.AreEqual(1, unit.Abandonment);
        }

        [Test] // TC-RAT-06
        public void Abandonment_DeployedEatingFromCarry_DoesNotRise()
        {
            Unit unit = Add(Open, 5);
            EndAndBegin();
            EndAndBegin(3);
            Assert.AreEqual(0, unit.Abandonment);
            Assert.AreEqual(U(3), unit.Rations);
        }

        [Test] // 03 §5: en el aura de suministros el abandono no sube
        public void Abandonment_InSuppliesAura_DoesNotRise()
        {
            Unit unit = Add(Open);
            var output = new List<DomainEvent>();
            _forage.Run(1, output);                         // termina Sin víveres
            _auras.Supplies = true;
            _abandonment.Run(2, output);
            Assert.AreEqual(0, unit.Abandonment);
        }

        [Test]
        public void Abandonment_LeaderEndingStarving_DoesNotRise()
        {
            Unit leader = Add(Open, definition: Leader);
            EndAndBegin();
            Assert.AreEqual(0, leader.Abandonment);
            Assert.AreEqual(0, _abandonment.Raise(leader, 2));
        }

        [Test] // TC-RAT-07 y TC-ACT-07
        public void Abandonment_ReachesFour_RetiresInStep1f_OriginLosesOneQuota()
        {
            Unit unit = Add(Open);
            unit.OriginSettlement = PomacanchiId;
            _abandonment.Raise(unit, 3);
            List<DomainEvent> output = EndAndBegin();

            Assert.IsFalse(_roster.TryGet(unit.Id, out _));
            Assert.AreEqual(2, _quotas.Get(PomacanchiId));                         // 3 − 1 (03 §8.2: retiredQuotaLoss = 1)
            var retired = (UnitRetired)output.Find(e => e is UnitRetired);
            Assert.AreEqual(unit.Id, retired.Unit);
            Assert.AreEqual(PomacanchiId, retired.Origin);
            Assert.AreEqual(1, retired.QuotaLost);
        }

        [Test] // TC-RAT-07 con 3: N − 1 no se retira
        public void Abandonment_AtThree_StaysInTheField()
        {
            Unit unit = Add(Open, 4);
            _abandonment.Raise(unit, 3);
            EndAndBegin();
            Assert.IsTrue(_roster.TryGet(unit.Id, out _));
        }

        [Test] // I13: ninguna unidad queda con abandono ≥ 4 tras 1f
        public void Abandonment_AfterStep1f_NoUnitAtOrAboveLimit()
        {
            _abandonment.Raise(Add(Open), 4);
            _abandonment.Raise(Add(Hex(5, 1), 3), 6);
            _abandonment.Raise(Add(Hex(6, 1)), 3);
            Unit stays = Add(Hex(7, 1), 3);
            EndAndBegin();
            foreach (Unit unit in _roster.Units) Assert.Less(unit.Abandonment, 4);
            Assert.AreEqual(1, _roster.Count);
            Assert.IsTrue(_roster.TryGet(stays.Id, out _));
        }

        [Test] // Q2: sin origen se retira sin tocar ningún cupo; la de Tinta resta a Tinta
        public void Abandonment_RetireWithoutOrigin_TouchesNoQuota()
        {
            _abandonment.Raise(Add(Open), 4);
            Unit fromTinta = Add(Hex(5, 1));
            fromTinta.OriginSettlement = TintaId;
            _abandonment.Raise(fromTinta, 4);
            List<DomainEvent> output = EndAndBegin();
            Assert.AreEqual(3, _quotas.Get(TintaId));                               // 4 − 1
            Assert.AreEqual(3, _quotas.Get(PomacanchiId));
            Assert.AreEqual(2, output.FindAll(e => e is UnitRetired).Count);
        }

        [Test]
        public void Abandonment_RetiringWorker_FreesTheTile()
        {
            Unit unit = Add(Orchard, 4);
            Assert.IsTrue(_work.TryStart(unit).IsValid);
            _abandonment.Raise(unit, 4);
            EndAndBegin();
            Assert.IsTrue(_map.Grid.TryGet(Orchard, out Tile tile));
            Assert.IsNull(tile.Work);
        }

        [Test]
        public void QuotaLedger_NeverBelowZero()
        {
            Assert.AreEqual(4, _quotas.Reduce(TintaId, 9));
            Assert.AreEqual(0, _quotas.Get(TintaId));
            Assert.AreEqual(0, _quotas.Reduce(TintaId, 1));
        }

        // ── Forrajeo (paso 3) ─────────────────────────────────────────────────────────────────

        [Test] // TC-RAT-05: valle trabajador +1; no se mueve; +1 abandono en el 1f siguiente
        public void Forage_ValleWorker_AddsOne_AndAbandonmentRisesNextTurn()
        {
            Unit unit = Add(Open, 2);
            Assert.IsTrue(_forage.TryForage(unit).IsValid);
            EndAndBegin();
            Assert.AreEqual(U(2), unit.Rations);                                    // +1 al cierre, −1 en 1e
            Assert.AreEqual(1, unit.Abandonment);                                   // 03 §7.3: forrajear siempre +1
        }

        [Test] // TC-RAT-05: armado ×0,5; puna; montaña 0
        public void ForageAmount_ArmedPunaAndMountain()
        {
            Assert.AreEqual(Fixed4.Half, _forage.ForageAmount(Add(Open, equipment: UnitTestCatalog.Spear)));   // valle armado 0,5
            Assert.AreEqual(Fixed4.Half, _forage.ForageAmount(Add(Puna)));                                     // puna 0,5
            Assert.AreEqual(Fixed4.Zero, _forage.ForageAmount(Add(Mountain)));                                 // montaña 0
            Assert.IsTrue(_forage.CanForage(At(Mountain)).IsValid);                                           // se puede: da 0
        }

        [Test] // 03 §7.3: puna armado 0,25
        public void ForageAmount_ArmedInPuna_IsQuarter()
        {
            Assert.AreEqual(Q(1), _forage.ForageAmount(Add(Puna, equipment: UnitTestCatalog.Spear)));
        }

        [Test] // TC-RAT-05: chacra +3 y armado +1,5; corral Pastor 4,5 (Q3)
        public void ForageAmount_FieldAndPen()
        {
            Assert.AreEqual(U(3), _forage.ForageAmount(Add(Field)));
            Assert.AreEqual(Q(18), _forage.ForageAmount(Add(Pen, profession: Shepherd)));                      // 3 × 1,5 = 4,5
        }

        [Test]
        public void ForageAmount_ArmedInField_IsOneAndHalf()
        {
            Assert.AreEqual(Q(6), _forage.ForageAmount(Add(Field, equipment: UnitTestCatalog.Spear)));          // 3 × 0,5
        }

        [Test] // 03 §4.4: el Agricultor también si va armado: 3 × 1,5 = 4,5 → × 0,5 = 2,25
        public void ForageAmount_FarmerArmedInField_ProfessionThenArmedFactor()
        {
            Unit farmer = Add(Field, equipment: UnitTestCatalog.Spear, profession: Farmer);
            Assert.AreEqual(Q(9), _forage.ForageAmount(farmer));
        }

        [Test] // Q5: con herramienta o con equipo de explorador forrajea como trabajador
        public void ForageAmount_ScoutKitOrTool_CountsAsWorker()
        {
            Assert.AreEqual(U(1), _forage.ForageAmount(Add(Open, equipment: UnitTestCatalog.ScoutKit)));
            Assert.AreEqual(U(1), _forage.ForageAmount(Add(Hex(5, 1), equipment: UnitTestCatalog.Taclla)));
        }

        [Test] // 03 §7.3, decisión 22-10
        public void CanForage_InTintaZone_OrCusco_Rejected_InCity()
        {
            Assert.AreEqual(ForageSystem.InCity, _forage.CanForage(Add(TintaCity)).ReasonKey);
            Assert.AreEqual(ForageSystem.InCity, _forage.CanForage(Add(Depot)).ReasonKey);
            Assert.AreEqual(ForageSystem.InCity, _forage.CanForage(Add(Cusco)).ReasonKey);
        }

        [Test]
        public void Forage_ForagingUnitCannotMove_NorForageTwice()
        {
            Unit unit = Add(Open, 3);
            Assert.IsTrue(_forage.TryForage(unit).IsValid);
            Assert.AreEqual(MovePlanner.Foraging, _planner.Plan(unit, Hex(5, 1)).ReasonKey);
            Assert.AreEqual(ForageSystem.Already, _forage.CanForage(unit).ReasonKey);
        }

        [Test]
        public void CanForage_AfterMoving_Rejected()
        {
            Unit unit = Add(Open, 3);
            Walk(unit, Hex(5, 1));
            Assert.AreEqual(ForageSystem.Moved, _forage.CanForage(unit).ReasonKey);
        }

        [Test]
        public void CanForage_LeaderOrBusy_Rejected()
        {
            Assert.AreEqual(ForageSystem.NotNeeded, _forage.CanForage(Add(Open, definition: Leader)).ReasonKey);
            Unit busy = Add(Orchard);
            Assert.IsTrue(_work.TryStart(busy).IsValid);
            Assert.AreEqual(Unit.BusyReason, _forage.CanForage(busy).ReasonKey);
        }

        [Test] // TC-RAT-10
        public void Forage_NeverAboveCapacity()
        {
            Unit unit = Add(Field, 7);
            Assert.IsTrue(_forage.TryForage(unit).IsValid);
            _forage.Run(1, new List<DomainEvent>());
            Assert.AreEqual(U(8), unit.Rations);                                   // 7 + 3 → tope 8
        }

        [Test] // TC-WORK-14
        public void Gathering_DoesNotRaiseAbandonment_ForagingDoes()
        {
            Unit gatherer = Add(Orchard, 3);
            Assert.IsTrue(_work.TryStart(gatherer).IsValid);
            EndAndBegin();
            Assert.AreEqual(0, gatherer.Abandonment);

            Assert.IsTrue(_work.Stop(gatherer));
            Assert.IsTrue(_forage.TryForage(gatherer).IsValid);
            EndAndBegin(3);
            Assert.AreEqual(1, gatherer.Abandonment);
        }

        // ── Abastecerse (Depósito) ────────────────────────────────────────────────────────────

        [Test] // TC-RAT-08: Depósito → 0
        public void Resupply_NearDepot_FillsFromReserve_AndResetsAbandonment()
        {
            SetReserveFood(20);
            Unit unit = Add(NearDepot, 3);
            _abandonment.Raise(unit, 3);
            Assert.IsTrue(_resupply.TryResupply(unit, out Fixed4 received).IsValid);
            Assert.AreEqual(U(5), received);
            Assert.AreEqual(U(8), unit.Rations);
            Assert.AreEqual(U(15), Reserve.Get(ResourceType.Food));
            Assert.AreEqual(0, unit.Abandonment);
            Assert.AreEqual(U(3), unit.MovementLeft);                              // sin costo de movimiento
        }

        [Test]
        public void Resupply_OncePerTurn_AndOutOfRange()
        {
            SetReserveFood(20);
            Unit unit = Add(NearDepot, 3);
            Assert.IsTrue(_resupply.TryResupply(unit, out _).IsValid);
            _abandonment.Raise(unit, 1);
            Assert.AreEqual(DepotResupply.Used, _resupply.CanResupply(unit).ReasonKey);
            Assert.AreEqual(BuildingLocator.OutOfRange, _resupply.CanResupply(Add(Open, 1)).ReasonKey);
        }

        [Test]
        public void Resupply_Full_Rejected()
        {
            SetReserveFood(20);
            Assert.AreEqual(DepotResupply.Full, _resupply.CanResupply(Add(NearDepot, 8)).ReasonKey);
        }

        [Test]
        public void Resupply_EmptyReserve_Rejected_UnlessThereIsAbandonmentToReset()
        {
            SetReserveFood(0);
            Unit unit = Add(NearDepot, 2);
            Assert.AreEqual(DepotResupply.NoReserve, _resupply.CanResupply(unit).ReasonKey);
            _abandonment.Raise(unit, 2);
            Assert.IsTrue(_resupply.TryResupply(unit, out Fixed4 received).IsValid);
            Assert.AreEqual(Fixed4.Zero, received);
            Assert.AreEqual(0, unit.Abandonment);
        }

        [Test] // Q8 y Q13: Abastecerse recalcula Sin víveres a mitad de turno
        public void Resupply_StarvingUnit_MovesNormallyAfterwards()
        {
            SetReserveFood(20);
            Unit unit = Add(NearDepot);
            _rations.Run(1, new List<DomainEvent>());
            Assert.IsTrue(unit.StartedTurnStarving);
            Assert.IsTrue(_resupply.TryResupply(unit, out _).IsValid);
            Assert.IsFalse(unit.StartedTurnStarving);
            Assert.IsTrue(_planner.Plan(unit, Hex(4, 0)).IsValid);                 // 2 casillas
        }

        [Test] // TC-RAT-08: forrajear no reinicia; el punto del mando sí (Repartir, #35)
        public void CommandSupply_ResetsAbandonment_ForageDoesNot()
        {
            Unit unit = Add(Open, 2);
            _abandonment.Raise(unit, 2);
            Assert.IsTrue(_forage.TryForage(unit).IsValid);
            _forage.Run(1, new List<DomainEvent>());
            Assert.AreEqual(2, unit.Abandonment);

            Assert.AreEqual(U(5), CommandSupply.ResupplyFromCommand(unit, U(9), U(8)));   // 3 + 5 = 8
            Assert.AreEqual(0, unit.Abandonment);
            Assert.AreEqual(U(8), unit.Rations);
        }

        // ── Marcha forzada ────────────────────────────────────────────────────────────────────

        [Test] // TC-RAT-09
        public void ForcedMarch_WithTwoOrMore_CostsTwo_AddsHalfMovementRoundedDown()
        {
            Unit unit = Add(Open, 5);
            Assert.IsTrue(_march.TryUse(unit).IsValid);
            Assert.AreEqual(U(3), unit.Rations);
            Assert.AreEqual(U(4), unit.MovementLeft);                              // 3 + floor(1,5) = 4 (Q7a)
        }

        [Test] // Q7a: redondeo hacia abajo a la unidad
        public void ForcedMarch_BonusWithMovementFour_IsTwo()
        {
            Unit unit = Add(Open, 5, equipment: UnitTestCatalog.ScoutKit);       // explorador: +1 → 4; floor(2) = 2
            Assert.AreEqual(U(2), _march.BonusFor(unit));
        }

        [Test] // TC-RAT-09: carga < 2 y 2.ª vez
        public void ForcedMarch_Rejections()
        {
            Assert.AreEqual(ForcedMarch.NoRations, _march.CanUse(Add(Open, 1)).ReasonKey);
            Unit twice = Add(Hex(5, 1), 6);
            Assert.IsTrue(_march.TryUse(twice).IsValid);
            Assert.AreEqual(ForcedMarch.Used, _march.CanUse(twice).ReasonKey);
        }

        [Test] // TC-RAT-09 tras moverse (decisión del humano, 28-11): el bono se suma a lo que le queda
        public void ForcedMarch_AfterMoving_AddsBonusToWhatIsLeft()
        {
            Unit unit = Add(Hex(1, 1), 6);
            Walk(unit, Hex(4, 1));                                                  // 3 casillas de valle: gasta todo
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft);
            Assert.IsTrue(_march.TryUse(unit).IsValid);
            Assert.AreEqual(U(1), unit.MovementLeft);                              // +floor(1,5) = 1
            Walk(unit, Hex(5, 1));
        }

        [Test] // TC-RAT-09 con carga 2 (Q13): +50 % ese turno aunque quede en 0; termina Sin víveres
        public void ForcedMarch_WithExactlyTwo_BonusHolds_EndsStarving()
        {
            Unit unit = Add(Open, 2);
            Assert.IsTrue(_march.TryUse(unit).IsValid);
            Assert.AreEqual(Fixed4.Zero, unit.Rations);
            Assert.IsTrue(_planner.Plan(unit, Hex(8, 1)).IsValid);                 // 4 casillas de valle
            EndAndBegin();
            Assert.AreEqual(1, unit.Abandonment);
        }

        [Test]
        public void ForcedMarch_ThenForage_Rejected_AfterMarch()
        {
            Unit unit = Add(Open, 5);
            Assert.IsTrue(_march.TryUse(unit).IsValid);
            Assert.AreEqual(ForageSystem.AfterMarch, _forage.CanForage(unit).ReasonKey);
        }

        // ── Sin víveres: 1 casilla ────────────────────────────────────────────────────────────

        [Test] // TC-RAT-03
        public void Move_StartedTurnStarving_OnlyOneNeighbour_SpendsAll()
        {
            Unit unit = Add(Open);
            _rations.Run(1, new List<DomainEvent>());
            Assert.IsTrue(unit.StartedTurnStarving);
            Assert.AreEqual(MovePlanner.OutOfRange, _planner.Plan(unit, Hex(6, 1)).ReasonKey);
            MovePlan plan = _planner.Plan(unit, Hex(5, 1));
            Assert.IsTrue(plan.IsValid);
            Assert.AreEqual(Fixed4.Zero, plan.MovementAfter);
        }

        [Test] // TC-RAT-03: cualquiera sea el costo (puna, 2) si es transitable
        public void Move_StartedTurnStarving_EntersCostlyNeighbour()
        {
            Unit unit = Add(Hex(5, 1));
            _rations.Run(1, new List<DomainEvent>());
            Walk(unit, Puna);
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft);
        }

        [Test] // Q13: si empezó con víveres, quedarse en 0 a mitad de turno no limita
        public void Move_BecameStarvingMidTurn_NotLimited()
        {
            Unit unit = Add(Open, 3);
            _rations.Run(1, new List<DomainEvent>());
            Assert.IsFalse(unit.StartedTurnStarving);
            Assert.IsTrue(_march.TryUse(unit).IsValid);                            // carga 3 − 1 (1e) = 2 → marcha → 0
            Assert.AreEqual(Fixed4.Zero, unit.Rations);
            Assert.IsTrue(_planner.Plan(unit, Hex(7, 1)).IsValid);
        }

        // ── Acciones del panel ────────────────────────────────────────────────────────────────

        [Test]
        public void ForageAction_NearDepot_IsResupply_ElsewhereForage()
        {
            var action = new ForageAction(_forage, _resupply);
            Assert.AreEqual(ActionTextKeys.Resupply, action.NameKeyFor(Add(NearDepot, 1)));
            Assert.AreEqual("action.forage", action.NameKeyFor(Add(Open, 1)));
        }

        [Test]
        public void ForageAction_Apply_ForagesOrResupplies()
        {
            SetReserveFood(10);
            var action = new ForageAction(_forage, _resupply);
            Unit near = Add(NearDepot, 1);
            Assert.IsTrue(action.Apply(near).IsValid);
            Assert.AreEqual(U(8), near.Rations);
            Unit away = Add(Open, 1);
            Assert.IsTrue(action.Apply(away).IsValid);
            Assert.IsTrue(away.IsForaging);
        }

        [Test]
        public void ForcedMarchAction_UsesTheSameRule()
        {
            var action = new ForcedMarchAction(_march);
            Assert.AreEqual(ForcedMarch.NoRations, action.CanExecute(Add(Open, 1), null).ReasonKey);
        }

        [Test]
        public void CommandSlots_ForageInFive_ForcedMarchInEight()
        {
            Assert.IsTrue(CommandSlots.TryGetSlotOf(UnitActionId.Forage, out CommandSlot forage));
            Assert.AreEqual(5, forage.Number);
            Assert.IsTrue(CommandSlots.TryGetSlotOf(UnitActionId.ForcedMarch, out CommandSlot march));
            Assert.AreEqual(8, march.Number);
        }

        [Test]
        public void LogisticsSettings_RejectsBadValues()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () => new LogisticsSettings(Fixed4.Half, Fixed4.One, Fixed4.Zero, 1, 4, 1, U(2), 50, 1, 50));
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () => new LogisticsSettings(Fixed4.Half, Fixed4.One, U(8), 1, 0, 1, U(2), 50, 1, 50));
        }
    }
}
