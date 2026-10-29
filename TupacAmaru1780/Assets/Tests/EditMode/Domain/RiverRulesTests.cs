using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;

namespace TupacAmaru.Tests.EditMode
{
    public class RiverRulesTests
    {
        private static ValidationResult Check(string terrainA, Relief reliefA, string terrainB, Relief reliefB) =>
            TestConfigBuilder.NewRiverRules().CanHaveRiver(terrainA, reliefA, terrainB, reliefB);

        [Test]
        public void CanHaveRiver_PlanoConPlano_EsPermitido() // TC-MAP-17: plano–plano sí
        {
            Assert.IsTrue(Check(TerrainIds.Valle, Relief.Flat, TerrainIds.Pradera, Relief.Flat).IsValid);
        }

        [TestCase(Relief.Hill)]
        [TestCase(Relief.Mountain)]
        public void CanHaveRiver_PlanoConColinaOMontana_EsRechazadoPorRelieve(Relief relief) // TC-MAP-17
        {
            ValidationResult result = Check(TerrainIds.Valle, Relief.Flat, TerrainIds.Valle, relief);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(RiverRules.ReliefNotAllowed, result.ReasonKey);
        }

        [Test]
        public void CanHaveRiver_ConColinaEnCualquierLado_EsRechazado()
        {
            Assert.IsFalse(Check(TerrainIds.Valle, Relief.Hill, TerrainIds.Valle, Relief.Flat).IsValid);
        }

        [Test]
        public void CanHaveRiver_JuntoALaguna_EsRechazadoPorAgua() // TC-MAP-17: la laguna nunca
        {
            ValidationResult result = Check(TerrainIds.Valle, Relief.Flat, TerrainIds.Laguna, Relief.Flat);
            Assert.AreEqual(RiverRules.Water, result.ReasonKey);
        }

        [Test]
        public void CanHaveRiver_LagunaConColina_DaPrimeroLaRazonDeAgua()
        {
            Assert.AreEqual(RiverRules.Water, Check(TerrainIds.Laguna, Relief.Hill, TerrainIds.Valle, Relief.Flat).ReasonKey);
        }

        [Test]
        public void CanHaveRiver_CambiandoElDatoEnColina_PasaSinTocarCodigo() // TC-MAP-17: allowsRiver = true en colina
        {
            var reliefs = new[]
            {
                new ReliefRules(Relief.Flat, true, true, MoveMode.Add, Fixed4.Zero, 0, false, false),
                new ReliefRules(Relief.Hill, true, true, MoveMode.Add, Fixed4.One, 1, false, false),   // dato cambiado: allowsRiver = true
                new ReliefRules(Relief.Mountain, false, false, MoveMode.Fixed, Fixed4.FromUnits(3), 2, true, true)
            };
            var rules = new RiverRules(TestConfigBuilder.Terrains(), reliefs);

            Assert.IsTrue(rules.CanHaveRiver(TerrainIds.Valle, Relief.Flat, TerrainIds.Valle, Relief.Hill).IsValid);
            Assert.IsFalse(rules.CanHaveRiver(TerrainIds.Valle, Relief.Flat, TerrainIds.Laguna, Relief.Flat).IsValid); // laguna nunca
        }

        [Test]
        public void CanHaveRiver_UsaElCampoAguaYNoLoIntransitable()
        {
            // Un terreno intransitable que no es agua (caso futuro) no impide el río.
            var terrains = new[]
            {
                new TerrainRules("valle", false, false, Fixed4.One),
                new TerrainRules("roca", true, false, Fixed4.Zero)
            };
            var rules = new RiverRules(terrains, TestConfigBuilder.Reliefs());

            Assert.IsTrue(rules.CanHaveRiver("valle", Relief.Flat, "roca", Relief.Flat).IsValid);
        }

        [Test]
        public void CanHaveRiver_TerrenoSinReglas_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => Check("desconocido", Relief.Flat, TerrainIds.Valle, Relief.Flat));
        }
    }
}
