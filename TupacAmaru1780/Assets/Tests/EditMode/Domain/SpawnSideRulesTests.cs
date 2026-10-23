using System;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Map;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Bando por id de posición inicial (decisión 23-10, tabla provisional hasta US-04): un dragón no es rebelde, un
    /// comunero no es realista, caballo y animal_carga son solo rebeldes y Avilés no es posición inicial.
    /// </summary>
    public class SpawnSideRulesTests
    {
        private static readonly SpawnSideRules Rules = TestConfigBuilder.SpawnSides();

        [TestCase(SpawnSide.Rebel, UnitIds.Comunero)]
        [TestCase(SpawnSide.Rebel, UnitIds.TupacAmaru)]
        [TestCase(SpawnSide.Rebel, UnitIds.Micaela)]
        [TestCase(SpawnSide.Rebel, UnitIds.Tomasa)]
        [TestCase(SpawnSide.Rebel, UnitIds.Horse)]           // Establo de Tinta, 02_LDD §5.1
        [TestCase(SpawnSide.Rebel, UnitIds.PackAnimal)]      // Corral de Tinta, 02_LDD §5.1
        [TestCase(SpawnSide.Realist, UnitIds.LineSoldier)]   // 03_Balance §4.6
        [TestCase(SpawnSide.Realist, UnitIds.Dragoon)]
        [TestCase(SpawnSide.Realist, UnitIds.SpearAuxiliary)]
        [TestCase(SpawnSide.Realist, UnitIds.Militia)]
        [TestCase(SpawnSide.Realist, UnitIds.Lookout)]
        [TestCase(SpawnSide.Realist, UnitIds.Pumacahua)]
        public void CanSpawn_IdDeSuBando_EsPermitido(SpawnSide side, string unitId)
        {
            Assert.IsTrue(Rules.CanSpawn(side, unitId).IsValid, unitId);
        }

        [TestCase(SpawnSide.Rebel, UnitIds.Dragoon)]         // el caso que motivó la regla
        [TestCase(SpawnSide.Rebel, UnitIds.LineSoldier)]
        [TestCase(SpawnSide.Rebel, UnitIds.Pumacahua)]
        [TestCase(SpawnSide.Realist, UnitIds.Comunero)]
        [TestCase(SpawnSide.Realist, UnitIds.TupacAmaru)]
        [TestCase(SpawnSide.Realist, UnitIds.Horse)]         // decisión 23-10 (P1): solo rebeldes
        [TestCase(SpawnSide.Realist, UnitIds.PackAnimal)]
        public void CanSpawn_IdDelOtroBando_EsRechazadoPorBando(SpawnSide side, string unitId)
        {
            ValidationResult result = Rules.CanSpawn(side, unitId);

            Assert.AreEqual(SpawnSideRules.WrongSide, result.ReasonKey, unitId);
        }

        [TestCase(SpawnSide.Realist)]
        [TestCase(SpawnSide.Rebel)]
        public void CanSpawn_Aviles_NoEsPosicionInicialDeNingunBando(SpawnSide side) // decisión 23-10 (P2); 03_Balance §10.4
        {
            Assert.AreEqual(SpawnSideRules.NotAllowed, Rules.CanSpawn(side, UnitIds.Aviles).ReasonKey);
        }

        [TestCase("castillo")]
        [TestCase("")]
        [TestCase(null)]
        public void CanSpawn_IdFueraDeLaTabla_EsRechazado(string unitId)
        {
            Assert.AreEqual(SpawnSideRules.UnknownUnit, Rules.CanSpawn(SpawnSide.Rebel, unitId).ReasonKey);
        }

        [Test]
        public void AllowedIds_Rebeldes_SonLosSeisDeSuBandoEnElOrdenDeLaTabla()
        {
            CollectionAssert.AreEqual(
                new[] { UnitIds.Comunero, UnitIds.TupacAmaru, UnitIds.Micaela, UnitIds.Tomasa, UnitIds.Horse, UnitIds.PackAnimal },
                Rules.AllowedIds(SpawnSide.Rebel).ToArray());
        }

        [Test]
        public void AllowedIds_Realistas_SonLasSeisDeSuBandoSinAviles()
        {
            CollectionAssert.AreEqual(
                new[] { UnitIds.LineSoldier, UnitIds.Dragoon, UnitIds.SpearAuxiliary, UnitIds.Militia, UnitIds.Lookout, UnitIds.Pumacahua },
                Rules.AllowedIds(SpawnSide.Realist).ToArray());
        }

        [Test]
        public void Constructor_IdRepetido_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new SpawnSideRules(new[]
            {
                new SpawnUnitRule(UnitIds.Comunero, SpawnSide.Rebel),
                new SpawnUnitRule(UnitIds.Comunero, SpawnSide.Realist)
            }));
        }

        [Test]
        public void Constructor_FilaSinId_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new SpawnSideRules(new[] { new SpawnUnitRule(string.Empty, SpawnSide.Rebel) }));
        }
    }
}
