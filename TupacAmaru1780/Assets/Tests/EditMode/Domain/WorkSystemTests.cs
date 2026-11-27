using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Territory;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Trabajo en bucle (#9; 11_TDD §6.7; 03_Balance §7.5; decisiones del humano, 26-11): TC-WORK-01…13 y TC-ACT-05. Una fila de fuentes
    /// fuera de toda zona (chacra, corral de Tinta, rebaño, vizcachas, frutales, bosque, maíz sin chacra) y, en la zona de Tinta, el Obraje y
    /// la Casa del corregidor; un Obraje realista en el Cusco.
    /// </summary>
    public class WorkSystemTests
    {
        private const int Width = 10;
        private const int Height = 4;

        private static readonly HexCoord Field = Hex(1, 1);       // Chacra sobre maíz
        private static readonly HexCoord TintaPen = Hex(2, 1);    // Corral de Tinta sobre ovejas
        private static readonly HexCoord Flock = Hex(3, 1);       // ovejas sin edificio (rebaño fuera de la ciudad)
        private static readonly HexCoord Hunt = Hex(4, 1);        // vizcachas
        private static readonly HexCoord Orchard = Hex(5, 1);     // frutales
        private static readonly HexCoord Forest = Hex(6, 1);      // bosque con 30 de madera
        private static readonly HexCoord WildMaize = Hex(7, 1);   // maíz sin chacra (decorativo, 02 §4.1)
        private static readonly HexCoord Mill = Hex(2, 2);        // Obraje de Tinta
        private static readonly HexCoord Manor = Hex(3, 2);       // Casa del corregidor de Tinta
        private static readonly HexCoord EnemyMill = Hex(8, 2);   // Obraje del Cusco
        private static readonly HexCoord Plain = Hex(0, 3);       // valle sin nada

        private const string Farmer = "agricultor_t";
        private const string Shepherd = "pastor_t";

        private static Fixed4 U(int units) => Fixed4.FromUnits(units);

        private static ResourceCost Res(int food = 0, int wood = 0, int metal = 0, int textiles = 0) => ResourceCost.None
            .With(ResourceType.Food, U(food)).With(ResourceType.Wood, U(wood))
            .With(ResourceType.Metal, U(metal)).With(ResourceType.Textiles, U(textiles));

        // 03_Balance §7.5.
        private static readonly BuildingRules[] Buildings =
        {
            new BuildingRules("chacra", new[] { TerrainIds.Valle }, new[] { Relief.Flat }, WorkKind.Harvest,
                new[] { BuildingAbility.Production(new WorkYield(3, Res(food: 8), false)) }),
            new BuildingRules("corral_tinta", new[] { TerrainIds.Valle }, new[] { Relief.Flat }, WorkKind.Herd,
                new[] { BuildingAbility.Production(new WorkYield(2, Res(food: 4, textiles: 2), false)), BuildingAbility.Of(BuildingAbilityKind.PackAnimals) }),
            new BuildingRules("obraje", new[] { TerrainIds.Valle }, new[] { Relief.Flat }, null,
                new[] { BuildingAbility.Production(new WorkYield(2, Res(textiles: 3), false)), BuildingAbility.Fabrication(1) }),
            new BuildingRules("casa_corregidor", new[] { TerrainIds.Valle }, new[] { Relief.Flat }, null,
                new[] { BuildingAbility.Extraction(6, new WorkYield(2, Res(metal: 3), false)) })
        };

        private static ResourceRules[] Resources() => new[]
        {
            new ResourceRules("maiz", WorkKind.Harvest, Fixed4.Zero),
            new ResourceRules("ovejas", WorkKind.Herd, Fixed4.Zero, new WorkYield(2, Res(food: 4), false)),     // rebaño fuera de la ciudad
            new ResourceRules("vizcachas", WorkKind.Hunt, Fixed4.Zero, new WorkYield(2, Res(food: 3), true)),   // a su carga
            new ResourceRules("frutales", WorkKind.Gather, U(12), new WorkYield(2, Res(food: 4), true))        // stock 12, a su carga
        };

        private static readonly CoverRules[] Covers =
        {
            new CoverRules(CoverType.None, Fixed4.Zero),
            new CoverRules(CoverType.Forest, Fixed4.One, new WorkYield(2, Res(wood: 5), false))                // tala: 2 turnos, +5 Madera
        };

        // 03_Balance §5: logística −1 turno, recolección +1 Comida; §7.1: carga 8.
        private static readonly WorkSettings Settings = new WorkSettings(1, Fixed4.One, U(8));

        private MapData _map;
        private UnitRoster _roster;
        private FactionStockpiles _stockpiles;
        private SimulatedWorkAuras _auras;
        private WorkSystem _work;

        private static HexCoord Hex(int col, int row) => new OffsetCoord(col, row).ToHex();

        private static int Index(int col, int row) => row * Width + col;

        private static UnitCatalog Catalog()
        {
            var equipment = new List<EquipmentRules>
            {
                Tool(UnitTestCatalog.Taclla, WorkKind.Harvest), Tool(UnitTestCatalog.Lasso, WorkKind.Herd),
                Tool(UnitTestCatalog.Axe, WorkKind.Chop), Tool(UnitTestCatalog.Pickaxe, WorkKind.Dismantle),
                Tool(UnitTestCatalog.Hammer, WorkKind.Dismantle), Tool(UnitTestCatalog.Spear, null)
            };
            var professions = new[]
            {
                // 03_Balance §4.4: Agricultor con taclla y Pastor con lazo, yieldMultiplier = 1.5
                new ProfessionRules(Farmer, 0, 0, Fixed4.Zero, null, false, UnitTestCatalog.Taclla, 0, 150),
                new ProfessionRules(Shepherd, 0, 0, Fixed4.Zero, null, false, UnitTestCatalog.Lasso, 0, 150)
            };
            return new UnitCatalog(UnitTestCatalog.Units(), equipment, professions);
        }

        private static EquipmentRules Tool(string id, WorkKind? grants) =>
            new EquipmentRules(id, EquipmentSlot.Equipment, 0, 0, 1, Fixed4.Zero, null, 0, null, false, grants);

        [SetUp]
        public void SetUp()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            Put(tiles, Field, "maiz", "chacra");
            Put(tiles, TintaPen, "ovejas", "corral_tinta");
            Put(tiles, Flock, "ovejas");
            Put(tiles, Hunt, "vizcachas");
            Put(tiles, Orchard, "frutales");
            Put(tiles, WildMaize, "maiz");
            tiles[Index(6, 1)].Cover = CoverType.Forest;
            tiles[Index(6, 1)].WoodStockQuarters = 30 * 4;                                   // 03_Balance §7.5: stock 30
            Put(tiles, Mill, null, "obraje", "tinta");
            Put(tiles, Manor, null, "casa_corregidor", "tinta");
            Put(tiles, EnemyMill, null, "obraje", "cusco");
            var settlements = new[]
            {
                new SettlementSpec { Id = "tinta", NameKey = "place.tinta", InitialControl = SettlementControl.Rebel },
                new SettlementSpec { Id = "cusco", NameKey = "place.cusco", IsIndestructible = true, InitialControl = SettlementControl.Realist }
            };
            _map = MapLoader.Load(new MapSpec(Width, Height, tiles, null, settlements), Resources());

            UnitCatalog catalog = Catalog();
            _roster = new UnitRoster(catalog);
            _stockpiles = new FactionStockpiles(EconomyFixture.Caps());
            _auras = new SimulatedWorkAuras();
            _work = new WorkSystem(_map, _roster, catalog, Buildings, Resources(), Covers, _stockpiles, _auras, Settings);
        }

        private static void Put(TileSpec[] tiles, HexCoord at, string resource, string building = null, string settlement = null)
        {
            OffsetCoord offset = OffsetCoord.FromHex(at);
            int i = Index(offset.Col, offset.Row);
            tiles[i].ResourceId = resource;
            tiles[i].BuildingId = building;
            if (settlement == null) return;
            tiles[i].SettlementId = settlement;
            tiles[i].Zone = ZoneKind.Town;
        }

        private Unit Worker(HexCoord at, string equipment = null, string profession = null)
        {
            Assert.IsTrue(_roster.TryAdd(UnitIds.Comunero, at, out Unit unit).IsValid);
            if (equipment != null) Assert.IsTrue(unit.TryEquip(equipment).IsValid);
            if (profession != null) Assert.IsTrue(unit.TryAssignProfession(profession).IsValid);
            return unit;
        }

        private Unit Working(HexCoord at, string equipment = null, string profession = null)
        {
            Unit unit = Worker(at, equipment, profession);
            ValidationResult result = _work.TryStart(unit);
            Assert.IsTrue(result.IsValid, result.ReasonKey);
            return unit;
        }

        private ResourcePool Reserve => _stockpiles.Get(Faction.Rebel).Resources;

        private Tile TileAt(HexCoord at)
        {
            Assert.IsTrue(_map.Grid.TryGet(at, out Tile tile));
            return tile;
        }

        private List<DomainEvent> Turn(int turn)
        {
            var output = new List<DomainEvent>();
            _work.Run(turn, output);
            return output;
        }

        // Pasos 1d de los turnos from…to (ambos incluidos).
        private void Turns(int from, int to)
        {
            for (int turn = from; turn <= to; turn++) Turn(turn);
        }

        // ---------- TC-WORK-01: ciclo y bucle ----------

        [Test]
        public void Run_ChacraAsignadaEnT_Entrega8EnTMas3YEnTMas6SinNuevaOrden() // TC-WORK-01
        {
            Unit unit = Working(Field, UnitTestCatalog.Taclla);                    // asignada en T = 1
            Assert.IsTrue(unit.IsBusy);

            Turns(2, 3);
            Assert.AreEqual(Fixed4.Zero, Reserve.Get(ResourceType.Food));          // nada en T+1 ni T+2
            Turn(4);
            Assert.AreEqual(U(8), Reserve.Get(ResourceType.Food));                 // 03_Balance §7.5: +8 al inicio de T+3
            Turns(5, 6);
            Assert.AreEqual(U(8), Reserve.Get(ResourceType.Food));
            Turn(7);
            Assert.AreEqual(U(16), Reserve.Get(ResourceType.Food));                // de nuevo en T+6
            Assert.IsTrue(unit.IsBusy);
        }

        [Test]
        public void Run_CicloCompleto_PublicaElEventoConLoEntregado() // TC-WORK-01
        {
            Unit unit = Working(Field, UnitTestCatalog.Taclla);
            Turns(2, 3);
            List<DomainEvent> output = Turn(4);

            Assert.AreEqual(1, output.Count);
            var done = (WorkCycleCompleted)output[0];
            Assert.AreEqual(Field, done.Tile);
            Assert.AreEqual(unit.Id, done.Worker);
            Assert.AreEqual(U(8), done.Delivered.Get(ResourceType.Food));
            Assert.IsFalse(done.Finished);
        }

        // ---------- TC-WORK-02: snapshot al empezar el ciclo ----------

        [Test]
        public void Run_MicaelaLlegaAMitadDeCiclo_ElCicloEnCursoNoCambiaYElSiguienteSuma1() // TC-WORK-02
        {
            Working(Field, UnitTestCatalog.Taclla);
            Turn(2);
            _auras.Harvest = true;                                                 // llega Micaela (aura simulada)
            Turns(3, 4);
            Assert.AreEqual(U(8), Reserve.Get(ResourceType.Food));                 // snapshot original
            Turns(5, 7);
            Assert.AreEqual(U(8 + 9), Reserve.Get(ResourceType.Food));             // 03_Balance §5: +1 Comida en el siguiente
        }

        // ---------- TC-WORK-03 y 05: el progreso vive en la casilla ----------

        [Test]
        public void Stop_ConProgreso2De3_ElQueEntraEmpiezaEn0YNoCobraElCicloAnterior() // TC-WORK-03
        {
            Unit first = Working(Field, UnitTestCatalog.Taclla);
            Turns(2, 3);
            Assert.AreEqual(2, TileAt(Field).Work.Progress);

            Assert.IsTrue(_work.Stop(first));
            Assert.IsTrue(_roster.TryMove(first.Id, Plain).IsValid);
            Unit farmer = Working(Field, UnitTestCatalog.Taclla, Farmer);
            Assert.AreEqual(0, TileAt(Field).Work.Progress);
            Assert.AreEqual(farmer.Id, TileAt(Field).Work.Worker);

            Turn(4);
            Assert.AreEqual(Fixed4.Zero, Reserve.Get(ResourceType.Food));          // nadie cobra el ciclo perdido
            Turns(5, 6);
            Assert.AreEqual(U(12), Reserve.Get(ResourceType.Food));                // ciclo completo del Agricultor
        }

        [Test]
        public void Stop_DejarElTrabajo_PermitidoProgresoPerdidoYUnidadLibre() // TC-WORK-05
        {
            Unit unit = Working(Field, UnitTestCatalog.Taclla);
            Turns(2, 3);

            Assert.IsTrue(_work.Stop(unit));
            Assert.IsFalse(unit.IsBusy);
            Assert.IsNull(TileAt(Field).Work);
            Assert.IsFalse(_work.IsWorking(unit));
            Assert.IsFalse(_work.Stop(unit));                                      // ya no trabaja
            Turns(4, 6);
            Assert.AreEqual(Fixed4.Zero, Reserve.Get(ResourceType.Food));
        }

        [Test]
        public void TryStart_TrabajadorOcupado_NoPuedeMoverseNiEquipar() // TC-WORK-05 (I6)
        {
            Unit unit = Working(Field, UnitTestCatalog.Taclla);
            Assert.IsTrue(unit.IsBusy);                                            // Mover y Equipar ya rechazan con unit.busy (TC-CMD-02)
            Assert.AreEqual(Unit.BusyReason, _work.CanStart(unit).ReasonKey);
        }

        // ---------- TC-WORK-04: un trabajador por casilla (I11) ----------

        [Test]
        public void TryStart_CasillaConTrabajador_SegundaUnidadNoPuedeEntrar() // TC-WORK-04
        {
            Working(Field, UnitTestCatalog.Taclla);
            Assert.IsFalse(_roster.TryAdd(UnitIds.Comunero, Field, out _).IsValid); // una unidad por casilla (I23)
        }

        [Test]
        public void TryStart_ObrajeTrabajadoEnBucle_NoAdmiteOrdenDeFabricacion() // TC-WORK-04 (I11, decisión 26-11)
        {
            Working(Mill);
            var items = new[] { new ItemRules(UnitTestCatalog.Lasso, Res(textiles: 1), 1, "obraje") };
            var production = new ProductionSystem(items, Buildings, _map, _roster, Catalog(), _stockpiles, 1);
            Reserve.AddAll(Res(textiles: 5));

            Assert.AreEqual(ProductionSystem.TileOccupied, production.CanStart(Faction.Rebel, Mill, UnitTestCatalog.Lasso).ReasonKey);
        }

        // ---------- TC-WORK-06: bonos ----------

        [Test]
        public void TryStart_AgricultorEnChacra_Rinde12() // TC-WORK-06
        {
            Working(Field, UnitTestCatalog.Taclla, Farmer);
            Turns(2, 4);
            Assert.AreEqual(U(12), Reserve.Get(ResourceType.Food));                // 03_Balance §7.5: 8 × 1,5
        }

        [Test]
        public void TryStart_AgricultorConMicaela_Rinde13() // TC-WORK-06; decisión 26-11 P4
        {
            _auras.Harvest = true;
            Working(Field, UnitTestCatalog.Taclla, Farmer);
            Turns(2, 4);
            Assert.AreEqual(U(13), Reserve.Get(ResourceType.Food));                // primero ×1,5, después +1
        }

        [Test]
        public void TryStart_PastorConMicaelaEnCorralDeTinta_7Comida3Textil() // decisión 26-11 P4
        {
            _auras.Harvest = true;
            Working(TintaPen, UnitTestCatalog.Lasso, Shepherd);
            Turns(2, 3);
            Assert.AreEqual(U(7), Reserve.Get(ResourceType.Food));                 // 4 × 1,5 + 1
            Assert.AreEqual(U(3), Reserve.Get(ResourceType.Textiles));             // 2 × 1,5; Micaela solo suma Comida
        }

        [Test]
        public void CanStart_PastorConLazoEnLaChacra_LeFaltaLaTaclla() // 11_TDD §6.7: la herramienta concede el trabajo
        {
            Unit unit = Worker(Field, UnitTestCatalog.Lasso, Shepherd);
            Assert.AreEqual(WorkSystem.NoTool, _work.CanStart(unit).ReasonKey);    // con lazo no se cosecha
        }

        // ---------- TC-WORK-07 y 08: tala ----------

        [Test]
        public void Run_TalarStock30_Tras6CiclosStock0YElBosqueSigue() // TC-WORK-07
        {
            Unit unit = Working(Forest, UnitTestCatalog.Axe);
            Turns(2, 13);                                                          // 6 ciclos de 2 turnos: entregas en T+2…T+12

            Assert.AreEqual(U(30), Reserve.Get(ResourceType.Wood));                // 03_Balance §7.5: +5 por ciclo
            Assert.AreEqual(Fixed4.Zero, TileAt(Forest).WoodStock);
            Assert.AreEqual(CoverType.Forest, TileAt(Forest).Cover);               // sigue dando defensa y ocultamiento
            Assert.IsFalse(unit.IsBusy);
            Assert.IsNull(TileAt(Forest).Work);
            Assert.AreEqual(WorkSystem.Depleted, _work.CanStart(unit).ReasonKey);  // no se puede asignar más tala
        }

        [Test]
        public void Run_UltimoCicloDeLaTala_EventoTerminado() // TC-WORK-07
        {
            Working(Forest, UnitTestCatalog.Axe);
            Turns(2, 12);
            var done = (WorkCycleCompleted)Turn(13)[0];
            Assert.IsTrue(done.Finished);
        }

        [Test]
        public void CanStart_TalarSinHacha_NoDisponibleConRazon() // TC-WORK-08
        {
            Unit unit = Worker(Forest, UnitTestCatalog.Taclla);
            Assert.AreEqual(WorkSystem.NoTool, _work.CanStart(unit).ReasonKey);
            Assert.AreEqual(WorkKind.Chop, _work.KindAt(Forest));
        }

        // ---------- TC-ACT-05: herramienta ----------

        [Test]
        public void CanStart_ChacraSinTaclla_NoDisponibleConRazon() // TC-ACT-05
        {
            Unit unit = Worker(Field);
            ValidationResult result = _work.TryStart(unit);
            Assert.AreEqual(WorkSystem.NoTool, result.ReasonKey);
            Assert.IsFalse(unit.IsBusy);
            Assert.IsNull(TileAt(Field).Work);
        }

        // ---------- TC-WORK-09: lotes de la Casa del corregidor ----------

        [Test]
        public void Run_CasaDelCorregidor_Maximo6LotesYLuegoNoRinde() // TC-WORK-09
        {
            Unit unit = Working(Manor, UnitTestCatalog.Pickaxe);
            Turns(2, 13);                                                          // 6 ciclos de 2 turnos

            Assert.AreEqual(U(18), Reserve.Get(ResourceType.Metal));               // 03_Balance §7.5: 6 × 3
            Assert.AreEqual(6, TileAt(Manor).Building.LotsTaken);
            Assert.IsFalse(unit.IsBusy);
            Assert.AreEqual(WorkSystem.Depleted, _work.CanStart(unit).ReasonKey);
        }

        [Test]
        public void TryStart_CasaDelCorregidorConMartilloYLogistica_Ciclo1() // 03_Balance §5 y §7.5
        {
            _auras.Logistics = true;
            Working(Manor, UnitTestCatalog.Hammer);
            Assert.AreEqual(1, TileAt(Manor).Work.CycleTurns);                     // 2 − 1
            Turn(2);
            Assert.AreEqual(U(3), Reserve.Get(ResourceType.Metal));
        }

        [Test]
        public void TryStart_ObrajeSinHerramientaConLogistica_Ciclo1YTextil() // 03_Balance §7.5
        {
            _auras.Logistics = true;
            Working(Mill);
            Assert.AreEqual(1, TileAt(Mill).Work.CycleTurns);
            Turn(2);
            Assert.AreEqual(U(3), Reserve.Get(ResourceType.Textiles));
        }

        [Test]
        public void TryStart_ChacraConLogistica_NoAcortaElCiclo() // decisión 26-11 P4: solo Obraje y Casa del corregidor
        {
            _auras.Logistics = true;
            Working(Field, UnitTestCatalog.Taclla);
            Assert.AreEqual(3, TileAt(Field).Work.CycleTurns);
        }

        // ---------- TC-WORK-10: rebaño fuera de la ciudad ----------

        [Test]
        public void Run_RebanoFueraDeLaCiudad_ComidaSinTextilYSinMicaela() // TC-WORK-10; decisión 26-11 P4
        {
            _auras.Harvest = true;
            Working(Flock, UnitTestCatalog.Lasso);
            Turns(2, 3);
            Assert.AreEqual(U(4), Reserve.Get(ResourceType.Food));
            Assert.AreEqual(Fixed4.Zero, Reserve.Get(ResourceType.Textiles));
        }

        [Test]
        public void CanStart_RebanoSinLazo_NoDisponible() // 11_TDD §6.7
        {
            Assert.AreEqual(WorkSystem.NoTool, _work.CanStart(Worker(Flock)).ReasonKey);
        }

        // ---------- TC-WORK-11: caza a la carga ----------

        [Test]
        public void Run_CazaDeVizcachas_VaALaCargaConTopeNoALaReserva() // TC-WORK-11
        {
            Unit unit = Working(Hunt);                                             // sin herramienta
            Turns(2, 3);
            Assert.AreEqual(U(3), unit.Rations);                                   // 03_Balance §7.5: +3 a su carga
            Assert.AreEqual(Fixed4.Zero, Reserve.Get(ResourceType.Food));
            Turns(4, 7);
            Assert.AreEqual(U(8), unit.Rations);                                   // 03_Balance §7.1: tope 8 (3 + 3 + 3 → 8)
        }

        // ---------- TC-WORK-12 y 13: frutales ----------

        [Test]
        public void TryStart_FrutalesConUnidadArmada_Recolecta4ASuCarga() // TC-WORK-12
        {
            Unit unit = Working(Orchard, UnitTestCatalog.Spear);                   // también armada
            Turns(2, 3);
            Assert.AreEqual(U(4), unit.Rations);
            Assert.AreEqual(Fixed4.Zero, Reserve.Get(ResourceType.Food));
        }

        [Test]
        public void TryStart_FrutalesConAgricultor_SinBonoDeProfesionNiDeMicaela() // 03_Balance §7.5
        {
            _auras.Harvest = true;
            Unit unit = Working(Orchard, UnitTestCatalog.Taclla, Farmer);
            Turns(2, 3);
            Assert.AreEqual(U(4), unit.Rations);
        }

        [Test]
        public void Run_FrutalesStock12_3CiclosYLaUnidadQuedaLibreConElNodoAgotado() // TC-WORK-13
        {
            Unit unit = Working(Orchard);
            var delivered = new List<Fixed4>();
            for (int turn = 2; turn <= 9; turn++)
                foreach (DomainEvent e in Turn(turn))
                    delivered.Add(((WorkCycleCompleted)e).Delivered.Get(ResourceType.Food));

            CollectionAssert.AreEqual(new[] { U(4), U(4), U(4) }, delivered);      // 3 ciclos de +4 y nada más
            Assert.AreEqual(U(8), unit.Rations);                                   // la carga topa en 8 (03_Balance §7.1)
            Assert.IsFalse(unit.IsBusy);
            Assert.IsNull(TileAt(Orchard).Work);
            Assert.IsNotNull(TileAt(Orchard).Resource);                            // el nodo sigue en la casilla
            Assert.IsTrue(TileAt(Orchard).Resource.IsDepleted);
            Assert.AreEqual(WorkSystem.Depleted, _work.CanStart(unit).ReasonKey);
        }

        [Test]
        public void Run_FrutalesConMenosStockQueElRendimiento_EntregaElResto() // TC-WORK-13
        {
            TileAt(Orchard).Resource.RemainingStock = U(6);
            Unit unit = Working(Orchard);
            Turns(2, 5);
            Assert.AreEqual(U(6), unit.Rations);                                   // 4 + 2
            Assert.IsFalse(unit.IsBusy);
        }

        // ---------- Fuentes y dueño (decisiones 26-11 P2, P3 y P7) ----------

        [Test]
        public void CanStart_MaizSinChacra_NoHayNadaQueTrabajar() // 02 §4.1; decisión 26-11 P3
        {
            Assert.AreEqual(WorkSystem.NotWorkable, _work.CanStart(Worker(WildMaize, UnitTestCatalog.Taclla)).ReasonKey);
        }

        [Test]
        public void CanStart_CasillaSinNada_NoHayNadaQueTrabajar()
        {
            Assert.AreEqual(WorkSystem.NotWorkable, _work.CanStart(Worker(Plain)).ReasonKey);
            Assert.IsNull(_work.KindAt(Plain));
        }

        [Test]
        public void CanStart_ObrajeDelOtroBando_EdificioAjeno() // decisión 26-11 P7
        {
            Assert.AreEqual(BuildingLocator.NotOwned, _work.CanStart(Worker(EnemyMill)).ReasonKey);
        }

        [Test]
        public void CanStart_ChacraSinDueno_CualquieraLaTrabaja() // decisión 26-11 P7
        {
            Assert.IsTrue(_work.CanStart(Worker(Field, UnitTestCatalog.Taclla)).IsValid);
        }

        // ---------- Orden Trabajar ⇄ Dejar el trabajo (decisión 26-11 P5) ----------

        [Test]
        public void WorkAction_UnidadLibre_TrabajarConSuRazon()
        {
            var action = new WorkAction(_work);
            Unit unit = Worker(Field);
            Assert.AreEqual("action.work", action.NameKeyFor(unit));
            Assert.AreEqual(WorkSystem.NoTool, action.CanExecute(unit, null).ReasonKey);
        }

        [Test]
        public void WorkAction_UnidadTrabajando_DejarElTrabajoHabilitada()
        {
            var action = new WorkAction(_work);
            Unit unit = Working(Field, UnitTestCatalog.Taclla);
            Assert.AreEqual("action.stopWork", action.NameKeyFor(unit));
            Assert.IsTrue(action.CanExecute(unit, null).IsValid);                  // única orden de una unidad Ocupada por trabajo

            Assert.IsTrue(action.Toggle(unit).IsValid);
            Assert.IsFalse(unit.IsBusy);
            Assert.AreEqual("action.work", action.NameKeyFor(unit));
        }

        [Test]
        public void WorkAction_UnidadOcupadaFabricando_RechazadaConUnitBusy() // decisión 26-11 P5
        {
            var action = new WorkAction(_work);
            Unit unit = Worker(Field, UnitTestCatalog.Taclla);
            unit.IsBusy = true;                                                    // como si fabricara (#32)
            Assert.AreEqual(Unit.BusyReason, action.CanExecute(unit, null).ReasonKey);
            Assert.AreEqual("action.work", action.NameKeyFor(unit));
        }

        [Test]
        public void WorkAction_EnElCatalogo_DejarElTrabajoEsLaUnicaHabilitada() // TC-WORK-05; decisión 26-11 P5
        {
            var catalog = new ActionCatalog(new IUnitAction[] { new MoveAction(), new WorkAction(_work) });
            var context = new ActionContext(_roster, _map.Grid, new MovePlanner(_map.Grid, TestConfigBuilder.NewMovementCost(), _roster), null, _map);
            Unit unit = Working(Field, UnitTestCatalog.Taclla);

            IReadOnlyList<AvailableAction> entries = catalog.GetAvailableActions(unit, context);
            Assert.AreEqual(Unit.BusyReason, entries[0].ReasonKey);                // Mover: rechazado
            Assert.AreEqual("action.move", entries[0].NameKey);
            Assert.AreEqual(ActionTextKeys.StopWork, entries[1].NameKey);
            Assert.IsTrue(entries[1].IsEnabled);
        }

        [Test]
        public void CommandSlots_Casilla11_EsTrabajar()
        {
            Assert.IsTrue(CommandSlots.TryGetSlotOf(UnitActionId.Work, out CommandSlot slot));
            Assert.AreEqual(11, slot.Number);
        }
    }
}
