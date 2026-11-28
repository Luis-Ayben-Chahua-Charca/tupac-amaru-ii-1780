using System.Linq;
using NUnit.Framework;
using TupacAmaru.Data.Buildings;
using TupacAmaru.Data.Config;
using TupacAmaru.Data.Map;
using TupacAmaru.Data.Units;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.Map;
using UnityEditor;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Los .asset reales de #30 coinciden con 03_Balance §6.2, §7.1–§7.3 y §8.2 (decisiones del humano, 28-11): logística del balance,
    /// forrajeo de terrenos, relieves y edificios, quién consume raciones y Tinta como base de abastecimiento. Solo corren en el editor.
    /// </summary>
    public class LogisticsDataTests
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
        public void ProjectBalance_LogisticsSettings_MatchBalanceDocument()
        {
            LogisticsSettings settings = Balance().ToLogisticsSettings();
            Assert.AreEqual(Fixed4.Half, settings.SuppliedConsumption);           // 03 §7.1
            Assert.AreEqual(Fixed4.One, settings.DeployedConsumption);            // 03 §7.1
            Assert.AreEqual(Fixed4.FromUnits(8), settings.RationCapacity);        // 03 §7.1
            Assert.AreEqual(1, settings.DesertionPerTurn);                        // 03 §7.2
            Assert.AreEqual(4, settings.DesertionLimit);                          // 03 §7.2
            Assert.AreEqual(1, settings.RetiredQuotaLoss);                        // 03 §8.2
            Assert.AreEqual(Fixed4.FromUnits(2), settings.ForcedMarchCost);       // 03 §6.2
            Assert.AreEqual(50, settings.ForcedMarchBonusPercent);                // 03 §6.2
            Assert.AreEqual(1, settings.ResupplyRange);                           // 03 §7.1
            Assert.AreEqual(50, settings.ArmedForagePercent);                     // 03 §7.3
        }

        [Test]
        public void ProjectTerrainsAndReliefs_Forage_MatchBalanceDocument()
        {
            var terrains = Load<TerrainDefinition>().Select(t => t.ToRules()).ToDictionary(t => t.Id);
            Assert.AreEqual(Fixed4.One, terrains[TerrainIds.Valle].ForageWorker);         // 03 §7.3
            Assert.AreEqual(Fixed4.One, terrains[TerrainIds.Pradera].ForageWorker);       // 03 §7.3
            Assert.AreEqual(Fixed4.Half, terrains[TerrainIds.Puna].ForageWorker);         // 03 §7.3
            Assert.IsNull(terrains[TerrainIds.Ciudad].ForageWorker);                      // 03 §7.3: se abastece
            Assert.IsNull(terrains[TerrainIds.Laguna].ForageWorker);                      // intransitable

            var reliefs = Balance().ToReliefRules().ToDictionary(r => r.Relief);
            Assert.AreEqual(Fixed4.Zero, reliefs[Relief.Mountain].ForageOverride);        // 03 §7.3: montaña 0
            Assert.IsNull(reliefs[Relief.Flat].ForageOverride);
            Assert.IsNull(reliefs[Relief.Hill].ForageOverride);
        }

        [Test]
        public void ProjectBuildings_FieldAndPens_ForageThree_OthersNone()
        {
            foreach (BuildingRules rules in Load<BuildingDefinition>().Select(b => b.ToRules()))
            {
                bool fieldOrPen = rules.Id == "chacra" || rules.Id == "corral" || rules.Id == "corral_tinta";
                if (fieldOrPen) Assert.AreEqual(Fixed4.FromUnits(3), rules.ForageWorker, rules.Id);   // 03 §7.3
                else Assert.IsNull(rules.ForageWorker, rules.Id);
            }
        }

        [Test] // decisión del humano, 28-11: solo el comunero rebelde consume raciones
        public void ProjectUnits_OnlyComuneroConsumesRations()
        {
            foreach (UnitRules rules in Load<UnitDefinition>().Select(u => u.ToRules()))
                Assert.AreEqual(rules.Id == UnitIds.Comunero, rules.ConsumesRations, rules.Id);
        }

        [Test] // 11_TDD §5.4: Tinta es la base de abastecimiento
        public void ProjectMap_TintaIsTheOnlySupplyBase()
        {
            MapDefinition map = Load<MapDefinition>().Single(m => m.name == "Mapa_Cerco_Cusco");
            var bases = map.Settlements.Where(s => s.IsSupplyBase).Select(s => s.Id).ToArray();
            CollectionAssert.AreEqual(new[] { "tinta" }, bases);
        }
    }
}
