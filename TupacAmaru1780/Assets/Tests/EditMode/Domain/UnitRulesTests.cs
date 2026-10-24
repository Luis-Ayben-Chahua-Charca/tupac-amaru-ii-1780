using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    public class UnitRulesTests
    {
        [Test]
        public void UnitRules_SinId_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new UnitRules("", Faction.Rebel, 10, 3, 1, Fixed4.FromUnits(3), 2, 1, true));
        }

        [Test]
        public void UnitRules_PvCero_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new UnitRules("x", Faction.Rebel, 0, 3, 1, Fixed4.FromUnits(3), 2, 1, true));
        }

        [Test]
        public void UnitRules_AtaqueNegativo_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new UnitRules("x", Faction.Rebel, 10, -1, 1, Fixed4.FromUnits(3), 2, 1, true));
        }

        [Test]
        public void UnitRules_ComposicionVaciaSeNormalizaANull()
        {
            var rules = new UnitRules("x", Faction.Rebel, 10, 3, 1, Fixed4.FromUnits(3), 2, 1, true, "", "", "");
            Assert.IsNull(rules.DefaultEquipmentId);
            Assert.IsNull(rules.DefaultMountId);
            Assert.IsNull(rules.DefaultProfessionId);
        }

        [Test]
        public void EquipmentRules_RangoNegativo_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new EquipmentRules("x", EquipmentSlot.Equipment, 0, 0, -1, Fixed4.Zero, null, 0, null, false));
        }

        [Test]
        public void EquipmentRules_VisionFijaNegativa_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new EquipmentRules("x", EquipmentSlot.Equipment, 0, 0, 1, Fixed4.Zero, null, 0, -1, false));
        }

        [Test]
        public void ProfessionRules_SinId_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new ProfessionRules(null, 0, 0, Fixed4.Zero, null, false));
        }

        [Test]
        public void UnitCatalog_IdRepetido_Lanza()
        {
            EquipmentRules[] twice = { UnitTestCatalog.Equipment()[0], UnitTestCatalog.Equipment()[0] };
            Assert.Throws<ArgumentException>(() => new UnitCatalog(UnitTestCatalog.Units(), twice, UnitTestCatalog.Professions()));
        }

        [Test]
        public void UnitCatalog_BuscaPorId_YDevuelveLasReglas()
        {
            UnitCatalog catalog = UnitTestCatalog.Build();

            Assert.AreEqual(Faction.Realist, catalog.GetUnit("dragon").Side);
            Assert.IsTrue(catalog.TryGetEquipment(UnitTestCatalog.Horse, out EquipmentRules horse));
            Assert.AreEqual(EquipmentSlot.Mount, horse.Slot);
            Assert.IsFalse(catalog.TryGetProfession("no_existe", out _));
            Assert.Throws<ArgumentException>(() => catalog.GetUnit("no_existe"));
        }
    }
}
