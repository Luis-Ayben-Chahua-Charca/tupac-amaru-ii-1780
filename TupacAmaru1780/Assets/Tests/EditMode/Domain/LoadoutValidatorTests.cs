using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    // TC-UNIT-02: 1 ranura de equipamiento, 0–1 montura, 0–1 profesión; cada cosa en su ranura y su bando.
    public class LoadoutValidatorTests
    {
        private static readonly UnitCatalog Catalog = UnitTestCatalog.Build();
        private static readonly HexCoord Origin = new HexCoord(0, 0);

        private static Unit NewUnit(string definitionId, UnitLoadout? loadout = null)
        {
            var roster = new UnitRoster(Catalog);
            ValidationResult result = roster.TryAdd(definitionId, Origin, out Unit unit, loadout);
            Assert.IsTrue(result.IsValid, result.ToString());
            return unit;
        }

        private static void AssertRejected(string reason, ValidationResult result)
        {
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(reason, result.ReasonKey);
        }

        [Test]
        public void TryEquip_ObjetoEnRanuraLibre_Equipa()
        {
            Unit unit = NewUnit(UnitIds.Comunero);

            Assert.IsTrue(unit.TryEquip(UnitTestCatalog.Spear).IsValid);

            Assert.AreEqual(UnitTestCatalog.Spear, unit.Loadout.EquipmentId);
        }

        [Test]
        public void TryEquip_SegundoEquipamiento_SeRechazaYNoCambiaNada()
        {
            // TC-UNIT-02: «Equipar un segundo objeto» → rechazado, una sola ranura de equipamiento
            Unit unit = NewUnit(UnitIds.Comunero);
            unit.TryEquip(UnitTestCatalog.Spear);

            AssertRejected(LoadoutValidator.EquipmentSlotOccupied, unit.TryEquip(UnitTestCatalog.Musket));

            Assert.AreEqual(UnitTestCatalog.Spear, unit.Loadout.EquipmentId);
        }

        [Test]
        public void TryEquip_SegundaMontura_SeRechazaAunqueSeaOtroTipo()
        {
            // 03_Balance §4.3: montura o animal, 0–1 (comparten la ranura)
            Unit unit = NewUnit(UnitIds.Comunero);
            Assert.IsTrue(unit.TryEquip(UnitTestCatalog.Horse).IsValid);

            AssertRejected(LoadoutValidator.MountSlotOccupied, unit.TryEquip(UnitTestCatalog.PackAnimal));

            Assert.AreEqual(UnitTestCatalog.Horse, unit.Loadout.MountId);
        }

        [Test]
        public void TryEquip_EquipamientoYMontura_SonRanurasDistintas()
        {
            Unit unit = NewUnit(UnitIds.Comunero);

            Assert.IsTrue(unit.TryEquip(UnitTestCatalog.Spear).IsValid);
            Assert.IsTrue(unit.TryEquip(UnitTestCatalog.Horse).IsValid);

            Assert.AreEqual(UnitTestCatalog.Spear, unit.Loadout.EquipmentId);
            Assert.AreEqual(UnitTestCatalog.Horse, unit.Loadout.MountId);
        }

        [Test]
        public void TryEquip_ObjetoInexistente_SeRechaza()
        {
            AssertRejected(LoadoutValidator.UnknownItem, NewUnit(UnitIds.Comunero).TryEquip("no_existe"));
        }

        [Test]
        public void TryAssignProfession_Libre_LaAsigna()
        {
            Unit unit = NewUnit(UnitIds.Comunero);

            Assert.IsTrue(unit.TryAssignProfession(UnitTestCatalog.Shepherd).IsValid);

            Assert.AreEqual(UnitTestCatalog.Shepherd, unit.Loadout.ProfessionId);
        }

        [Test]
        public void TryAssignProfession_Segunda_SeRechazaYNoCambiaNada()
        {
            // TC-UNIT-02: «asignar segunda profesión» → rechazado, 0–1 profesión
            Unit unit = NewUnit(UnitIds.Comunero);
            unit.TryAssignProfession(UnitTestCatalog.Shepherd);

            AssertRejected(LoadoutValidator.ProfessionOccupied, unit.TryAssignProfession(UnitTestCatalog.Farmer));

            Assert.AreEqual(UnitTestCatalog.Shepherd, unit.Loadout.ProfessionId);
        }

        [Test]
        public void TryAssignProfession_FormacionMilitarARebelde_SeRechaza()
        {
            // 03_Balance §4.4: Formación militar, solo realistas
            Unit rebel = NewUnit(UnitIds.Comunero);

            AssertRejected(LoadoutValidator.ProfessionWrongFaction, rebel.TryAssignProfession(UnitTestCatalog.MilitaryTraining));

            Assert.IsNull(rebel.Loadout.ProfessionId);
        }

        [Test]
        public void TryAssignProfession_FormacionMilitarARealista_LaAsigna()
        {
            Unit realist = NewUnit(UnitIds.Militia);

            Assert.IsTrue(realist.TryAssignProfession(UnitTestCatalog.MilitaryTraining).IsValid);
        }

        [Test]
        public void TryAssignProfession_Inexistente_SeRechaza()
        {
            AssertRejected(LoadoutValidator.UnknownProfession, NewUnit(UnitIds.Comunero).TryAssignProfession("no_existe"));
        }

        [Test]
        public void Stats_DespuesDeEquipar_UsaLaComposicionNueva()
        {
            // TC-UNIT-01 por la vía de la unidad: comunero + lanza + caballo + Pastor (03_Balance §4.5, Jinete)
            Unit unit = NewUnit(UnitIds.Comunero);
            unit.TryEquip(UnitTestCatalog.Spear);
            unit.TryEquip(UnitTestCatalog.Horse);
            unit.TryAssignProfession(UnitTestCatalog.Shepherd);

            Assert.AreEqual(new UnitStats(10, 5, 1, Fixed4.FromUnits(5), 3, 1), unit.Stats);
        }

        // ---------- Validate: composiciones completas ----------

        [Test]
        public void Validate_ObjetoEnRanuraEquivocada_SeRechaza()
        {
            UnitRules comunero = Catalog.GetUnit(UnitIds.Comunero);

            var lanceAsMount = new UnitLoadout(null, UnitTestCatalog.Spear, null);
            var horseAsEquipment = new UnitLoadout(UnitTestCatalog.Horse, null, null);

            AssertRejected(LoadoutValidator.WrongSlot, LoadoutValidator.Validate(comunero, lanceAsMount, Catalog));
            AssertRejected(LoadoutValidator.WrongSlot, LoadoutValidator.Validate(comunero, horseAsEquipment, Catalog));
        }

        [Test]
        public void Validate_IdsInexistentes_SeRechazan()
        {
            UnitRules comunero = Catalog.GetUnit(UnitIds.Comunero);

            AssertRejected(LoadoutValidator.UnknownItem,
                LoadoutValidator.Validate(comunero, new UnitLoadout("x", null, null), Catalog));
            AssertRejected(LoadoutValidator.UnknownItem,
                LoadoutValidator.Validate(comunero, new UnitLoadout(null, "x", null), Catalog));
            AssertRejected(LoadoutValidator.UnknownProfession,
                LoadoutValidator.Validate(comunero, new UnitLoadout(null, null, "x"), Catalog));
        }

        [Test]
        public void Validate_ComposicionPorDefectoDeCadaUnidadDelCatalogo_EsCoherente()
        {
            // Sirve también como comprobación de datos: ningún tipo de 03_Balance §4 nace con una composición inválida.
            foreach (UnitRules rules in Catalog.Units)
            {
                ValidationResult result = LoadoutValidator.Validate(rules, UnitLoadout.FromDefaults(rules), Catalog);
                Assert.IsTrue(result.IsValid, rules.Id + ": " + result);
            }
        }

        [Test]
        public void Validate_PackAnimalComoMontura_EsValido()
        {
            UnitRules comunero = Catalog.GetUnit(UnitIds.Comunero);
            var arriero = new UnitLoadout(UnitTestCatalog.Saddlebags, UnitTestCatalog.PackAnimal, null);

            Assert.IsTrue(LoadoutValidator.Validate(comunero, arriero, Catalog).IsValid);
        }
    }
}
