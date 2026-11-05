using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Pathfinding;

namespace TupacAmaru.Tests.EditMode
{
    public class MovementCostTests
    {
        private const int East = 0;

        private static MapGrid NewGrid() => new MapGrid(7, 7, TerrainIds.Valle);

        private static readonly HexCoord Origin = new OffsetCoord(3, 3).ToHex();

        /// <summary>Costo de pasar de la casilla de origen a su vecina del este.</summary>
        private static Fixed4? CostEast(MapGrid grid, MovementCost cost = null)
        {
            cost = cost ?? TestConfigBuilder.NewMovementCost();
            Tile from = grid.Get(Origin);
            Tile to = grid.Get(Origin.Neighbor(East));
            return cost.TryGetEnterCost(from, East, to, out Fixed4 result) ? result : (Fixed4?)null;
        }

        private static Tile Target(MapGrid grid) => grid.Get(Origin.Neighbor(East));

        [Test]
        public void EnterCost_ValleLlano_CuestaUno() // TC-MOV-01
        {
            Assert.AreEqual(Fixed4.One, CostEast(NewGrid()));
        }

        [TestCase(TerrainIds.Valle, 4)]     // 03_Balance §6.1: valle 1
        [TestCase(TerrainIds.Pradera, 4)]   // 03_Balance §6.1: pradera 1
        [TestCase(TerrainIds.Puna, 8)]      // 03_Balance §6.1: puna 2
        [TestCase(TerrainIds.Ciudad, 4)]    // 03_Balance §6.1: ciudad 1
        public void EnterCost_CadaTerrenoPlano_CuestaSuCostoBase(string terrain, int expectedQuarters)
        {
            MapGrid grid = NewGrid();
            Target(grid).Terrain = terrain;
            Assert.AreEqual(expectedQuarters, CostEast(grid).Value.Quarters);
        }

        [Test]
        public void EnterCost_Laguna_EsIntransitable() // TC-MOV-03
        {
            MapGrid grid = NewGrid();
            Target(grid).Terrain = TerrainIds.Laguna;
            Assert.IsNull(CostEast(grid));
        }

        [Test]
        public void EnterCost_LagunaConMontana_SigueIntransitable()
        {
            MapGrid grid = NewGrid();
            Target(grid).Terrain = TerrainIds.Laguna;
            Target(grid).Relief = Relief.Mountain;
            Assert.IsNull(CostEast(grid));
        }

        [Test]
        public void EnterCost_ValleConColina_CuestaDos() // TC-MOV-06: 1 + 1
        {
            MapGrid grid = NewGrid();
            Target(grid).Relief = Relief.Hill;
            Assert.AreEqual(Fixed4.FromUnits(2), CostEast(grid));
        }

        [Test]
        public void EnterCost_MontanaSobreValle_CuestaTresFijo() // 03_Balance §6.1: montaña 3 fijo (reemplaza al terreno)
        {
            MapGrid grid = NewGrid();
            Target(grid).Relief = Relief.Mountain;
            Assert.AreEqual(Fixed4.FromUnits(3), CostEast(grid));
        }

        [Test]
        public void EnterCost_MontanaSobrePuna_SigueCostandoTres() // el terreno no suma: la montaña lo reemplaza
        {
            MapGrid grid = NewGrid();
            Target(grid).Terrain = TerrainIds.Puna;
            Target(grid).Relief = Relief.Mountain;
            Assert.AreEqual(Fixed4.FromUnits(3), CostEast(grid));
        }

        [Test]
        public void EnterCost_PunaConColina_CuestaTres() // 03_Balance §6.1: 2 + 1
        {
            MapGrid grid = NewGrid();
            Target(grid).Terrain = TerrainIds.Puna;
            Target(grid).Relief = Relief.Hill;
            Assert.AreEqual(Fixed4.FromUnits(3), CostEast(grid));
        }

        [Test]
        public void EnterCost_ValleConBosque_SumaUno() // 03_Balance §6.1: bosque +1
        {
            MapGrid grid = NewGrid();
            Target(grid).Cover = CoverType.Forest;
            Assert.AreEqual(Fixed4.FromUnits(2), CostEast(grid));
        }

        [Test]
        public void EnterCost_CaminoReal_CuestaMedio() // TC-MOV-02
        {
            MapGrid grid = NewGrid();
            RoadNetwork.SetRoad(grid, Origin.Neighbor(East), RoadLevel.RoyalRoad);
            Assert.AreEqual(Fixed4.Half, CostEast(grid));
        }

        [Test]
        public void EnterCost_Sendero_CuestaTresCuartos() // TC-MOV-07: −25 %
        {
            MapGrid grid = NewGrid();
            RoadNetwork.SetRoad(grid, Origin.Neighbor(East), RoadLevel.Trail);
            Assert.AreEqual(Fixed4.ThreeQuarters, CostEast(grid));
        }

        [Test]
        public void EnterCost_MontanaConCaminoReal_CuestaUnoYMedio() // TC-MOV-05: 3 × 0,5
        {
            MapGrid grid = NewGrid();
            Target(grid).Relief = Relief.Mountain;
            RoadNetwork.SetRoad(grid, Origin.Neighbor(East), RoadLevel.RoyalRoad);
            Assert.AreEqual(Fixed4.FromQuarters(6), CostEast(grid));
        }

        [Test]
        public void EnterCost_CaminoQueBajariaDelMinimo_CuestaElMinimo() // TC-MOV-08
        {
            // Terreno de prueba con costo 0,5: con camino real quedaría 0,25, por debajo del mínimo de 03_Balance §6.1 (0,5).
            MovementCost cost = TestConfigBuilder.NewMovementCost(extraTerrain: new TerrainRules("rapido", false, false, Fixed4.Half));
            MapGrid grid = NewGrid();
            Target(grid).Terrain = "rapido";
            RoadNetwork.SetRoad(grid, Origin.Neighbor(East), RoadLevel.RoyalRoad);
            Assert.AreEqual(Fixed4.Half, CostEast(grid, cost));
        }

        [Test]
        public void EnterCost_ColinaConBosqueYCaminoReal_AplicaElCaminoAlTotal()
        {
            // (1 valle + 1 colina + 1 bosque) × 0,5 = 1,5 — 03_Balance §6.1: el camino se aplica al final.
            MapGrid grid = NewGrid();
            Target(grid).Relief = Relief.Hill;
            Target(grid).Cover = CoverType.Forest;
            RoadNetwork.SetRoad(grid, Origin.Neighbor(East), RoadLevel.RoyalRoad);
            Assert.AreEqual(Fixed4.FromQuarters(6), CostEast(grid));
        }

        [Test]
        public void EnterCost_CruzarRioSinCamino_SumaUno() // TC-MOV-11: 1 + 1
        {
            MapGrid grid = NewGrid();
            RiverNetwork.SetEdge(grid, Origin, East, true);
            Assert.AreEqual(Fixed4.FromUnits(2), CostEast(grid));
        }

        [Test]
        public void EnterCost_RioSoloCuentaAlCruzar_LaSiguienteCasillaNoPagaRecargo() // TC-MOV-11
        {
            MapGrid grid = NewGrid();
            RiverNetwork.SetEdge(grid, Origin, East, true);
            MovementCost cost = TestConfigBuilder.NewMovementCost();

            Tile across = grid.Get(Origin.Neighbor(East));
            Tile next = grid.Get(Origin.Neighbor(East).Neighbor(East));
            Assert.IsTrue(cost.TryGetEnterCost(across, East, next, out Fixed4 result));
            Assert.AreEqual(Fixed4.One, result);
        }

        [Test]
        public void EnterCost_CruzarRioPorCaminoReal_NoPagaRecargo() // TC-MOV-12: puente o vado
        {
            MapGrid grid = NewGrid();
            RoadNetwork.SetRoad(grid, Origin, RoadLevel.RoyalRoad);
            RoadNetwork.SetRoad(grid, Origin.Neighbor(East), RoadLevel.RoyalRoad);
            RiverNetwork.SetEdge(grid, Origin, East, true);
            Assert.AreEqual(Fixed4.Half, CostEast(grid));
        }

        [Test]
        public void EnterCost_CruzarRioPorSendero_SiPagaRecargo() // TC-MOV-12
        {
            MapGrid grid = NewGrid();
            RoadNetwork.SetRoad(grid, Origin, RoadLevel.Trail);
            RoadNetwork.SetRoad(grid, Origin.Neighbor(East), RoadLevel.Trail);
            RiverNetwork.SetEdge(grid, Origin, East, true);
            Assert.AreEqual(Fixed4.FromQuarters(7), CostEast(grid)); // 0,75 + 1
        }

        [Test]
        public void EnterCost_CruzarRioConCaminoRealSoloEnUnaCasilla_SiPagaRecargo() // TC-MOV-12
        {
            MapGrid grid = NewGrid();
            RoadNetwork.SetRoad(grid, Origin.Neighbor(East), RoadLevel.RoyalRoad);
            RiverNetwork.SetEdge(grid, Origin, East, true);
            Assert.AreEqual(Fixed4.FromQuarters(6), CostEast(grid)); // 0,5 + 1
        }

        [Test]
        public void EnterCost_TerrenoSinReglas_LanzaExcepcion()
        {
            MapGrid grid = NewGrid();
            Target(grid).Terrain = "desconocido";
            Assert.Throws<ArgumentException>(() => CostEast(grid));
        }

        [Test]
        public void Rules_CostosInvalidos_LanzanExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new TerrainRules("x", false, false, Fixed4.FromQuarters(-1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new RoadRules(0, 75));
            Assert.Throws<ArgumentOutOfRangeException>(() => new RoadRules(50, 101));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MovementRules(Fixed4.Zero, Fixed4.One, true));
            Assert.Throws<ArgumentException>(() => new MovementRules(Fixed4.Half, Fixed4.FromQuarters(-1), true));
        }
    }
}
