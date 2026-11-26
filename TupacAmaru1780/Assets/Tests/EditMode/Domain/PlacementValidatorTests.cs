using System;
using NUnit.Framework;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Tests.EditMode
{
    public class PlacementValidatorTests
    {
        private const string Valle = "valle";
        private const string Pradera = "pradera";
        private const string Puna = "puna";
        private const string Laguna = "laguna";
        private const string Ciudad = "ciudad";

        private static readonly BuildingRules Chacra = new BuildingRules(
            "chacra",
            new[] { Valle, Pradera },            // 03_Balance §7.8 (decisión 22-10)
            new[] { Relief.Flat },               // 03_Balance §7.8
            WorkKind.Harvest);                   // 03_Balance §7.8

        private static readonly BuildingRules Corral = new BuildingRules(
            "corral",
            new[] { Valle, Pradera, Puna },                  // 03_Balance §7.8 (sin Ciudad/pueblo, decisión 26-11)
            new[] { Relief.Flat, Relief.Hill },              // 03_Balance §7.8
            WorkKind.Herd);                                  // 03_Balance §7.8

        private static readonly BuildingRules Tambo = new BuildingRules(
            "tambo",
            new[] { Valle, Pradera, Puna, Ciudad },          // 03_Balance §7.8
            new[] { Relief.Flat, Relief.Hill });             // 03_Balance §7.8

        private static readonly BuildingRules Herreria = new BuildingRules(
            "herreria",
            new[] { Ciudad, Valle },                         // 03_Balance §7.8
            new[] { Relief.Flat, Relief.Hill });             // 03_Balance §7.8

        // Terrenos y relieves de 03_Balance §6.1 y §7.8 (laguna intransitable; montaña sin construcción, I16).
        private static PlacementValidator NewValidator() =>
            new PlacementValidator(TestConfigBuilder.Terrains(), TestConfigBuilder.Reliefs());

        private static Tile NewTile(string terrain, Relief relief = Relief.Flat) =>
            new Tile(HexCoord.Zero, terrain) { Relief = relief };

        [Test]
        public void CanPlace_TamboEnPlano_EsPermitido() // TC-MAP-04
        {
            Assert.IsTrue(NewValidator().CanPlace(Tambo, NewTile(Valle, Relief.Flat)).IsValid);
        }

        [Test]
        public void CanPlace_TamboEnColina_EsPermitido() // TC-MAP-05
        {
            Assert.IsTrue(NewValidator().CanPlace(Tambo, NewTile(Valle, Relief.Hill)).IsValid);
        }

        [Test]
        public void CanPlace_CualquierEdificioEnMontana_EsRechazadoConRazon() // TC-MAP-06, I16
        {
            Tile mountain = NewTile(Valle, Relief.Mountain);
            mountain.Resource = TestConfigBuilder.NodeOf("maiz");
            foreach (BuildingRules building in new[] { Chacra, Corral, Tambo, Herreria })
            {
                ValidationResult result = NewValidator().CanPlace(building, mountain);
                Assert.IsFalse(result.IsValid, building.Id);
                Assert.AreEqual(PlacementValidator.ReliefForbidsBuilding, result.ReasonKey, building.Id);
            }
        }

        [Test]
        public void CanPlace_ChacraEnPuna_EsRechazadaConRazon() // TC-MAP-07
        {
            Tile puna = NewTile(Puna);
            puna.Resource = TestConfigBuilder.NodeOf("maiz");
            ValidationResult result = NewValidator().CanPlace(Chacra, puna);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(PlacementValidator.TerrainNotAllowed, result.ReasonKey);
        }

        [Test]
        public void CanPlace_ChacraEnValleConMaiz_EsPermitida() // TC-MAP-07
        {
            Tile valle = NewTile(Valle);
            valle.Resource = TestConfigBuilder.NodeOf("maiz");
            Assert.IsTrue(NewValidator().CanPlace(Chacra, valle).IsValid);
        }

        [Test]
        public void CanPlace_ChacraEnPraderaConMaiz_EsPermitida() // decisión 22-10: papa y quinua en valles altos y praderas
        {
            Tile pradera = NewTile(Pradera);
            pradera.Resource = TestConfigBuilder.NodeOf("maiz");
            Assert.IsTrue(NewValidator().CanPlace(Chacra, pradera).IsValid);
        }

        [TestCase("maiz")]
        [TestCase("papa")]
        [TestCase("quinua")]
        [TestCase("trigo")]
        public void CanPlace_ChacraConCualquierCultivo_EsPermitida(string crop) // la Chacra pide Cosecha, no un id
        {
            Tile valle = NewTile(Valle);
            valle.Resource = TestConfigBuilder.NodeOf(crop);
            Assert.IsTrue(NewValidator().CanPlace(Chacra, valle).IsValid, crop);
        }

        [TestCase("papa")]
        [TestCase("quinua")]
        [TestCase("trigo")]
        public void CanPlace_ChacraEnPunaConCultivo_SigueRechazada(string crop) // TC-MAP-07 no cambia
        {
            Tile puna = NewTile(Puna);
            puna.Resource = TestConfigBuilder.NodeOf(crop);
            ValidationResult result = NewValidator().CanPlace(Chacra, puna);
            Assert.AreEqual(PlacementValidator.TerrainNotAllowed, result.ReasonKey);
        }

        [Test]
        public void CanPlace_ChacraEnValleSinMaiz_EsRechazadaPorRecurso() // TC-MAP-07
        {
            ValidationResult result = NewValidator().CanPlace(Chacra, NewTile(Valle));
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(PlacementValidator.MissingResource, result.ReasonKey);
        }

        [Test]
        public void CanPlace_ChacraEnColina_EsRechazadaPorRelieve()
        {
            Tile hill = NewTile(Valle, Relief.Hill);
            hill.Resource = TestConfigBuilder.NodeOf("maiz");
            ValidationResult result = NewValidator().CanPlace(Chacra, hill);
            Assert.AreEqual(PlacementValidator.ReliefNotAllowed, result.ReasonKey);
        }

        [Test]
        public void CanPlace_CorralSinRebano_EsRechazadoConRazon() // TC-MAP-08
        {
            ValidationResult result = NewValidator().CanPlace(Corral, NewTile(Pradera));
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(PlacementValidator.MissingResource, result.ReasonKey);
        }

        [TestCase("ovejas")]
        [TestCase("vacas")]
        [TestCase("llamas_alpacas")]
        public void CanPlace_CorralConCualquierRebano_EsPermitido(string herd) // TC-MAP-08
        {
            Tile tile = NewTile(Pradera);
            tile.Resource = TestConfigBuilder.NodeOf(herd);
            Assert.IsTrue(NewValidator().CanPlace(Corral, tile).IsValid);
        }

        [TestCase(Valle, Relief.Flat)]
        [TestCase(Pradera, Relief.Hill)]
        [TestCase(Puna, Relief.Hill)]
        public void CanPlace_CorralConRebanoEnTerrenoDeCampo_EsPermitido(string terrain, Relief relief) // TC-MAP-08
        {
            Tile tile = NewTile(terrain, relief);
            tile.Resource = TestConfigBuilder.NodeOf("ovejas");
            Assert.IsTrue(NewValidator().CanPlace(Corral, tile).IsValid);
        }

        [Test]
        public void CanPlace_CorralEnCiudad_EsRechazadoPorTerreno() // TC-MAP-08 (decisión 26-11)
        {
            Tile tile = NewTile(Ciudad);
            tile.Resource = TestConfigBuilder.NodeOf("ovejas");
            Assert.AreEqual(PlacementValidator.TerrainNotAllowed, NewValidator().CanPlace(Corral, tile).ReasonKey);
        }

        [Test]
        public void CanPlace_CorralConRecursoQueNoEsRebano_EsRechazado() // TC-MAP-08
        {
            foreach (string resource in new[] { "maiz", "vizcachas", "frutales" })
            {
                Tile tile = NewTile(Pradera);
                tile.Resource = TestConfigBuilder.NodeOf(resource);
                Assert.AreEqual(PlacementValidator.MissingResource, NewValidator().CanPlace(Corral, tile).ReasonKey, resource);
            }
        }

        [Test]
        public void CanPlace_CasillaConEdificio_EsRechazada() // TC-MAP-09
        {
            Tile tile = NewTile(Valle);
            tile.Building = new Building("tambo");
            ValidationResult result = NewValidator().CanPlace(Tambo, tile);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(PlacementValidator.TileOccupied, result.ReasonKey);
        }

        [Test]
        public void CanPlace_CasillaConObra_EsRechazada() // TC-MAP-09
        {
            Tile tile = NewTile(Valle);
            tile.Construction = new Construction("tambo", 2);
            Assert.AreEqual(PlacementValidator.TileOccupied, NewValidator().CanPlace(Tambo, tile).ReasonKey);
        }

        [Test]
        public void CanPlace_EnLaguna_EsRechazado()
        {
            ValidationResult result = NewValidator().CanPlace(Tambo, NewTile(Laguna));
            Assert.AreEqual(PlacementValidator.ImpassableTerrain, result.ReasonKey);
        }

        [Test]
        public void CanPlace_EdificioDeAsentamientoEnCiudad_EsPermitido()
        {
            Assert.IsTrue(NewValidator().CanPlace(Herreria, NewTile(Ciudad)).IsValid);
        }

        [Test]
        public void CanPlace_TerrenoSinReglas_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => NewValidator().CanPlace(Tambo, NewTile("desconocido")));
        }
    }
}
