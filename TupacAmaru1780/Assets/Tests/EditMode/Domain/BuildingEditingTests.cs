using System.Collections.Generic;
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
    /// Pincel de edificio inicial (11_TDD §6.21): solo se coloca donde <see cref="PlacementValidator"/> lo permite y se
    /// muestra la razón si no. Cubre TC-MAP-04 a TC-MAP-09 desde el editor.
    /// </summary>
    public class BuildingEditingTests
    {
        private const int Width = 6;
        private const int Height = 4;
        private const int Target = 1 * Width + 2;

        private static readonly TerrainLayerRules Layers = TestLayerRules.New();

        private static PlacementValidator NewValidator() =>
            new PlacementValidator(TestConfigBuilder.Terrains(), TestConfigBuilder.Reliefs());

        private static TileSpec[] NewTiles(string terrain = TerrainIds.Valle, string resource = null, Relief relief = Relief.Flat)
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            tiles[Target] = new TileSpec { Terrain = terrain, ResourceId = resource, Relief = relief };
            return tiles;
        }

        private static ValidationResult Place(TileSpec[] tiles, string buildingId) =>
            BuildingEditing.TryPlace(
                tiles, Target, buildingId, TestConfigBuilder.Buildings(), NewValidator(), TestConfigBuilder.Resources(), Layers);

        [Test]
        public void TryPlace_ChacraEnValleConMaiz_LaColocaYEscribeElId() // TC-MAP-07
        {
            TileSpec[] tiles = NewTiles(TerrainIds.Valle, "maiz");

            ValidationResult result = Place(tiles, "chacra");

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual("chacra", tiles[Target].BuildingId);
        }

        [Test]
        public void TryPlace_TamboEnPlano_EsPermitido() // TC-MAP-04
        {
            Assert.IsTrue(Place(NewTiles(), "tambo").IsValid);
        }

        [Test]
        public void TryPlace_TamboEnColina_EsPermitido() // TC-MAP-05
        {
            Assert.IsTrue(Place(NewTiles(relief: Relief.Hill), "tambo").IsValid);
        }

        [Test]
        public void TryPlace_EdificioEnMontana_EsRechazadoConRazon() // TC-MAP-06
        {
            TileSpec[] tiles = NewTiles(relief: Relief.Mountain);

            ValidationResult result = Place(tiles, "tambo");

            Assert.AreEqual(PlacementValidator.ReliefForbidsBuilding, result.ReasonKey);
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Target].BuildingId), "si se rechaza, la casilla no cambia");
        }

        [Test]
        public void TryPlace_ChacraEnPuna_EsRechazadaPorTerreno() // TC-MAP-07
        {
            TileSpec[] tiles = NewTiles(TerrainIds.Puna, "maiz");

            Assert.AreEqual(PlacementValidator.TerrainNotAllowed, Place(tiles, "chacra").ReasonKey);
        }

        [Test]
        public void TryPlace_CorralSinRebano_EsRechazadoPorRecurso() // TC-MAP-08
        {
            Assert.AreEqual(PlacementValidator.MissingResource, Place(NewTiles(), "corral").ReasonKey);
        }

        [Test]
        public void TryPlace_CasillaConEdificio_EsRechazada() // TC-MAP-09: hay que borrar antes
        {
            TileSpec[] tiles = NewTiles();
            tiles[Target].BuildingId = "tambo";

            Assert.AreEqual(PlacementValidator.TileOccupied, Place(tiles, "tambo").ReasonKey);
        }

        [Test]
        public void TryPlace_SobreAgua_EsRechazadoPorAgua() // decisión 22-10
        {
            TileSpec[] tiles = NewTiles(TerrainIds.Laguna);

            Assert.AreEqual(TerrainLayerRules.Water, Place(tiles, "tambo").ReasonKey);
        }

        [Test]
        public void TryPlace_EdificioSinDefinicion_EsRechazado()
        {
            Assert.AreEqual(BuildingEditing.Unknown, Place(NewTiles(), "castillo").ReasonKey);
        }

        [Test]
        public void TryPlace_ConservaLasDemasCapasDeLaCasilla()
        {
            TileSpec[] tiles = NewTiles(TerrainIds.Valle, "maiz");
            tiles[Target].Road = RoadLevel.Trail;
            tiles[Target].DefenseBonus = 2;

            Place(tiles, "chacra");

            Assert.AreEqual("maiz", tiles[Target].ResourceId);
            Assert.AreEqual(RoadLevel.Trail, tiles[Target].Road);
            Assert.AreEqual(2, tiles[Target].DefenseBonus);
        }

        [Test]
        public void TryPlace_CorralConOvejasEnZonaDePueblo_LoColocaYConservaElPueblo()
        {
            // El Corral de Tinta está en la zona de ciudad (02_LDD §4.1): la casilla de un pueblo no debe impedir colocarlo.
            TileSpec[] tiles = NewTiles(TerrainIds.Valle, "ovejas");
            tiles[Target].SettlementId = "tinta";
            tiles[Target].Zone = ZoneKind.City;

            ValidationResult result = Place(tiles, "corral");

            Assert.IsTrue(result.IsValid, result.ReasonKey);
            Assert.AreEqual("corral", tiles[Target].BuildingId);
            Assert.AreEqual("tinta", tiles[Target].SettlementId);
            Assert.AreEqual(ZoneKind.City, tiles[Target].Zone);
        }

        [Test]
        public void TryPlace_CorralSinRebanoEnZonaDePueblo_SigueRechazandoPorRecurso() // TC-MAP-08
        {
            TileSpec[] tiles = NewTiles();
            tiles[Target].SettlementId = "tinta";
            tiles[Target].Zone = ZoneKind.Town;

            Assert.AreEqual(PlacementValidator.MissingResource, Place(tiles, "corral").ReasonKey);
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Target].BuildingId));
        }

        [Test]
        public void Remove_QuitaElEdificioDeLasCasillas()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Target].BuildingId = "tambo";
            tiles[Target + 1].BuildingId = "corral";

            int removed = BuildingEditing.Remove(tiles, new List<int> { Target, Target + 1, Target + 2 });

            Assert.AreEqual(2, removed, "la tercera casilla no tenía edificio");
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Target].BuildingId));
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Target + 1].BuildingId));
        }
    }
}
