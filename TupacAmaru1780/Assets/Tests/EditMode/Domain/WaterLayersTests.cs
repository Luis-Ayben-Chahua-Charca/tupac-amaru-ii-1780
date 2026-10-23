using System;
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
    /// <summary>Casillas de agua (decisión 22-10): solo admiten terreno. TC-MAP-18 y TC-MAP-19.</summary>
    public class WaterLayersTests
    {
        private const int Width = 8;
        private const int Height = 6;

        private static readonly TerrainLayerRules Rules = TestLayerRules.New();

        private static TileSpec[] NewTiles()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            return tiles;
        }

        private static int Index(int col, int row) => row * Width + col;

        private static BrushResult Paint(TileSpec[] tiles, int[] indices, TileBrush brush, ref OffsetCoord? plaza) =>
            MapSpecEditing.Apply(tiles, Width, Height, indices, brush, Rules, ref plaza);

        private static BrushResult Paint(TileSpec[] tiles, int[] indices, TileBrush brush)
        {
            OffsetCoord? plaza = null;
            return Paint(tiles, indices, brush, ref plaza);
        }

        private static TileSpec[] TilesWithLagoon(int col, int row)
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(col, row)].Terrain = TerrainIds.Laguna;
            return tiles;
        }

        // ---------- reglas por terreno ----------

        [Test]
        public void IsWater_Laguna_EsAguaYElValleNo()
        {
            Assert.IsTrue(Rules.IsWater(TerrainIds.Laguna));
            Assert.IsFalse(Rules.IsWater(TerrainIds.Valle));
        }

        [Test]
        public void CanHold_CualquierCapaEnLaguna_EsRechazadaPorAgua()
        {
            foreach (MapLayer layer in (MapLayer[])Enum.GetValues(typeof(MapLayer)))
            {
                ValidationResult result = Rules.CanHold(TerrainIds.Laguna, layer);
                Assert.AreEqual(TerrainLayerRules.Water, result.ReasonKey, layer.ToString());
                Assert.IsTrue(Rules.CanHold(TerrainIds.Valle, layer).IsValid, layer.ToString());
            }
        }

        [Test]
        public void IsWater_UsaElCampoAguaYNoLoIntransitable()
        {
            var terrains = new[]
            {
                new TerrainRules("valle", false, false, Fixed4.One),
                new TerrainRules("roca", true, false, Fixed4.Zero) // intransitable pero no es agua
            };
            Assert.IsFalse(new TerrainLayerRules(terrains).IsWater("roca"));
        }

        [Test]
        public void IsWater_TerrenoSinReglas_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => Rules.IsWater("desconocido"));
        }

        // ---------- TC-MAP-18: el pincel rechaza ----------

        [Test]
        public void Apply_CaminoEnLaguna_EsRechazadoYNoCambiaNada() // TC-MAP-18
        {
            TileSpec[] tiles = TilesWithLagoon(3, 3);

            BrushResult result = Paint(tiles, new[] { Index(3, 3) }, TileBrush.ForRoad(RoadLevel.RoyalRoad));

            Assert.AreEqual(1, result.Rejected);
            Assert.AreEqual(0, result.Painted);
            Assert.AreEqual(TerrainLayerRules.Water, result.RejectedReason);
            Assert.AreEqual(RoadLevel.None, tiles[Index(3, 3)].Road);
        }

        [Test]
        public void Apply_RecursoBosqueYColinaEnLaguna_SonRechazados() // TC-MAP-18
        {
            TileSpec[] tiles = TilesWithLagoon(3, 3);
            int[] lagoon = { Index(3, 3) };

            Assert.AreEqual(1, Paint(tiles, lagoon, TileBrush.ForResource("maiz")).Rejected);
            Assert.AreEqual(1, Paint(tiles, lagoon, TileBrush.ForCover(CoverType.Forest, 120)).Rejected);
            Assert.AreEqual(1, Paint(tiles, lagoon, TileBrush.ForRelief(Relief.Hill)).Rejected);
            Assert.AreEqual(1, Paint(tiles, lagoon, TileBrush.ForRelief(Relief.Mountain)).Rejected);

            TileSpec after = tiles[Index(3, 3)];
            Assert.IsEmpty(after.ResourceId ?? string.Empty);
            Assert.AreEqual(CoverType.None, after.Cover);
            Assert.AreEqual(Relief.Flat, after.Relief);
        }

        [Test]
        public void Apply_BorrarEnLaguna_SiempreSePuede() // borrar una capa no se rechaza
        {
            TileSpec[] tiles = TilesWithLagoon(3, 3);
            int[] lagoon = { Index(3, 3) };

            Assert.AreEqual(0, Paint(tiles, lagoon, TileBrush.ForRoad(RoadLevel.None)).Rejected);
            Assert.AreEqual(0, Paint(tiles, lagoon, TileBrush.ForResource(null)).Rejected);
            Assert.AreEqual(0, Paint(tiles, lagoon, TileBrush.ForCover(CoverType.None, 0)).Rejected);
            Assert.AreEqual(0, Paint(tiles, lagoon, TileBrush.ForRelief(Relief.Flat)).Rejected);
        }

        [Test]
        public void Apply_PincelConRadioSobreLaguna_PintaLasDemasCasillasYRechazaLaDeAgua() // TC-MAP-18
        {
            TileSpec[] tiles = TilesWithLagoon(3, 3);
            var indices = new List<int>();
            MapSpecEditing.BrushIndices(Width, Height, new OffsetCoord(3, 3), 1, indices);

            BrushResult result = Paint(tiles, indices.ToArray(), TileBrush.ForRoad(RoadLevel.Trail));

            Assert.AreEqual(6, result.Painted);
            Assert.AreEqual(1, result.Rejected);
            Assert.AreEqual(RoadLevel.None, tiles[Index(3, 3)].Road);
            Assert.AreEqual(6, tiles.Count(tile => tile.Road == RoadLevel.Trail));
        }

        [Test]
        public void TryPlacePlaza_EnLaguna_EsRechazada() // TC-MAP-18
        {
            TileSpec[] tiles = TilesWithLagoon(3, 3);

            ValidationResult onWater = MapSpecEditing.TryPlacePlaza(tiles, Width, Height, new OffsetCoord(3, 3), Rules);
            ValidationResult onLand = MapSpecEditing.TryPlacePlaza(tiles, Width, Height, new OffsetCoord(4, 3), Rules);

            Assert.AreEqual(TerrainLayerRules.Water, onWater.ReasonKey);
            Assert.IsTrue(onLand.IsValid);
        }

        // ---------- TC-MAP-19: pintar agua limpia ----------

        private static TileSpec[] BusyTileWithNeighbors(out OffsetCoord center)
        {
            center = new OffsetCoord(3, 3);
            TileSpec[] tiles = NewTiles();
            int index = Index(3, 3);
            tiles[index].Road = RoadLevel.RoyalRoad;
            tiles[index].Cover = CoverType.Forest;
            tiles[index].WoodStockQuarters = 120;
            tiles[index].ResourceId = "maiz";
            tiles[index].Relief = Relief.Hill;
            tiles[index].BuildingId = "tambo";

            OffsetCoord east = OffsetCoord.FromHex(center.ToHex().Neighbor(0));
            tiles[Index(east.Col, east.Row)].Road = RoadLevel.RoyalRoad; // vecina con camino unido a la del centro
            return tiles;
        }

        [Test]
        public void Apply_LagunaSobreCasillaConCapas_DejaSoloTerrenoYRelievePlano() // TC-MAP-19
        {
            TileSpec[] tiles = BusyTileWithNeighbors(out OffsetCoord center);
            RiverRules rivers = TestConfigBuilder.NewRiverRules();

            // Los ríos solo se pintan entre casillas llanas: se pintan con el relieve plano y luego se pone la colina.
            tiles[Index(3, 3)].Relief = Relief.Flat;
            MapSpecEditing.TrySetRiver(tiles, Width, Height, center, 1, true, rivers); // río en dos aristas
            MapSpecEditing.TrySetRiver(tiles, Width, Height, center, 4, true, rivers);
            tiles[Index(3, 3)].Relief = Relief.Hill;
            Assert.AreNotEqual(0, tiles[Index(3, 3)].RiverBits);

            BrushResult result = Paint(tiles, new[] { Index(3, 3) }, TileBrush.ForTerrain(TerrainIds.Laguna));

            TileSpec after = tiles[Index(3, 3)];
            Assert.AreEqual(TerrainIds.Laguna, after.Terrain);
            Assert.AreEqual(Relief.Flat, after.Relief);
            Assert.AreEqual(RoadLevel.None, after.Road);
            Assert.AreEqual(CoverType.None, after.Cover);
            Assert.AreEqual(0, after.WoodStockQuarters);
            Assert.IsEmpty(after.ResourceId);
            Assert.IsEmpty(after.BuildingId);
            Assert.AreEqual(0, after.RiverBits);
            Assert.AreEqual(1, result.RemovedRoads);
            Assert.AreEqual(2, result.RemovedRivers);
            Assert.IsTrue(result.HasCleanup);
        }

        [Test]
        public void Apply_LagunaSobreCasillaConRios_ApagaElBitEnLasDosCasillasDeCadaArista() // TC-MAP-19
        {
            TileSpec[] tiles = NewTiles();
            var center = new OffsetCoord(3, 3);
            RiverRules rivers = TestConfigBuilder.NewRiverRules();
            MapSpecEditing.TrySetRiver(tiles, Width, Height, center, 0, true, rivers);
            MapSpecEditing.TrySetRiver(tiles, Width, Height, center, 2, true, rivers);

            Paint(tiles, new[] { Index(3, 3) }, TileBrush.ForTerrain(TerrainIds.Laguna));

            foreach (int direction in new[] { 0, 2 })
            {
                OffsetCoord neighbor = OffsetCoord.FromHex(center.ToHex().Neighbor(direction));
                Assert.AreEqual(0, tiles[Index(neighbor.Col, neighbor.Row)].RiverBits, "dirección " + direction);
            }
            Assert.AreEqual(0, tiles[Index(3, 3)].RiverBits);
        }

        [Test]
        public void Apply_LagunaSobreCasillaConCamino_RecalculaLaMascaraDeLaVecina() // TC-MAP-19: la RoadMask de las vecinas
        {
            TileSpec[] tiles = BusyTileWithNeighbors(out OffsetCoord center);
            OffsetCoord east = OffsetCoord.FromHex(center.ToHex().Neighbor(0));

            MapData before = MapLoader.Load(
                new MapSpec(Width, Height, (TileSpec[])tiles.Clone(), null, new SettlementSpec[0]), TestConfigBuilder.Resources());
            Assert.IsTrue(before.Grid.Get(east.ToHex()).RoadMask.Has(3), "antes: la vecina está unida por camino");

            Paint(tiles, new[] { Index(3, 3) }, TileBrush.ForTerrain(TerrainIds.Laguna));

            MapData after = MapLoader.Load(new MapSpec(Width, Height, tiles, null, new SettlementSpec[0]), TestConfigBuilder.Resources());
            Assert.AreEqual(0, after.Grid.Get(east.ToHex()).RoadMask.Bits, "después: la máscara de la vecina se recalcula");
        }

        [Test]
        public void Apply_LagunaSobreLaPlaza_LaQuita() // TC-MAP-19
        {
            TileSpec[] tiles = NewTiles();
            OffsetCoord? plaza = new OffsetCoord(3, 3);

            BrushResult result = Paint(tiles, new[] { Index(3, 3) }, TileBrush.ForTerrain(TerrainIds.Laguna), ref plaza);

            Assert.IsNull(plaza);
            Assert.IsTrue(result.RemovedPlaza);
        }

        [Test]
        public void Apply_LagunaEnOtraCasilla_NoTocaLaPlaza()
        {
            TileSpec[] tiles = NewTiles();
            OffsetCoord? plaza = new OffsetCoord(1, 1);

            Paint(tiles, new[] { Index(3, 3) }, TileBrush.ForTerrain(TerrainIds.Laguna), ref plaza);

            Assert.AreEqual(new OffsetCoord(1, 1), plaza);
        }

        [Test]
        public void Apply_LagunaSobreCasillaVacia_NoLimpiaNada()
        {
            TileSpec[] tiles = NewTiles();
            BrushResult result = Paint(tiles, new[] { Index(3, 3) }, TileBrush.ForTerrain(TerrainIds.Laguna));

            Assert.IsFalse(result.HasCleanup);
            Assert.IsEmpty(result.DescribeCleanup());
            Assert.AreEqual(1, result.Painted);
        }

        [Test]
        public void Apply_TerrenoQueNoEsAgua_ConservaLasCapas()
        {
            TileSpec[] tiles = BusyTileWithNeighbors(out _);

            BrushResult result = Paint(tiles, new[] { Index(3, 3) }, TileBrush.ForTerrain(TerrainIds.Puna));

            Assert.IsFalse(result.HasCleanup);
            Assert.AreEqual(RoadLevel.RoyalRoad, tiles[Index(3, 3)].Road);
            Assert.AreEqual(Relief.Hill, tiles[Index(3, 3)].Relief);
        }

        [Test]
        public void DescribeCleanup_CaminoBosqueYDosRios_ListaLoQueSeQuito() // la ventana lo muestra al usuario
        {
            TileSpec[] tiles = NewTiles();
            var center = new OffsetCoord(3, 3);
            RiverRules rivers = TestConfigBuilder.NewRiverRules();
            tiles[Index(3, 3)].Road = RoadLevel.Trail;
            tiles[Index(3, 3)].Cover = CoverType.Forest;
            MapSpecEditing.TrySetRiver(tiles, Width, Height, center, 0, true, rivers);
            MapSpecEditing.TrySetRiver(tiles, Width, Height, center, 2, true, rivers);

            BrushResult result = Paint(tiles, new[] { Index(3, 3) }, TileBrush.ForTerrain(TerrainIds.Laguna));

            Assert.AreEqual("camino, bosque y 2 ríos", result.DescribeCleanup());
        }

        // ---------- TC-MAP-18: el validador informa cada casilla y capa ----------

        private static MapValidator NewValidator() => new MapValidator(
            new TupacAmaru.Domain.Buildings.PlacementValidator(TestConfigBuilder.Terrains(), TestConfigBuilder.Reliefs()),
            TestConfigBuilder.Buildings(),
            TestConfigBuilder.Terrains(),
            TestConfigBuilder.NewRiverRules());

        private static IReadOnlyList<MapIssue> Validate(TileSpec[] tiles, OffsetCoord? plaza = null)
        {
            var settlements = new[] { new SettlementSpec { Id = "cusco", NameKey = "settlement.cusco" } };
            var spec = new MapSpec(Width, Height, tiles, plaza, settlements);
            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());
            return NewValidator().Validate(map, new SettlementId("a"), new SettlementId("b"), new SettlementId("b"))
                .Where(issue => issue.Kind == MapIssueKind.LayerNotAllowedOnWater).ToList();
        }

        [Test]
        public void Validate_LagunaSinCapas_NoInforma()
        {
            Assert.AreEqual(0, Validate(TilesWithLagoon(3, 3)).Count);
        }

        [Test]
        public void Validate_LagunaEditadaAManoConCapas_InformaCadaCasillaYCapa() // TC-MAP-18
        {
            TileSpec[] tiles = TilesWithLagoon(3, 3);
            int index = Index(3, 3);
            tiles[index].Road = RoadLevel.Trail;
            tiles[index].ResourceId = "maiz";
            tiles[index].Cover = CoverType.Forest;
            tiles[index].Relief = Relief.Hill;
            tiles[index].BuildingId = "tambo";
            tiles[index].SettlementId = "cusco";
            tiles[index].Zone = ZoneKind.Town;

            IReadOnlyList<MapIssue> issues = Validate(tiles, new OffsetCoord(3, 3));

            MapLayer[] expected =
            {
                MapLayer.Relief, MapLayer.Road, MapLayer.Resource, MapLayer.Cover,
                MapLayer.Building, MapLayer.Settlement, MapLayer.Plaza
            };
            CollectionAssert.AreEquivalent(expected, issues.Select(issue => issue.Layer.Value).ToArray());
            Assert.IsTrue(issues.All(issue => issue.Coord == new OffsetCoord(3, 3).ToHex()));
        }

        [Test]
        public void Validate_CapaEnAgua_ElMensajeNombraLaCapaYLaCasilla()
        {
            TileSpec[] tiles = TilesWithLagoon(3, 3);
            tiles[Index(3, 3)].Road = RoadLevel.Trail;

            MapIssue issue = Validate(tiles).Single();

            StringAssert.Contains("(3, 3)", issue.Message);
            StringAssert.Contains("camino", issue.Message);
        }

        [Test]
        public void Validate_EdificioEnLaguna_SeInformaUnaSolaVez() // sin duplicar con la colocación
        {
            TileSpec[] tiles = TilesWithLagoon(3, 3);
            tiles[Index(3, 3)].BuildingId = "tambo";

            var spec = new MapSpec(Width, Height, tiles, null, new SettlementSpec[0]);
            IReadOnlyList<MapIssue> all = NewValidator().Validate(
                MapLoader.Load(spec, TestConfigBuilder.Resources()), new SettlementId("a"), new SettlementId("b"), new SettlementId("b"));

            Assert.AreEqual(1, all.Count(issue => issue.Coord == new OffsetCoord(3, 3).ToHex()));
        }

        [Test]
        public void Validate_TierraConCapas_NoInformaAgua()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(3, 3)].Road = RoadLevel.Trail;
            tiles[Index(3, 3)].Relief = Relief.Hill;

            Assert.AreEqual(0, Validate(tiles).Count);
        }
    }
}
