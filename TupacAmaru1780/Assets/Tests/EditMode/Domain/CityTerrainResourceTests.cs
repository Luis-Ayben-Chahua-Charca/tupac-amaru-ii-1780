using NUnit.Framework;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Map.Authoring;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Terreno Ciudad/pueblo sin recursos ni edificios de producción (decisión 26-11, #154): el dato <c>rejectsResource</c>
    /// del terreno hace que el pincel de recurso lo rechace con <c>layer.noResource</c>; pintar el terreno sobre un recurso
    /// sí se puede (lo informa MapValidator). TC-MAP-24 y TC-MAP-08.
    /// </summary>
    public class CityTerrainResourceTests
    {
        private const int Width = 6;
        private const int Height = 4;
        private const int Target = 1 * Width + 2;

        private static readonly TerrainLayerRules Layers = TestLayerRules.New();

        private static TileSpec[] NewTiles(string terrain = TerrainIds.Valle, string resource = null)
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            tiles[Target] = new TileSpec { Terrain = terrain, ResourceId = resource };
            return tiles;
        }

        private static BrushResult Paint(TileSpec[] tiles, TileBrush brush)
        {
            OffsetCoord? plaza = null;
            return MapSpecEditing.Apply(tiles, Width, Height, new[] { Target }, brush, Layers, ref plaza);
        }

        // ---------- la regla de capas ----------

        [Test]
        public void CanHold_RecursoEnCiudad_SeRechazaConNoResource() // TC-MAP-24 (a)
        {
            ValidationResult result = Layers.CanHold(TerrainIds.Ciudad, MapLayer.Resource);

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(TerrainLayerRules.NoResource, result.ReasonKey);
        }

        [Test]
        public void CanHold_OtrasCapasEnCiudad_SiguenPermitidas()
        {
            // Solo el recurso: camino, edificio, pueblo o Plaza de Armas siguen valiendo en la ciudad.
            foreach (MapLayer layer in new[] { MapLayer.Road, MapLayer.Building, MapLayer.Settlement, MapLayer.Plaza, MapLayer.Cover })
                Assert.IsTrue(Layers.CanHold(TerrainIds.Ciudad, layer).IsValid, layer.ToString());
        }

        [Test]
        public void CanHold_RecursoEnTerrenosDeCampo_EsPermitido()
        {
            foreach (string terrain in new[] { TerrainIds.Valle, TerrainIds.Pradera, TerrainIds.Puna })
                Assert.IsTrue(Layers.CanHold(terrain, MapLayer.Resource).IsValid, terrain);
        }

        [Test]
        public void CanHold_RecursoEnLaguna_SigueSiendoLaRazonDelAgua()
        {
            Assert.AreEqual(TerrainLayerRules.Water, Layers.CanHold(TerrainIds.Laguna, MapLayer.Resource).ReasonKey);
        }

        // ---------- el pincel de recurso ----------

        [Test]
        public void Apply_PincelDeRecursoSobreCiudad_SeRechazaYNoCambia() // TC-MAP-24 (a)
        {
            TileSpec[] tiles = NewTiles(TerrainIds.Ciudad);

            BrushResult result = Paint(tiles, TileBrush.ForResource("ovejas"));

            Assert.AreEqual(1, result.Rejected);
            Assert.AreEqual(0, result.Painted);
            Assert.AreEqual(TerrainLayerRules.NoResource, result.RejectedReason);
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Target].ResourceId));
        }

        [Test]
        public void Apply_BorrarRecursoEnCiudad_SePuede()
        {
            // Borrar una capa siempre se puede: es como se corrige el error que informa MapValidator.
            TileSpec[] tiles = NewTiles(TerrainIds.Ciudad, "maiz");

            BrushResult result = Paint(tiles, TileBrush.ForResource(null));

            Assert.AreEqual(0, result.Rejected);
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Target].ResourceId));
        }

        [Test]
        public void Apply_PintarCiudadSobreUnRecurso_PintaYConservaElRecurso() // TC-MAP-24 (b)
        {
            // Decisión 26-11 (P3 = B): el recurso no se pierde en silencio; MapValidator lo informa.
            TileSpec[] tiles = NewTiles(TerrainIds.Valle, "maiz");

            BrushResult result = Paint(tiles, TileBrush.ForTerrain(TerrainIds.Ciudad));

            Assert.AreEqual(1, result.Painted);
            Assert.AreEqual(0, result.RemovedResources);
            Assert.AreEqual(TerrainIds.Ciudad, tiles[Target].Terrain);
            Assert.AreEqual("maiz", tiles[Target].ResourceId);
        }

        // ---------- edificios de producción ----------

        [Test]
        public void TryPlace_CorralEnCiudad_SeRechazaPorTerreno() // TC-MAP-08 (decisión 26-11)
        {
            // Aunque la casilla tuviera rebaño, el Corral ya no admite Ciudad/pueblo (03_Balance §7.8).
            TileSpec[] tiles = NewTiles(TerrainIds.Ciudad, "ovejas");

            ValidationResult result = BuildingEditing.TryPlace(
                tiles, Target, "corral", TestConfigBuilder.Buildings(),
                new PlacementValidator(TestConfigBuilder.Terrains(), TestConfigBuilder.Reliefs()),
                TestConfigBuilder.Resources(), Layers);

            Assert.AreEqual(PlacementValidator.TerrainNotAllowed, result.ReasonKey);
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Target].BuildingId));
        }
    }
}
