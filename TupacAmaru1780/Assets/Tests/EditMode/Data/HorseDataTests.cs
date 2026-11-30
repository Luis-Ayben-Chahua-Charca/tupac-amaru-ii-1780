using System.Linq;
using NUnit.Framework;
using TupacAmaru.Data.Buildings;
using TupacAmaru.Data.Config;
using TupacAmaru.Data.Items;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Horses;
using UnityEditor;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Los .asset reales de #34 coinciden con 03_Balance §4.3, §7.4 y §7.6 (decisiones del humano, 29-11): valores de los caballos, el
    /// objeto de montura del jinete, la montura que se gasta al ensillar y el edificio con Establo. Solo corren en el editor.
    /// </summary>
    public class HorseDataTests
    {
        private const string DataFolder = "Assets/_Project/Data";

        private static T[] Load<T>() where T : UnityEngine.Object =>
            AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { DataFolder })
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid))).ToArray();

        private static GameBalanceConfig Balance()
        {
            GameBalanceConfig[] configs = Load<GameBalanceConfig>();
            Assert.AreEqual(1, configs.Length, "Debe haber exactamente un GameBalanceConfig en " + DataFolder + ".");
            return configs[0];
        }

        [Test]
        public void ProjectBalance_HorseSettings_MatchBalanceDocument()
        {
            HorseSettings settings = Balance().ToHorseSettings();
            Assert.AreEqual(4, settings.BreedTurns);                              // 03 §7.6
            Assert.AreEqual(Fixed4.FromUnits(3), settings.BreedFoodCost);         // 03 §7.6
            Assert.AreEqual(6, settings.StableCap);                               // 03 §7.6
            Assert.AreEqual(1, settings.GuardRange);                              // 03 §7.6
            Assert.AreEqual(1, settings.StableRange);                             // equipRange (Q3)
            Assert.AreEqual(2, settings.InitialStableHorses);                     // 03 §7.4
            Assert.AreEqual(1, settings.InitialSaddledHorses);                    // 03 §7.4
        }

        [Test]
        public void ProjectBalance_HorseItems_ExistWithTheRightSlot()
        {
            HorseSettings settings = Balance().ToHorseSettings();
            var items = Load<ItemDefinition>().ToDictionary(i => i.Id);

            Assert.IsTrue(items.ContainsKey(settings.MountItemId), settings.MountItemId);
            var mount = items[settings.MountItemId] as EquipmentDefinition;
            Assert.IsNotNull(mount, "El objeto de montura del jinete debe ser un EquipmentDefinition.");
            Assert.AreEqual(EquipmentSlot.Mount, mount.Slot);                     // 03 §4.3: ranura de montura

            Assert.IsTrue(items.ContainsKey(settings.SaddleItemId), settings.SaddleItemId);
            Assert.IsFalse(items[settings.SaddleItemId] is EquipmentDefinition);  // 03 §7.4: la montura no tiene ranura
        }

        [Test]
        public void ProjectBuildings_SomeBuildingIsAStable()
        {
            Assert.IsTrue(Load<BuildingDefinition>().Select(b => b.ToRules()).Any(r => r.Has(BuildingAbilityKind.Stable)));
        }
    }
}
