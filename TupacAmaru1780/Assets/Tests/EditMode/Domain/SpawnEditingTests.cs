using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Map.Authoring;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Posiciones iniciales (decisión 23-10): TC-MAP-20 a (dos unidades en una casilla), b (los marcadores sí pueden
    /// compartir) y c (agua). Una unidad por casilla es la invariante I23.
    /// </summary>
    public class SpawnEditingTests
    {
        private const int Width = 8;
        private const int Height = 6;

        private static readonly TerrainLayerRules Rules = TestLayerRules.New();
        private static readonly SpawnSideRules Sides = TestConfigBuilder.SpawnSides();

        private static TileSpec[] NewTiles()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            return tiles;
        }

        private static SpawnSpec Rebel(string unitId, int col, int row) => new SpawnSpec(SpawnSide.Rebel, unitId, col, row);

        private static SpawnSpec Realist(string unitId, int col, int row) => new SpawnSpec(SpawnSide.Realist, unitId, col, row);

        private static ValidationResult Place(SpawnSpec[] spawns, SpawnSpec spawn, out SpawnSpec[] result, TileSpec[] tiles = null) =>
            SpawnEditing.TryPlace(spawns, tiles ?? NewTiles(), Width, Height, spawn, Rules, Sides, out result);

        [Test]
        public void TryPlace_UnidadEnCasillaLibre_LaAgregaAlFinal()
        {
            SpawnSpec[] spawns = { Rebel(UnitIds.Comunero, 1, 1) };

            ValidationResult result = Place(spawns, Rebel(UnitIds.Comunero, 2, 1), out SpawnSpec[] list);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(2, list.Length);
            Assert.AreEqual(new OffsetCoord(2, 1), list[1].Position);
            Assert.AreEqual(1, spawns.Length, "la lista original no se modifica");
        }

        [Test]
        public void TryPlace_DosUnidadesEnLaMismaCasilla_EsRechazado() // TC-MAP-20 (a); I23
        {
            SpawnSpec[] spawns = { Rebel(UnitIds.Comunero, 1, 1) };

            ValidationResult result = Place(spawns, Rebel(UnitIds.Comunero, 1, 1), out SpawnSpec[] list);

            Assert.AreEqual(SpawnEditing.Occupied, result.ReasonKey);
            Assert.AreEqual(1, list.Length);
        }

        [Test]
        public void TryPlace_UnidadRealistaSobreUnaRebelde_TambienEsRechazado() // I23 no distingue de bando
        {
            SpawnSpec[] spawns = { Rebel(UnitIds.Comunero, 1, 1) };

            ValidationResult result = Place(spawns, Realist(UnitIds.LineSoldier, 1, 1), out _);

            Assert.AreEqual(SpawnEditing.Occupied, result.ReasonKey);
        }

        [Test]
        public void TryPlace_CaballoJuntoAUnaUnidad_EsPermitido() // TC-MAP-20 (b); 02_LDD §5.1: caballos en el Establo
        {
            SpawnSpec[] spawns = { Rebel(UnitIds.Comunero, 1, 1) };

            ValidationResult result = Place(spawns, Rebel(UnitIds.Horse, 1, 1), out SpawnSpec[] list);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(2, list.Length);
        }

        [Test]
        public void TryPlace_UnidadSobreUnMarcador_EsPermitido() // TC-MAP-20 (b): el orden no importa
        {
            SpawnSpec[] spawns = { Rebel(UnitIds.PackAnimal, 1, 1) };

            ValidationResult result = Place(spawns, Rebel(UnitIds.Comunero, 1, 1), out SpawnSpec[] list);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(2, list.Length);
        }

        [Test]
        public void TryPlace_DosMarcadoresEnLaMismaCasilla_EsPermitido() // TC-MAP-20 (b): caballo y animal_carga comparten
        {
            SpawnSpec[] spawns = { Rebel(UnitIds.Horse, 1, 1), Rebel(UnitIds.Horse, 1, 1) };

            ValidationResult result = Place(spawns, Rebel(UnitIds.PackAnimal, 1, 1), out SpawnSpec[] list);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(3, list.Length);
        }

        [Test]
        public void TryPlace_SobreAgua_EsRechazadoPorAgua() // TC-MAP-20 (c); decisión 22-10
        {
            TileSpec[] tiles = NewTiles();
            tiles[1 * Width + 1].Terrain = TerrainIds.Laguna;

            ValidationResult result = Place(new SpawnSpec[0], Rebel(UnitIds.Comunero, 1, 1), out SpawnSpec[] list, tiles);

            Assert.AreEqual(TerrainLayerRules.Water, result.ReasonKey);
            Assert.AreEqual(0, list.Length);
        }

        [Test]
        public void TryPlace_MarcadorSobreAgua_TambienEsRechazado() // un caballo tampoco flota
        {
            TileSpec[] tiles = NewTiles();
            tiles[1 * Width + 1].Terrain = TerrainIds.Laguna;

            ValidationResult result = Place(new SpawnSpec[0], Rebel(UnitIds.Horse, 1, 1), out _, tiles);

            Assert.AreEqual(TerrainLayerRules.Water, result.ReasonKey);
        }

        [TestCase(-1, 0)]
        [TestCase(0, -1)]
        [TestCase(Width, 0)]
        [TestCase(0, Height)]
        public void TryPlace_FueraDelMapa_EsRechazado(int col, int row)
        {
            ValidationResult result = Place(new SpawnSpec[0], Rebel(UnitIds.Comunero, col, row), out _);

            Assert.AreEqual(SpawnEditing.OutsideMap, result.ReasonKey);
        }

        [TestCase("")]
        [TestCase(null)]
        public void TryPlace_SinId_EsRechazado(string unitId)
        {
            ValidationResult result = Place(new SpawnSpec[0], Rebel(unitId, 1, 1), out _);

            Assert.AreEqual(SpawnEditing.IdEmpty, result.ReasonKey);
        }

        [Test]
        public void RemoveAt_QuitaTodasLasPosicionesDeLaCasilla()
        {
            SpawnSpec[] spawns =
            {
                Rebel(UnitIds.Comunero, 1, 1), Rebel(UnitIds.Horse, 1, 1), Rebel(UnitIds.Comunero, 2, 1)
            };

            int removed = SpawnEditing.RemoveAt(spawns, new OffsetCoord(1, 1), out SpawnSpec[] list);

            Assert.AreEqual(2, removed);
            Assert.AreEqual(1, list.Length);
            Assert.AreEqual(new OffsetCoord(2, 1), list[0].Position);
        }

        [Test]
        public void RemoveAt_CasillaSinPosiciones_NoCambiaNada()
        {
            SpawnSpec[] spawns = { Rebel(UnitIds.Comunero, 1, 1) };

            int removed = SpawnEditing.RemoveAt(spawns, new OffsetCoord(5, 5), out SpawnSpec[] list);

            Assert.AreEqual(0, removed);
            Assert.AreEqual(1, list.Length);
        }

        [Test]
        public void Resize_ConservaLasPosicionesDentroYQuitaLasQueQuedanFuera()
        {
            var spec = new MapSpec(Width, Height, NewTiles(), null, new SettlementSpec[0], new[]
            {
                Rebel(UnitIds.Comunero, 1, 1),
                Realist(UnitIds.LineSoldier, 7, 5)    // queda fuera al achicar a 4 × 3
            });

            MapSpec smaller = MapSpecEditing.Resize(spec, 4, 3, TerrainIds.Valle);

            Assert.AreEqual(1, smaller.Spawns.Length);
            Assert.AreEqual(UnitIds.Comunero, smaller.Spawns[0].UnitId);
        }

        [Test]
        public void Resize_Agrandar_ConservaTodasLasPosiciones()
        {
            var spec = new MapSpec(Width, Height, NewTiles(), null, new SettlementSpec[0], new[] { Realist(UnitIds.Lookout, 7, 5) });

            MapSpec bigger = MapSpecEditing.Resize(spec, 10, 8, TerrainIds.Valle);

            Assert.AreEqual(1, bigger.Spawns.Length);
        }

        [Test]
        public void TryPlace_DragonRebelde_EsRechazadoPorBando() // decisión 23-10: un dragón no es rebelde
        {
            ValidationResult result = Place(new SpawnSpec[0], Rebel(UnitIds.Dragoon, 1, 1), out SpawnSpec[] list);

            Assert.AreEqual(SpawnSideRules.WrongSide, result.ReasonKey);
            Assert.AreEqual(0, list.Length);
        }

        [Test]
        public void TryPlace_CaballoRealista_EsRechazadoPorBando() // caballo y animal_carga: solo rebeldes
        {
            Assert.AreEqual(SpawnSideRules.WrongSide, Place(new SpawnSpec[0], Realist(UnitIds.Horse, 1, 1), out _).ReasonKey);
        }

        [Test]
        public void TryPlace_Aviles_NoEsPosicionInicial() // llega por evento, 03_Balance §10.4
        {
            Assert.AreEqual(SpawnSideRules.NotAllowed, Place(new SpawnSpec[0], Realist(UnitIds.Aviles, 1, 1), out _).ReasonKey);
        }

        [Test]
        public void Describe_PosicionInicial_TieneNombreEnEspanol()
        {
            Assert.AreEqual("posición inicial", TerrainLayerRules.Describe(MapLayer.Spawn));
        }
    }
}
