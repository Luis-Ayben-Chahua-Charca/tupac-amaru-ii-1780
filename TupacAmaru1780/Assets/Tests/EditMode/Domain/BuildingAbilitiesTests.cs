using System;
using NUnit.Framework;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>Edificios con lista de habilidades (US-14, #31; 11_TDD §6.8; parámetros: decisión 26-11).</summary>
    public class BuildingAbilitiesTests
    {
        private static BuildingRules New(string id, params BuildingAbility[] abilities) =>
            new BuildingRules(id, new[] { TerrainIds.Ciudad, TerrainIds.Valle }, new[] { Relief.Flat, Relief.Hill }, null, abilities);

        [Test]
        public void Abilities_SinLista_QuedaVacia()
        {
            // La llamada anterior a #31 (solo colocación) sigue valiendo.
            var rules = new BuildingRules("tambo", new[] { TerrainIds.Valle }, new[] { Relief.Flat });

            Assert.AreEqual(0, rules.Abilities.Count);
            Assert.IsFalse(rules.Has(BuildingAbilityKind.Errand));
        }

        [Test]
        public void Abilities_IglesiaYBaseDeMando_NoTienenNinguna()
        {
            // 11_TDD §6.8: lista vacía para la iglesia y la base de mando (decisión 26-11).
            foreach (string id in new[] { "iglesia", "base_mando" })
            {
                BuildingRules rules = New(id);
                Assert.AreEqual(0, rules.Abilities.Count, id);
                foreach (BuildingAbilityKind kind in Enum.GetValues(typeof(BuildingAbilityKind)))
                    Assert.IsFalse(rules.Has(kind), $"{id}: {kind}");
            }
        }

        [Test]
        public void Abilities_Deposito_EquipaYAbastece()
        {
            BuildingRules rules = New("deposito",
                BuildingAbility.Of(BuildingAbilityKind.Equip), BuildingAbility.Of(BuildingAbilityKind.Resupply));

            Assert.IsTrue(rules.Has(BuildingAbilityKind.Equip));
            Assert.IsTrue(rules.Has(BuildingAbilityKind.Resupply));
            Assert.IsFalse(rules.Has(BuildingAbilityKind.Fabrication));
            Assert.AreEqual(BuildingAbilityKind.Equip, rules.Abilities[0].Kind, "conserva el orden de los datos");
        }

        [Test]
        public void TryGet_HerreriaFabrica_ConUnaRanuraYSinPenalizacion()
        {
            // 03_Balance §7.7: Herrería slots = 1; turnPenalty = 0 (decisión 26-11).
            BuildingRules rules = New("herreria", BuildingAbility.Fabrication(1, 0));

            Assert.IsTrue(rules.TryGet(BuildingAbilityKind.Fabrication, out BuildingAbility fabrication));
            Assert.AreEqual(1, fabrication.Slots);
            Assert.AreEqual(0, fabrication.TurnPenalty);
        }

        [Test]
        public void TryGet_ObrajeProduceYFabrica_ConUnaRanura()
        {
            // 03_Balance §7.5 (Textil) y §7.7: Obraje slots = 1 (decisión del humano, 26-11).
            BuildingRules rules = New("obraje", BuildingAbility.Of(BuildingAbilityKind.Production), BuildingAbility.Fabrication(1));

            Assert.IsTrue(rules.Has(BuildingAbilityKind.Production));
            Assert.IsTrue(rules.TryGet(BuildingAbilityKind.Fabrication, out BuildingAbility fabrication));
            Assert.AreEqual(1, fabrication.Slots);
        }

        [Test]
        public void TryGet_CasaDelCorregidor_DesmantelaSeisLotes()
        {
            // 03_Balance §7.5: máx. 6 lotes (maxLots = 6).
            BuildingRules rules = New("casa_corregidor", BuildingAbility.Extraction(6));

            Assert.IsTrue(rules.TryGet(BuildingAbilityKind.Extraction, out BuildingAbility extraction));
            Assert.AreEqual(6, extraction.MaxLots);
        }

        [Test]
        public void TryGet_HabilidadQueNoTiene_DevuelveFalsoYNulo()
        {
            BuildingRules rules = New("establo", BuildingAbility.Of(BuildingAbilityKind.Stable));

            Assert.IsFalse(rules.TryGet(BuildingAbilityKind.Errand, out BuildingAbility ability));
            Assert.IsNull(ability);
        }

        [Test]
        public void Abilities_CorralDeTinta_TieneAnimalesDeCarga()
        {
            // 11_TDD §6.8: PackAnimals solo en corral_tinta, sin lógica hasta #35 (decisión 26-11).
            BuildingRules rules = New("corral_tinta",
                BuildingAbility.Of(BuildingAbilityKind.Production), BuildingAbility.Of(BuildingAbilityKind.PackAnimals));

            Assert.IsTrue(rules.Has(BuildingAbilityKind.PackAnimals));
        }

        [Test]
        public void Constructor_HabilidadRepetida_Lanza()
        {
            Assert.Throws<ArgumentException>(() => New("deposito",
                BuildingAbility.Of(BuildingAbilityKind.Equip), BuildingAbility.Of(BuildingAbilityKind.Equip)));
        }

        [Test]
        public void Constructor_HabilidadNula_Lanza()
        {
            Assert.Throws<ArgumentException>(() => New("deposito", new BuildingAbility[] { null }));
        }

        [Test]
        public void Of_FabricarODesmantelarSinParametros_Lanza()
        {
            Assert.Throws<ArgumentException>(() => BuildingAbility.Of(BuildingAbilityKind.Fabrication));
            Assert.Throws<ArgumentException>(() => BuildingAbility.Of(BuildingAbilityKind.Extraction));
        }

        [Test]
        public void Of_HabilidadDesconocida_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BuildingAbility.Of((BuildingAbilityKind)99));
        }

        [TestCase(0, 0)]
        [TestCase(-1, 0)]
        [TestCase(1, -1)]
        public void Fabrication_ParametrosFueraDeRango_Lanza(int slots, int turnPenalty)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BuildingAbility.Fabrication(slots, turnPenalty));
        }

        [TestCase(0)]
        [TestCase(-6)]
        public void Extraction_SinLotes_Lanza(int maxLots)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BuildingAbility.Extraction(maxLots));
        }

        [Test]
        public void Ability_SinParametros_ValenCero()
        {
            BuildingAbility equip = BuildingAbility.Of(BuildingAbilityKind.Equip);

            Assert.AreEqual(0, equip.Slots);
            Assert.AreEqual(0, equip.TurnPenalty);
            Assert.AreEqual(0, equip.MaxLots);
        }
    }
}
