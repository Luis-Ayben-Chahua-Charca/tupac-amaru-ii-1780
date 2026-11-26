using System;
using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Territory;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Órdenes de fabricación (#32; 11_TDD §6.6; 03_Balance §7.7; decisiones 26-11): TC-PROD-01…05, 07, 08 y 09.
    /// Herrería y Obraje de Tinta (rebelde) y una Herrería en el Cusco (realista).
    /// </summary>
    public class ProductionSystemTests
    {
        private const int Width = 10;
        private const int Height = 5;
        private const int Logistics = 1; // 03_Balance §5: logisticsCraftTurnReduction = 1

        private static readonly BuildingRules[] Buildings =
        {
            new BuildingRules("herreria", new[] { TerrainIds.Ciudad, TerrainIds.Valle }, new[] { Relief.Flat, Relief.Hill }, null,
                new[] { BuildingAbility.Fabrication(1, 0) }),                                       // 03_Balance §7.7: 1 ranura
            new BuildingRules("obraje", new[] { TerrainIds.Ciudad, TerrainIds.Valle }, new[] { Relief.Flat, Relief.Hill }, null,
                new[] { BuildingAbility.Of(BuildingAbilityKind.Production), BuildingAbility.Fabrication(1, 0) })
        };

        private static ResourceCost Cost(int wood = 0, int metal = 0, int powder = 0, int textiles = 0) => ResourceCost.None
            .With(ResourceType.Wood, Fixed4.FromUnits(wood)).With(ResourceType.Metal, Fixed4.FromUnits(metal))
            .With(ResourceType.Powder, Fixed4.FromUnits(powder)).With(ResourceType.Textiles, Fixed4.FromUnits(textiles));

        // 03_Balance §7.7.
        private static readonly ItemRules[] Items =
        {
            new ItemRules(UnitTestCatalog.Taclla, Cost(wood: 1, metal: 1), 1, "herreria"),
            new ItemRules(UnitTestCatalog.Hammer, Cost(wood: 1, metal: 2), 2, "herreria"),
            new ItemRules(UnitTestCatalog.Musket, Cost(2, 3, 3, 1), 3, "herreria"),
            new ItemRules(UnitTestCatalog.Lasso, Cost(textiles: 1), 1, "obraje"),
            ItemRules.NotCraftable(UnitTestCatalog.Horse)
        };

        private static readonly HexCoord Forge = Hex(2, 2);
        private static readonly HexCoord Mill = Hex(3, 2);
        private static readonly HexCoord EnemyForge = Hex(8, 2);

        private MapData _map;
        private UnitRoster _roster;
        private FactionStockpiles _stockpiles;
        private ProductionSystem _production;

        private static HexCoord Hex(int col, int row) => new OffsetCoord(col, row).ToHex();

        private static int Index(int col, int row) => row * Width + col;

        [SetUp]
        public void SetUp()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            foreach (int col in new[] { 1, 2, 3 }) InZone(tiles, col, "tinta");
            foreach (int col in new[] { 7, 8 }) InZone(tiles, col, "cusco");
            tiles[Index(2, 2)].BuildingId = "herreria";
            tiles[Index(3, 2)].BuildingId = "obraje";
            tiles[Index(8, 2)].BuildingId = "herreria";
            var settlements = new[]
            {
                new SettlementSpec { Id = "tinta", NameKey = "place.tinta", InitialControl = SettlementControl.Rebel },
                new SettlementSpec { Id = "cusco", NameKey = "place.cusco", IsIndestructible = true, InitialControl = SettlementControl.Realist }
            };
            _map = MapLoader.Load(new MapSpec(Width, Height, tiles, null, settlements), TestConfigBuilder.Resources());

            UnitCatalog catalog = UnitTestCatalog.Build();
            _roster = new UnitRoster(catalog);
            _stockpiles = new FactionStockpiles(EconomyFixture.Caps());
            _stockpiles.Get(Faction.Rebel).Resources.AddAll(Cost(10, 10, 10, 10));
            _production = new ProductionSystem(Items, Buildings, _map, _roster, catalog, _stockpiles, Logistics);
        }

        private static void InZone(TileSpec[] tiles, int col, string settlement)
        {
            tiles[Index(col, 2)].SettlementId = settlement;
            tiles[Index(col, 2)].Zone = ZoneKind.Town;
        }

        private Unit Worker(HexCoord at, string profession = null, string equipment = null, string definition = UnitIds.Comunero)
        {
            Assert.IsTrue(_roster.TryAdd(definition, at, out Unit unit).IsValid);
            if (equipment != null) Assert.IsTrue(unit.TryEquip(equipment).IsValid);
            if (profession != null) Assert.IsTrue(unit.TryAssignProfession(profession).IsValid);
            return unit;
        }

        private ResourcePool Reserve => _stockpiles.Get(Faction.Rebel).Resources;

        private Depot Depot => _stockpiles.Get(Faction.Rebel).Depot;

        private ProductionOrder Start(HexCoord at, string item, bool aura = false, int turn = 1)
        {
            ValidationResult result = _production.TryStart(Faction.Rebel, at, item, aura, turn, out ProductionOrder order);
            Assert.IsTrue(result.IsValid, result.ReasonKey);
            return order;
        }

        private List<DomainEvent> RunProduction(int turn)
        {
            var output = new List<DomainEvent>();
            _production.Run(turn, output);
            return output;
        }

        // ---------- TC-PROD-01 y 02: turnos fijados al crear ----------

        [Test]
        public void TryStart_ComuneroSinProfesion_TurnosBase() // TC-PROD-09
        {
            Unit worker = Worker(Forge);

            ProductionOrder order = Start(Forge, UnitTestCatalog.Hammer);

            Assert.AreEqual(2, order.TotalTurns); // 03 §7.7: martillo 2 turnos
            Assert.IsTrue(worker.IsBusy, "queda Ocupado hasta la entrega");
        }

        [Test]
        public void TryStart_ArtesanoConMartillo_RestaUnTurno() // TC-PROD-09, TC-PROD-01
        {
            Worker(Forge, UnitTestCatalog.Craftsman, UnitTestCatalog.Hammer);

            Assert.AreEqual(1, Start(Forge, UnitTestCatalog.Hammer).TotalTurns); // 2 − 1
        }

        [Test]
        public void TryStart_ArtesanoSinMartillo_NoResta()
        {
            Worker(Forge, UnitTestCatalog.Craftsman, UnitTestCatalog.Spear);

            Assert.AreEqual(2, Start(Forge, UnitTestCatalog.Hammer).TotalTurns);
        }

        [Test]
        public void TryStart_ArtesanoYAuraLogistica_NuncaMenosDeUnTurno() // TC-PROD-01
        {
            Worker(Forge, UnitTestCatalog.Craftsman, UnitTestCatalog.Hammer);

            Assert.AreEqual(1, Start(Forge, UnitTestCatalog.Hammer, aura: true).TotalTurns); // max(1, 2 − 1 − 1)
        }

        [Test]
        public void TryStart_MosqueteConArtesanoYAura_ResultaUnTurno() // TC-PROD-01
        {
            Worker(Forge, UnitTestCatalog.Craftsman, UnitTestCatalog.Hammer);

            Assert.AreEqual(1, Start(Forge, UnitTestCatalog.Musket, aura: true).TotalTurns); // 3 − 1 − 1
        }

        [Test]
        public void TotalTurns_NoCambiaSiElArtesanoSeQuitaElMartilloDespues() // TC-PROD-02 (I12)
        {
            Unit worker = Worker(Forge, UnitTestCatalog.Craftsman, UnitTestCatalog.Hammer);
            ProductionOrder order = Start(Forge, UnitTestCatalog.Musket, aura: true);

            worker.TryAssignProfession(UnitTestCatalog.Farmer); // no cambia nada: ya tiene profesión; la orden tampoco
            RunProduction(2);

            Assert.AreEqual(1, order.TotalTurns);
        }

        // ---------- TC-PROD-03: recursos al iniciar ----------

        [Test]
        public void TryStart_DescuentaLosRecursosEnElActo() // TC-PROD-03
        {
            Worker(Forge);

            Start(Forge, UnitTestCatalog.Musket);

            Assert.AreEqual(Fixed4.FromUnits(8), Reserve.Get(ResourceType.Wood));
            Assert.AreEqual(Fixed4.FromUnits(7), Reserve.Get(ResourceType.Metal));
            Assert.AreEqual(Fixed4.FromUnits(7), Reserve.Get(ResourceType.Powder));
            Assert.AreEqual(Fixed4.FromUnits(9), Reserve.Get(ResourceType.Textiles));
        }

        [Test]
        public void TryStart_SinRecursos_RechazadaYNadaDescontado() // TC-PROD-03
        {
            Unit worker = Worker(Forge);
            Reserve.TrySpend(Cost(powder: 8)); // quedan 2 de pólvora; el mosquete pide 3

            ValidationResult result = _production.TryStart(Faction.Rebel, Forge, UnitTestCatalog.Musket, false, 1, out ProductionOrder order);

            Assert.AreEqual(ProductionSystem.NotEnoughResources, result.ReasonKey);
            Assert.IsNull(order);
            Assert.AreEqual(Fixed4.FromUnits(10), Reserve.Get(ResourceType.Wood));
            Assert.IsFalse(worker.IsBusy);
        }

        [Test]
        public void TryStart_PresupuestoExacto_SeAcepta() // TC-PROD-03 (borde)
        {
            Worker(Forge);
            Reserve.TrySpend(Cost(wood: 9, metal: 9)); // queda 1 y 1: lo justo para la taclla

            Start(Forge, UnitTestCatalog.Taclla);

            Assert.AreEqual(Fixed4.Zero, Reserve.Get(ResourceType.Wood));
            Assert.AreEqual(Fixed4.Zero, Reserve.Get(ResourceType.Metal));
        }

        // ---------- TC-PROD-04: entrega en el paso 1c de T+N ----------

        [Test]
        public void Run_OrdenDeTresTurnos_EntregaEnTMasTresYNoAntes() // TC-PROD-04
        {
            Unit worker = Worker(Forge);
            ProductionOrder order = Start(Forge, UnitTestCatalog.Musket, turn: 5); // N = 3

            Assert.IsEmpty(RunProduction(6));
            Assert.IsEmpty(RunProduction(7)); // T + N − 1
            Assert.AreEqual(0, Depot.Count(UnitTestCatalog.Musket));

            List<DomainEvent> delivered = RunProduction(8); // T + N

            Assert.AreEqual(8, order.DeliveryTurn);
            Assert.AreEqual(1, delivered.Count);
            var produced = (ItemProduced)delivered[0];
            Assert.AreEqual(UnitTestCatalog.Musket, produced.ItemId);
            Assert.AreEqual(1, Depot.Count(UnitTestCatalog.Musket));
            Assert.IsFalse(worker.IsBusy, "la entrega libera al trabajador");
            Assert.IsEmpty(_production.Orders);
        }

        // ---------- TC-PROD-05: ranuras ----------

        [Test]
        public void TryStart_SegundaOrdenEnLaHerreria_RechazadaMientrasLaPrimeraSigue() // TC-PROD-05
        {
            Worker(Forge);
            Start(Forge, UnitTestCatalog.Musket);

            ValidationResult result = _production.TryStart(Faction.Rebel, Forge, UnitTestCatalog.Taclla, false, 1, out _);

            Assert.AreEqual(ProductionSystem.SlotsFull, result.ReasonKey);
        }

        [Test]
        public void TryStart_TrasLaEntrega_LaRanuraQuedaLibre() // TC-PROD-05
        {
            Worker(Forge);
            Start(Forge, UnitTestCatalog.Taclla, turn: 1);
            RunProduction(2);

            Assert.IsTrue(_production.CanStart(Faction.Rebel, Forge, UnitTestCatalog.Taclla).IsValid);
        }

        // ---------- TC-PROD-07: cancelar ----------

        [Test]
        public void Cancel_SinReembolsoYLiberaAlTrabajador() // TC-PROD-07 (DA-18)
        {
            Unit worker = Worker(Forge);
            ProductionOrder order = Start(Forge, UnitTestCatalog.Musket);

            Assert.IsTrue(_production.Cancel(order.Id));

            Assert.IsFalse(worker.IsBusy);
            Assert.IsEmpty(_production.Orders);
            Assert.AreEqual(Fixed4.FromUnits(8), Reserve.Get(ResourceType.Wood), "sin reembolso");
            Assert.IsEmpty(RunProduction(4));
            Assert.AreEqual(0, Depot.Count(UnitTestCatalog.Musket));
        }

        [Test]
        public void Cancel_OrdenQueNoExiste_DevuelveFalso()
        {
            Assert.IsFalse(_production.Cancel(99));
        }

        // ---------- TC-PROD-08: previsualización ----------

        [Test]
        public void Preview_EsLaMismaCifraQueLaOrdenCreada() // TC-PROD-08
        {
            Worker(Forge, UnitTestCatalog.Craftsman, UnitTestCatalog.Hammer);

            Assert.IsTrue(_production.Preview(Faction.Rebel, Forge, UnitTestCatalog.Musket, true, out int preview).IsValid);
            ProductionOrder order = Start(Forge, UnitTestCatalog.Musket, aura: true);

            Assert.AreEqual(order.TotalTurns, preview);
            Assert.AreEqual(Fixed4.FromUnits(8), Reserve.Get(ResourceType.Wood), "la previsualización no descuenta");
        }

        // ---------- TC-PROD-09: trabajador, edificio propio y casilla ocupada ----------

        [Test]
        public void TryStart_SinNadieEnLaCasilla_RechazadaConRazon() // TC-PROD-09
        {
            Worker(Hex(1, 2)); // al lado, no en la casilla del taller

            Assert.AreEqual(ProductionSystem.NoWorker, _production.CanStart(Faction.Rebel, Forge, UnitTestCatalog.Taclla).ReasonKey);
        }

        [Test]
        public void TryStart_EnUnEdificioDeOtroBando_RechazadaConRazon() // TC-PROD-09
        {
            Worker(EnemyForge);

            Assert.AreEqual(BuildingLocator.NotOwned, _production.CanStart(Faction.Rebel, EnemyForge, UnitTestCatalog.Taclla).ReasonKey);
        }

        [Test]
        public void TryStart_ObrajeConSuCasillaEnTrabajoEnBucle_RechazadaConRazon() // TC-PROD-09 (I11)
        {
            Unit worker = Worker(Mill);
            worker.IsBusy = true; // trabaja el Textil en bucle (#9)

            Assert.AreEqual(ProductionSystem.TileOccupied, _production.CanStart(Faction.Rebel, Mill, UnitTestCatalog.Lasso).ReasonKey);
        }

        [Test]
        public void TryStart_LazoEnElObraje_SeAcepta() // 03 §7.7: lazo en el Obraje
        {
            Worker(Mill);

            Assert.AreEqual(1, Start(Mill, UnitTestCatalog.Lasso).TotalTurns);
        }

        [Test]
        public void TryStart_ObjetoEnElTallerEquivocado_RechazadaConRazon()
        {
            Worker(Mill);

            Assert.AreEqual(ProductionSystem.WrongBuilding, _production.CanStart(Faction.Rebel, Mill, UnitTestCatalog.Musket).ReasonKey);
            Assert.AreEqual(ProductionSystem.WrongBuilding, _production.CanStart(Faction.Rebel, Hex(5, 0), UnitTestCatalog.Taclla).ReasonKey);
        }

        [Test]
        public void TryStart_ObjetoQueNoSeFabrica_RechazadaConRazon()
        {
            Worker(Forge);

            Assert.AreEqual(ProductionSystem.UnknownItem, _production.CanStart(Faction.Rebel, Forge, UnitTestCatalog.Horse).ReasonKey);
            Assert.AreEqual(ProductionSystem.UnknownItem, _production.CanStart(Faction.Rebel, Forge, "no_existe").ReasonKey);
        }

        [Test]
        public void TryStart_OcupadoNoPuedeEquiparYLaEntregaLoLibera() // TC-UNIT-05 con TC-PROD-09
        {
            Unit worker = Worker(Forge);
            Start(Forge, UnitTestCatalog.Taclla, turn: 1);
            Assert.IsTrue(worker.IsBusy);

            RunProduction(2);

            Assert.IsFalse(worker.IsBusy);
        }

        [Test]
        public void Constructor_ReduccionNegativa_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new ProductionSystem(Items, Buildings, _map, _roster, UnitTestCatalog.Build(), _stockpiles, -1));
        }
    }
}
