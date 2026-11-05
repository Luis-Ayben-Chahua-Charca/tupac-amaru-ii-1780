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

        [TestCase(Faction.Rebel, UnitIds.Comunero)]
        [TestCase(Faction.Rebel, UnitIds.TupacAmaru)]
        [TestCase(Faction.Rebel, UnitIds.Micaela)]
        [TestCase(Faction.Rebel, UnitIds.Tomasa)]
        [TestCase(Faction.Rebel, UnitIds.Horse)]           // Establo de Tinta, 02_LDD §5.1
        [TestCase(Faction.Rebel, UnitIds.PackAnimal)]      // Corral de Tinta, 02_LDD §5.1
        [TestCase(Faction.Realist, UnitIds.LineSoldier)]   // 03_Balance §4.6
        [TestCase(Faction.Realist, UnitIds.Dragoon)]
        [TestCase(Faction.Realist, UnitIds.SpearAuxiliary)]
        [TestCase(Faction.Realist, UnitIds.Militia)]
        [TestCase(Faction.Realist, UnitIds.Lookout)]
        [TestCase(Faction.Realist, UnitIds.Pumacahua)]
        public void CanSpawn_IdDeSuBando_EsPermitido(Faction side, string unitId)
        {
            Assert.IsTrue(Rules.CanSpawn(side, unitId).IsValid, unitId);
        }

        [TestCase(Faction.Rebel, UnitIds.Dragoon)]         // el caso que motivó la regla
        [TestCase(Faction.Rebel, UnitIds.LineSoldier)]
        [TestCase(Faction.Rebel, UnitIds.Pumacahua)]
        [TestCase(Faction.Realist, UnitIds.Comunero)]
        [TestCase(Faction.Realist, UnitIds.TupacAmaru)]
        [TestCase(Faction.Realist, UnitIds.Horse)]         // decisión 23-10 (P1): solo rebeldes
        [TestCase(Faction.Realist, UnitIds.PackAnimal)]
        public void CanSpawn_IdDelOtroBando_EsRechazadoPorBando(Faction side, string unitId)
        {
            ValidationResult result = Rules.CanSpawn(side, unitId);

            Assert.AreEqual(SpawnSideRules.WrongSide, result.ReasonKey, unitId);
        }

        [TestCase(Faction.Realist)]
        [TestCase(Faction.Rebel)]
        public void CanSpawn_Aviles_NoEsPosicionInicialDeNingunBando(Faction side) // decisión 23-10 (P2); 03_Balance §10.4
        {
            Assert.AreEqual(SpawnSideRules.NotAllowed, Rules.CanSpawn(side, UnitIds.Aviles).ReasonKey);
        }

        [TestCase("castillo")]
        [TestCase("")]
        [TestCase(null)]
        public void CanSpawn_IdFueraDeLaTabla_EsRechazado(string unitId)
        {
            Assert.AreEqual(SpawnSideRules.UnknownUnit, Rules.CanSpawn(Faction.Rebel, unitId).ReasonKey);
        }

        [Test]
        public void AllowedIds_Rebeldes_SonLosSeisDeSuBandoEnElOrdenDeLaTabla()
        {
            CollectionAssert.AreEqual(
                new[] { UnitIds.Comunero, UnitIds.TupacAmaru, UnitIds.Micaela, UnitIds.Tomasa, UnitIds.Horse, UnitIds.PackAnimal },
                Rules.AllowedIds(Faction.Rebel).ToArray());
        }

        [Test]
        public void AllowedIds_Realistas_SonLasSeisDeSuBandoSinAviles()
        {
            CollectionAssert.AreEqual(
                new[] { UnitIds.LineSoldier, UnitIds.Dragoon, UnitIds.SpearAuxiliary, UnitIds.Militia, UnitIds.Lookout, UnitIds.Pumacahua },
                Rules.AllowedIds(Faction.Realist).ToArray());
        }

        [Test]
        public void Constructor_IdRepetido_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new SpawnSideRules(new[]
            {
                new SpawnUnitRule(UnitIds.Comunero, Faction.Rebel),
                new SpawnUnitRule(UnitIds.Comunero, Faction.Realist)
            }));
        }

        [Test]
        public void Constructor_FilaSinId_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new SpawnSideRules(new[] { new SpawnUnitRule(string.Empty, Faction.Rebel) }));
        }
    }
}
