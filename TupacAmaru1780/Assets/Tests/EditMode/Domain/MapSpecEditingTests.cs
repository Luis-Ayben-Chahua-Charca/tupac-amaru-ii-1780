using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Map.Authoring;

namespace TupacAmaru.Tests.EditMode
{
    public class MapSpecEditingTests
    {
        private const int Width = 8;
        private const int Height = 6;

        private static TileSpec[] NewTiles()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            return tiles;
        }

        private static int Index(int col, int row) => row * Width + col;

        // Las capas se pintan con las reglas de agua de 07 §6.1.8: la laguna solo admite terreno.
        private static BrushResult Paint(TileSpec[] tiles, IReadOnlyList<int> indices, TileBrush brush)
        {
            OffsetCoord? plaza = null;
            return MapSpecEditing.Apply(tiles, Width, Height, indices, brush, TestLayerRules.New(), ref plaza);
        }

        private static List<int> Brush(int col, int row, int radius)
        {
            var result = new List<int>();
            MapSpecEditing.BrushIndices(Width, Height, new OffsetCoord(col, row), radius, result);
            return result;
        }

        // ---------- casillas del pincel ----------

        [Test]
        public void BrushIndices_RadioCero_EsUnaCasilla()
        {
            CollectionAssert.AreEqual(new[] { Index(3, 3) }, Brush(3, 3, 0));
        }

        [Test]
        public void BrushIndices_RadioUno_SonLaCasillaYSusSeisVecinas()
        {
            List<int> indices = Brush(3, 3, 1);
            Assert.AreEqual(7, indices.Count);
            Assert.Contains(Index(3, 3), indices);
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                OffsetCoord neighbor = OffsetCoord.FromHex(new OffsetCoord(3, 3).ToHex().Neighbor(direction));
                Assert.Contains(Index(neighbor.Col, neighbor.Row), indices);
            }
        }

        [Test]
        public void BrushIndices_EnLaEsquina_NoSaleDelMapa()
        {
            List<int> indices = Brush(0, 0, 2);
            Assert.IsTrue(indices.All(index => index >= 0 && index < Width * Height));
            Assert.Less(indices.Count, 19); // un radio 2 completo tendría 19 casillas
        }

        [Test]
        public void BrushIndices_RadioNegativo_LanzaExcepcion()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => Brush(1, 1, -1));
        }

        // ---------- pintar una capa (TC-MAP-13: solo cambia la capa elegida) ----------

        [Test]
        public void Apply_Terreno_SoloCambiaElTerreno() // TC-MAP-13
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(2, 2)] = new TileSpec
            {
                Terrain = TerrainIds.Valle, Relief = Relief.Hill, Cover = CoverType.Forest, WoodStockQuarters = 120,
                ResourceId = "maiz", Road = RoadLevel.Trail, RiverBits = 3, DefenseBonus = 2, BuildingId = "tambo"
            };

            Paint(tiles, new[] { Index(2, 2) }, TileBrush.ForTerrain(TerrainIds.Puna));

            TileSpec after = tiles[Index(2, 2)];
            Assert.AreEqual(TerrainIds.Puna, after.Terrain);
            Assert.AreEqual(Relief.Hill, after.Relief);
            Assert.AreEqual(CoverType.Forest, after.Cover);
            Assert.AreEqual(120, after.WoodStockQuarters);
            Assert.AreEqual("maiz", after.ResourceId);
            Assert.AreEqual(RoadLevel.Trail, after.Road);
            Assert.AreEqual(3, after.RiverBits);
            Assert.AreEqual(2, after.DefenseBonus);
            Assert.AreEqual("tambo", after.BuildingId);
        }

        [Test]
        public void Apply_Relieve_NoCambiaTerrenoNiCobertura() // TC-MAP-01, TC-MAP-13
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)].Cover = CoverType.Forest;

            Paint(tiles, new[] { Index(1, 1) }, TileBrush.ForRelief(Relief.Mountain));

            Assert.AreEqual(Relief.Mountain, tiles[Index(1, 1)].Relief);
            Assert.AreEqual(TerrainIds.Valle, tiles[Index(1, 1)].Terrain);
            Assert.AreEqual(CoverType.Forest, tiles[Index(1, 1)].Cover);
        }

        [Test]
        public void Apply_Cobertura_GuardaElStockDeMadera()
        {
            TileSpec[] tiles = NewTiles();
            int stock = Fixed4.FromUnits(30).Quarters; // 03_Balance §6.1: stock de madera 30

            Paint(tiles, new[] { Index(4, 1) }, TileBrush.ForCover(CoverType.Forest, stock));

            Assert.AreEqual(CoverType.Forest, tiles[Index(4, 1)].Cover);
            Assert.AreEqual(stock, tiles[Index(4, 1)].WoodStockQuarters);
        }

        [Test]
        public void Apply_BosqueSobreBosque_SobrescribeElStockSinBorrarAntes()
        {
            // Repintar un bosque con otro stock lo cambia directamente; no hace falta borrar la cobertura antes.
            TileSpec[] tiles = NewTiles();
            tiles[Index(4, 1)].Cover = CoverType.Forest;
            tiles[Index(4, 1)].WoodStockQuarters = Fixed4.FromUnits(30).Quarters;
            int nuevo = Fixed4.FromUnits(18).Quarters;

            BrushResult result = Paint(tiles, new[] { Index(4, 1) }, TileBrush.ForCover(CoverType.Forest, nuevo));

            Assert.AreEqual(1, result.Painted);
            Assert.AreEqual(CoverType.Forest, tiles[Index(4, 1)].Cover);
            Assert.AreEqual(nuevo, tiles[Index(4, 1)].WoodStockQuarters);
        }

        [Test]
        public void Apply_SinCobertura_PonElStockEnCero()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(4, 1)].Cover = CoverType.Forest;
            tiles[Index(4, 1)].WoodStockQuarters = 120;

            Paint(tiles, new[] { Index(4, 1) }, TileBrush.ForCover(CoverType.None, 120));

            Assert.AreEqual(0, tiles[Index(4, 1)].WoodStockQuarters);
        }

        [Test]
        public void Apply_RecursoVacio_BorraElRecurso()
        {
            TileSpec[] tiles = NewTiles();
            Paint(tiles, new[] { Index(0, 0) }, TileBrush.ForResource("maiz"));
            Assert.AreEqual("maiz", tiles[Index(0, 0)].ResourceId);

            Paint(tiles, new[] { Index(0, 0) }, TileBrush.ForResource(null));
            Assert.IsEmpty(tiles[Index(0, 0)].ResourceId);
        }

        [Test]
        public void Apply_Camino_PintaYBorra()
        {
            TileSpec[] tiles = NewTiles();
            Paint(tiles, new[] { Index(5, 5) }, TileBrush.ForRoad(RoadLevel.RoyalRoad));
            Assert.AreEqual(RoadLevel.RoyalRoad, tiles[Index(5, 5)].Road);

            Paint(tiles, new[] { Index(5, 5) }, TileBrush.ForRoad(RoadLevel.None));
            Assert.AreEqual(RoadLevel.None, tiles[Index(5, 5)].Road);
        }

        [Test]
        public void Apply_ConRadio_PintaTodasLasCasillasDelPincel()
        {
            TileSpec[] tiles = NewTiles();
            List<int> indices = Brush(3, 3, 1);

            Paint(tiles, indices, TileBrush.ForTerrain(TerrainIds.Puna));

            Assert.AreEqual(7, tiles.Count(tile => tile.Terrain == TerrainIds.Puna));
        }

        [Test]
        public void TileBrush_TerrenoSinId_LanzaExcepcion()
        {
            Assert.Throws<System.ArgumentException>(() => TileBrush.ForTerrain(""));
        }

        // ---------- ríos simétricos con su regla (TC-MAP-15, TC-MAP-16, TC-MAP-17) ----------

        [Test]
        public void TrySetRiver_Pintar_EnciendeElBitEnAmbasCasillas() // TC-MAP-15
        {
            TileSpec[] tiles = NewTiles();
            var a = new OffsetCoord(3, 3);
            OffsetCoord b = OffsetCoord.FromHex(a.ToHex().Neighbor(0));

            ValidationResult result = MapSpecEditing.TrySetRiver(tiles, Width, Height, a, 0, true, TestConfigBuilder.NewRiverRules());

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(1 << 0, tiles[Index(a.Col, a.Row)].RiverBits);
            Assert.AreEqual(1 << 3, tiles[Index(b.Col, b.Row)].RiverBits);
            Assert.AreEqual(TerrainIds.Valle, tiles[Index(a.Col, a.Row)].Terrain); // conserva el terreno
        }

        [Test]
        public void TrySetRiver_Borrar_ApagaAmbosBits() // TC-MAP-15, TC-MAP-16
        {
            TileSpec[] tiles = NewTiles();
            var a = new OffsetCoord(3, 3);
            OffsetCoord b = OffsetCoord.FromHex(a.ToHex().Neighbor(0));
            RiverRules rules = TestConfigBuilder.NewRiverRules();
            MapSpecEditing.TrySetRiver(tiles, Width, Height, a, 0, true, rules);

            MapSpecEditing.TrySetRiver(tiles, Width, Height, b, 3, false, rules); // se borra desde la otra casilla

            Assert.AreEqual(0, tiles[Index(a.Col, a.Row)].RiverBits);
            Assert.AreEqual(0, tiles[Index(b.Col, b.Row)].RiverBits);
        }

        [Test]
        public void TrySetRiver_BorrarUnaMascaraAsimetrica_LaLimpia()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(3, 3)].RiverBits = 1; // bit 0 sin su par

            ValidationResult result = MapSpecEditing.TrySetRiver(
                tiles, Width, Height, new OffsetCoord(3, 3), 0, false, TestConfigBuilder.NewRiverRules());

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(0, tiles[Index(3, 3)].RiverBits);
        }

        [Test]
        public void TrySetRiver_PintarJuntoAColina_EsRechazadoYNoCambiaNada() // TC-MAP-17
        {
            TileSpec[] tiles = NewTiles();
            var a = new OffsetCoord(3, 3);
            OffsetCoord b = OffsetCoord.FromHex(a.ToHex().Neighbor(0));
            tiles[Index(b.Col, b.Row)].Relief = Relief.Hill;

            ValidationResult result = MapSpecEditing.TrySetRiver(tiles, Width, Height, a, 0, true, TestConfigBuilder.NewRiverRules());

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(RiverRules.ReliefNotAllowed, result.ReasonKey);
            Assert.AreEqual(0, tiles[Index(a.Col, a.Row)].RiverBits);
            Assert.AreEqual(0, tiles[Index(b.Col, b.Row)].RiverBits);
        }

        [Test]
        public void TrySetRiver_PintarJuntoALaguna_EsRechazado() // TC-MAP-17
        {
            TileSpec[] tiles = NewTiles();
            var a = new OffsetCoord(3, 3);
            OffsetCoord b = OffsetCoord.FromHex(a.ToHex().Neighbor(0));
            tiles[Index(b.Col, b.Row)].Terrain = TerrainIds.Laguna;

            ValidationResult result = MapSpecEditing.TrySetRiver(tiles, Width, Height, a, 0, true, TestConfigBuilder.NewRiverRules());

            Assert.AreEqual(RiverRules.Water, result.ReasonKey);
        }

        [Test]
        public void TrySetRiver_PintarHaciaFueraDelMapa_EsRechazado()
        {
            TileSpec[] tiles = NewTiles();
            ValidationResult result = MapSpecEditing.TrySetRiver(
                tiles, Width, Height, new OffsetCoord(0, 0), 3, true, TestConfigBuilder.NewRiverRules());

            Assert.AreEqual(RiverRules.OutsideMap, result.ReasonKey);
            Assert.AreEqual(0, tiles[0].RiverBits);
        }

        [Test]
        public void TrySetRiver_BorrarHaciaFueraDelMapa_ApagaElBitSinFallar()
        {
            TileSpec[] tiles = NewTiles();
            tiles[0].RiverBits = 1 << 3;

            ValidationResult result = MapSpecEditing.TrySetRiver(
                tiles, Width, Height, new OffsetCoord(0, 0), 3, false, TestConfigBuilder.NewRiverRules());

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(0, tiles[0].RiverBits);
        }

        [Test]
        public void TrySetRiver_LoQuePintaElPincel_PasaElValidador() // el pincel no permite lo que el validador rechazaría
        {
            TileSpec[] tiles = NewTiles();
            RiverRules rules = TestConfigBuilder.NewRiverRules();
            MapSpecEditing.TrySetRiver(tiles, Width, Height, new OffsetCoord(2, 2), 0, true, rules);
            MapSpecEditing.TrySetRiver(tiles, Width, Height, new OffsetCoord(3, 3), 1, true, rules);

            var spec = new MapSpec(Width, Height, tiles, null, new SettlementSpec[0]);
            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());
            var validator = new MapValidator(
                new TupacAmaru.Domain.Buildings.PlacementValidator(TestConfigBuilder.Terrains(), TestConfigBuilder.Reliefs()),
                TestConfigBuilder.Buildings(), TestConfigBuilder.Terrains(), rules);

            IReadOnlyList<MapIssue> issues = validator.Validate(map, new SettlementId("a"), new SettlementId("b"), new SettlementId("b"));

            Assert.AreEqual(0, issues.Count(issue =>
                issue.Kind == MapIssueKind.RiverAsymmetric || issue.Kind == MapIssueKind.RiverNotAllowed ||
                issue.Kind == MapIssueKind.RiverOutsideMap));
        }

        // ---------- Plaza de Armas ----------

        [Test]
        public void TryPlacePlaza_DentroDelMapa_EsValido()
        {
            Assert.IsTrue(MapSpecEditing.TryPlacePlaza(NewTiles(), Width, Height, new OffsetCoord(7, 5), TestLayerRules.New()).IsValid);
        }

        [TestCase(-1, 0)]
        [TestCase(8, 0)]
        [TestCase(0, 6)]
        public void TryPlacePlaza_FueraDelMapa_EsRechazado(int col, int row)
        {
            ValidationResult result = MapSpecEditing.TryPlacePlaza(NewTiles(), Width, Height, new OffsetCoord(col, row), TestLayerRules.New());
            Assert.AreEqual(MapSpecEditing.PlazaOutsideMap, result.ReasonKey);
        }

        // ---------- redimensionar ----------

        [Test]
        public void Resize_Agrandar_ConservaLoPintadoPorColumnaYFila() // decisión 22-10
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(2, 3)].Terrain = TerrainIds.Puna;
            tiles[Index(2, 3)].Relief = Relief.Mountain;
            var spec = new MapSpec(Width, Height, tiles, new OffsetCoord(2, 3), new SettlementSpec[0]);

            MapSpec bigger = MapSpecEditing.Resize(spec, 10, 8, TerrainIds.Pradera);

            Assert.AreEqual(80, bigger.Tiles.Length);
            Assert.AreEqual(TerrainIds.Puna, bigger.Tiles[3 * 10 + 2].Terrain);
            Assert.AreEqual(Relief.Mountain, bigger.Tiles[3 * 10 + 2].Relief);
            Assert.AreEqual(TerrainIds.Pradera, bigger.Tiles[7 * 10 + 9].Terrain); // casilla nueva, con el relleno
            Assert.AreEqual(new OffsetCoord(2, 3), bigger.PlazaDeArmas);
        }

        [Test]
        public void Resize_Achicar_QuitaLaPlazaSiQuedaFuera()
        {
            var spec = new MapSpec(Width, Height, NewTiles(), new OffsetCoord(7, 5), new SettlementSpec[0]);

            MapSpec smaller = MapSpecEditing.Resize(spec, 4, 4, TerrainIds.Valle);

            Assert.AreEqual(16, smaller.Tiles.Length);
            Assert.IsNull(smaller.PlazaDeArmas);
        }

        [Test]
        public void Resize_DesdeCeroPorCero_CreaElMapaConElRelleno() // MapDefinition nace en 0 × 0
        {
            var empty = new MapSpec(0, 0, new TileSpec[0], null, new SettlementSpec[0]);

            MapSpec created = MapSpecEditing.Resize(empty, 3, 2, TerrainIds.Valle);

            Assert.AreEqual(6, created.Tiles.Length);
            Assert.IsTrue(created.Tiles.All(tile => tile.Terrain == TerrainIds.Valle));
        }

        [Test]
        public void Resize_ConservaLosPueblos()
        {
            var settlements = new[] { new SettlementSpec { Id = "cusco", NameKey = "settlement.cusco", IsIndestructible = true } };
            var spec = new MapSpec(Width, Height, NewTiles(), null, settlements);

            MapSpec resized = MapSpecEditing.Resize(spec, 9, 9, TerrainIds.Valle);

            Assert.AreEqual("cusco", resized.Settlements[0].Id);
        }

        [Test]
        public void Resize_MapaConTamanoQueNoCoincideConSusCasillas_LanzaExcepcion() // tamaño editado a mano en el asset
        {
            var inconsistent = new MapSpec(5, 5, new TileSpec[0], null, new SettlementSpec[0]);
            Assert.Throws<System.ArgumentException>(() => MapSpecEditing.Resize(inconsistent, 5, 5, TerrainIds.Valle));
        }

        [Test]
        public void Resize_TamanoInvalidoOSinRelleno_LanzaExcepcion()
        {
            var spec = new MapSpec(Width, Height, NewTiles(), null, new SettlementSpec[0]);
            Assert.Throws<System.ArgumentOutOfRangeException>(() => MapSpecEditing.Resize(spec, 0, 3, TerrainIds.Valle));
            Assert.Throws<System.ArgumentException>(() => MapSpecEditing.Resize(spec, 3, 3, ""));
        }
    }
}
