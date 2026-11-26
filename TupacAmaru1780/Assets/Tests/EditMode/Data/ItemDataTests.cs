using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Data.Buildings;
using TupacAmaru.Data.Config;
using TupacAmaru.Data.Items;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using UnityEditor;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Objetos reales de <c>Data/Items</c> (#32; 03_Balance §7.4 y §7.7; decisión 26-11). Solo corren en el editor, con los .asset.
    /// </summary>
    public class ItemDataTests
    {
        private const string DataFolder = "Assets/_Project/Data";

        private static List<ItemDefinition> AllItems() => AssetDatabase.FindAssets("t:ItemDefinition", new[] { DataFolder })
            .Select(guid => AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(item => item != null)
            .ToList();

        private static GameBalanceConfig Balance()
        {
            string[] guids = AssetDatabase.FindAssets("t:GameBalanceConfig", new[] { DataFolder });
            Assert.AreEqual(1, guids.Length, "Debe haber un solo GameBalanceConfig en Data.");
            return AssetDatabase.LoadAssetAtPath<GameBalanceConfig>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        [Test]
        public void IdsDelDepositoInicial_ExistenComoItemDefinition() // Issue #32
        {
            var ids = new HashSet<string>(AllItems().Select(item => item.Id));

            foreach (KeyValuePair<string, int> item in Balance().ToInitialStock().DepotItems)
                Assert.IsTrue(ids.Contains(item.Key), $"El objeto inicial '{item.Key}' no tiene ItemDefinition.");
        }

        [Test]
        public void Ids_NoSeRepiten()
        {
            List<string> ids = AllItems().Select(item => item.Id).ToList();

            CollectionAssert.AllItemsAreNotNull(ids);
            CollectionAssert.AllItemsAreUnique(ids);
        }

        [Test]
        public void Montura_EsItemSinRanura() // 03 §7.4, decisión 26-11 (P2)
        {
            ItemDefinition montura = AllItems().SingleOrDefault(item => item.Id == "montura");

            Assert.IsNotNull(montura, "Falta el ItemDefinition 'montura'.");
            Assert.IsNotInstanceOf<EquipmentDefinition>(montura);
        }

        [Test]
        public void ProducedAt_TieneLaHabilidadFabrication() // decisión 26-11 (P3)
        {
            foreach (ItemDefinition item in AllItems())
            {
                ItemRules rules = item.ToItemRules();
                if (!rules.IsCraftable) continue;
                BuildingRules building = FindBuilding(rules.ProducedAt);
                Assert.IsTrue(rules.CanBeMadeAt(building), $"'{item.Id}' se fabrica en '{rules.ProducedAt}', que no tiene Fabrication.");
            }
        }

        // 03_Balance §7.7: costo (Madera, Metal, Pólvora, Textil), turnos y edificio.
        [TestCase("taclla", 1, 1, 0, 0, 1, "herreria")]
        [TestCase("lazo", 0, 0, 0, 1, 1, "obraje")]
        [TestCase("martillo", 1, 2, 0, 0, 2, "herreria")]
        [TestCase("pico", 1, 2, 0, 0, 2, "herreria")]
        [TestCase("hacha", 1, 1, 0, 0, 1, "herreria")]
        [TestCase("lanza", 2, 1, 0, 0, 1, "herreria")]
        [TestCase("huaraca", 0, 0, 0, 1, 1, "obraje")]
        [TestCase("mosquete", 2, 3, 3, 1, 3, "herreria")]
        [TestCase("alforjas", 0, 1, 0, 2, 1, "herreria")]
        [TestCase("montura", 1, 1, 0, 2, 2, "herreria")]
        [TestCase("explorador", 0, 0, 0, 1, 1, "obraje")]
        public void Receta_CoincideCon03(string id, int wood, int metal, int powder, int textiles, int turns, string building)
        {
            ItemDefinition item = AllItems().SingleOrDefault(candidate => candidate.Id == id);
            Assert.IsNotNull(item, $"Falta el ItemDefinition '{id}'.");
            ItemRules rules = item.ToItemRules();

            Assert.AreEqual(Fixed4.FromUnits(wood), rules.Cost.Get(ResourceType.Wood), id + " madera");
            Assert.AreEqual(Fixed4.FromUnits(metal), rules.Cost.Get(ResourceType.Metal), id + " metal");
            Assert.AreEqual(Fixed4.FromUnits(powder), rules.Cost.Get(ResourceType.Powder), id + " pólvora");
            Assert.AreEqual(Fixed4.FromUnits(textiles), rules.Cost.Get(ResourceType.Textiles), id + " textil");
            Assert.AreEqual(Fixed4.Zero, rules.Cost.Get(ResourceType.Food), id + " comida");
            Assert.AreEqual(turns, rules.BaseTurns, id + " turnos");
            Assert.AreEqual(building, rules.ProducedAt, id + " edificio");
        }

        [TestCase("caballo_ensillado")]
        [TestCase("animal_carga")]
        public void NoSeFabrican(string id)
        {
            ItemDefinition item = AllItems().SingleOrDefault(candidate => candidate.Id == id);
            Assert.IsNotNull(item, $"Falta el ItemDefinition '{id}'.");

            Assert.IsFalse(item.ToItemRules().IsCraftable);
        }

        private static BuildingRules FindBuilding(string id)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:BuildingDefinition", new[] { DataFolder }))
            {
                var building = AssetDatabase.LoadAssetAtPath<BuildingDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (building != null && building.Id == id) return building.ToRules();
            }
            Assert.Fail($"No existe el BuildingDefinition '{id}'.");
            return null;
        }
    }
}
