using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Map.Authoring;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// El pincel de recursos no rompe edificios (#149; TC-MAP-23): un edificio que pide un recurso (<c>requiredWorkKind</c>, 03_Balance §7.8:
    /// Chacra = Cosecha, Corral = Rebaño) no se queda sin él; el pincel rechaza con <c>placement.missingResource</c> y la casilla no cambia.
    /// </summary>
    public class ResourceBrushRulesTests
    {
        private const int Width = 6;
        private const int Height = 4;

        private static TileSpec[] NewTiles()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            return tiles;
        }

        private static int Index(int col, int row) => row * Width + col;

        private static ResourceBrushRules NewRules() => new ResourceBrushRules(TestConfigBuilder.Buildings(), TestConfigBuilder.Resources());

        private static BrushResult Paint(TileSpec[] tiles, IReadOnlyList<int> indices, TileBrush brush, ResourceBrushRules rules)
        {
            OffsetCoord? plaza = null;
            return MapSpecEditing.Apply(tiles, Width, Height, indices, brush, TestLayerRules.New(), ref plaza, rules);
        }

        private static BrushResult Paint(TileSpec[] tiles, int index, TileBrush brush, ResourceBrushRules rules) =>
            Paint(tiles, new[] { index }, brush, rules);

        private static TileSpec[] WithBuilding(string buildingId, string resourceId)
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(2, 2)].BuildingId = buildingId;
            tiles[Index(2, 2)].ResourceId = resourceId;
            return tiles;
        }

        // ---------- (a) cambiar o borrar el recurso que el edificio pide ----------

        [Test]
        public void Apply_BorrarElRecursoDeUnaChacra_SeRechazaConMissingResourceYNoCambia()
        {
            // TC-MAP-23 (a): Chacra pide Cosecha (03_Balance §7.8).
            TileSpec[] tiles = WithBuilding("chacra", "maiz");

            BrushResult result = Paint(tiles, Index(2, 2), TileBrush.ForResource(null), NewRules());

            Assert.AreEqual(1, result.Rejected);
            Assert.AreEqual(0, result.Painted);
            Assert.AreEqual(PlacementValidator.MissingResource, result.RejectedReason);
            Assert.AreEqual("maiz", tiles[Index(2, 2)].ResourceId);
        }

        [Test]
        public void Apply_CambiarElMaizDeUnaChacraPorOvejas_SeRechazaYNoCambia()
        {
            // TC-MAP-23 (a): ovejas es Rebaño, no Cosecha.
            TileSpec[] tiles = WithBuilding("chacra", "maiz");

            BrushResult result = Paint(tiles, Index(2, 2), TileBrush.ForResource("ovejas"), NewRules());

            Assert.AreEqual(PlacementValidator.MissingResource, result.RejectedReason);
            Assert.AreEqual("maiz", tiles[Index(2, 2)].ResourceId);
        }

        [Test]
        public void Apply_CambiarOvejasDeUnCorralPorMaiz_SeRechazaYNoCambia()
        {
            // TC-MAP-23 (a): el Corral pide Rebaño (03_Balance §7.8).
            TileSpec[] tiles = WithBuilding("corral", "ovejas");

            BrushResult result = Paint(tiles, Index(2, 2), TileBrush.ForResource("maiz"), NewRules());

            Assert.AreEqual(PlacementValidator.MissingResource, result.RejectedReason);
            Assert.AreEqual("ovejas", tiles[Index(2, 2)].ResourceId);
        }

        [Test]
        public void Apply_ChacraSinRecursoYPintarUnoQueNoEsDeCosecha_SeRechaza()
        {
            // Un mapa ya roto no se empeora: el recurso que se pinta debe ser el que el edificio pide.
            TileSpec[] tiles = WithBuilding("chacra", string.Empty);

            BrushResult result = Paint(tiles, Index(2, 2), TileBrush.ForResource("vizcachas"), NewRules());

            Assert.AreEqual(1, result.Rejected);
            Assert.IsEmpty(tiles[Index(2, 2)].ResourceId);
        }

        [Test]
        public void Apply_RecursoDesconocidoBajoUnaChacra_SeRechaza()
        {
            TileSpec[] tiles = WithBuilding("chacra", "maiz");

            BrushResult result = Paint(tiles, Index(2, 2), TileBrush.ForResource("no_existe"), NewRules());

            Assert.AreEqual(PlacementValidator.MissingResource, result.RejectedReason);
            Assert.AreEqual("maiz", tiles[Index(2, 2)].ResourceId);
        }

        // ---------- (b) pintar un recurso compatible ----------

        [Test]
        public void Apply_CambiarElMaizDeUnaChacraPorPapa_SeAplica()
        {
            // TC-MAP-23 (b): maíz y papa son Cosecha (11_TDD §4.1).
            TileSpec[] tiles = WithBuilding("chacra", "maiz");

            BrushResult result = Paint(tiles, Index(2, 2), TileBrush.ForResource("papa"), NewRules());

            Assert.AreEqual(1, result.Painted);
            Assert.AreEqual(0, result.Rejected);
            Assert.AreEqual("papa", tiles[Index(2, 2)].ResourceId);
        }

        [Test]
        public void Apply_CambiarOvejasDeUnCorralPorLlamas_SeAplica()
        {
            // TC-MAP-23 (b): ovejas y llamas_alpacas son Rebaño (11_TDD §4.1).
            TileSpec[] tiles = WithBuilding("corral", "ovejas");

            BrushResult result = Paint(tiles, Index(2, 2), TileBrush.ForResource("llamas_alpacas"), NewRules());

            Assert.AreEqual(1, result.Painted);
            Assert.AreEqual("llamas_alpacas", tiles[Index(2, 2)].ResourceId);
        }

        [Test]
        public void Apply_PintarElMismoRecursoDeLaChacra_SeAplica()
        {
            TileSpec[] tiles = WithBuilding("chacra", "maiz");

            BrushResult result = Paint(tiles, Index(2, 2), TileBrush.ForResource("maiz"), NewRules());

            Assert.AreEqual(1, result.Painted);
            Assert.AreEqual("maiz", tiles[Index(2, 2)].ResourceId);
        }

        // ---------- (c) casilla sin edificio, o con uno que no pide recurso ----------

        [Test]
        public void Apply_CasillaSinEdificio_PintaYBorraComoAntes()
        {
            // TC-MAP-23 (c).
            TileSpec[] tiles = NewTiles();

            BrushResult painted = Paint(tiles, Index(1, 1), TileBrush.ForResource("vizcachas"), NewRules());
            Assert.AreEqual(1, painted.Painted);
            Assert.AreEqual("vizcachas", tiles[Index(1, 1)].ResourceId);

            BrushResult erased = Paint(tiles, Index(1, 1), TileBrush.ForResource(null), NewRules());
            Assert.AreEqual(0, erased.Rejected);
            Assert.IsEmpty(tiles[Index(1, 1)].ResourceId);
        }

        [Test]
        public void Apply_EdificioQueNoPideRecurso_PintaYBorraLibremente()
        {
            // TC-MAP-23 (c): el Tambo no tiene requiredWorkKind (03_Balance §7.8).
            TileSpec[] tiles = WithBuilding("tambo", "maiz");

            BrushResult erased = Paint(tiles, Index(2, 2), TileBrush.ForResource(null), NewRules());
            Assert.AreEqual(0, erased.Rejected);
            Assert.IsEmpty(tiles[Index(2, 2)].ResourceId);

            BrushResult painted = Paint(tiles, Index(2, 2), TileBrush.ForResource("ovejas"), NewRules());
            Assert.AreEqual(1, painted.Painted);
            Assert.AreEqual("ovejas", tiles[Index(2, 2)].ResourceId);
        }

        [Test]
        public void Apply_EdificioSinDefinicion_NoDecideNada()
        {
            // Lo informa MapValidator (BuildingWithoutDefinition): el pincel no lo bloquea.
            TileSpec[] tiles = WithBuilding("edificio_que_no_existe", "maiz");

            BrushResult result = Paint(tiles, Index(2, 2), TileBrush.ForResource(null), NewRules());

            Assert.AreEqual(0, result.Rejected);
            Assert.IsEmpty(tiles[Index(2, 2)].ResourceId);
        }

        // ---------- varias casillas, y la llamada sin reglas ----------

        [Test]
        public void Apply_VariasCasillas_SoloSeRechazanLasQueTienenEdificioIncompatible()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)].BuildingId = "chacra";
            tiles[Index(1, 1)].ResourceId = "maiz";
            tiles[Index(2, 1)].ResourceId = "papa"; // sin edificio

            BrushResult result = Paint(tiles, new[] { Index(1, 1), Index(2, 1), Index(3, 1) }, TileBrush.ForResource(null), NewRules());

            Assert.AreEqual(1, result.Rejected);
            Assert.AreEqual(2, result.Painted); // el borrado de la sin edificio y de la que ya estaba vacía
            Assert.AreEqual("maiz", tiles[Index(1, 1)].ResourceId);
            Assert.IsEmpty(tiles[Index(2, 1)].ResourceId);
        }

        [Test]
        public void Apply_SinReglas_ConservaElComportamientoDeAntes()
        {
            // La llamada anterior a #149 (sin ResourceBrushRules) sigue pintando y borrando sin comprobar edificios.
            TileSpec[] tiles = WithBuilding("chacra", "maiz");

            BrushResult result = Paint(tiles, Index(2, 2), TileBrush.ForResource(null), null);

            Assert.AreEqual(0, result.Rejected);
            Assert.IsEmpty(tiles[Index(2, 2)].ResourceId);
        }

        [Test]
        public void Apply_OtrasCapasBajoUnaChacra_NoSeVenAfectadas()
        {
            // La protección es solo del pincel de recurso: el relieve, por ejemplo, sigue su propia regla.
            TileSpec[] tiles = WithBuilding("chacra", "maiz");

            BrushResult result = Paint(tiles, Index(2, 2), TileBrush.ForRelief(Relief.Hill), NewRules());

            Assert.AreEqual(1, result.Painted);
            Assert.AreEqual("maiz", tiles[Index(2, 2)].ResourceId);
        }
    }
}
