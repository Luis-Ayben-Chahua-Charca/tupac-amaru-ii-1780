using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Data.Config;
using TupacAmaru.Data.Economy;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Datos de la economía (#10; 11_TDD §4.1; 03_Balance §7.4): <see cref="ResourceDefinition"/> y la reserva inicial de
    /// <see cref="GameBalanceConfig"/>. Las pruebas de los assets reales (TC-RES-05) solo corren en el editor, cuando los .asset existen.
    /// </summary>
    public class ResourceDataTests
    {
        private const string DataFolder = "Assets/_Project/Data";

        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object created in _created) Object.DestroyImmediate(created);
            _created.Clear();
        }

        private ResourceDefinition NewDefinition(string id, ResourceType type, float cap)
        {
            var definition = ScriptableObject.CreateInstance<ResourceDefinition>();
            _created.Add(definition);
            definition.name = id ?? "sin_id";
            var serialized = new SerializedObject(definition);
            serialized.FindProperty("_id").stringValue = id;
            serialized.FindProperty("_type").enumValueIndex = (int)type;
            serialized.FindProperty("_nameKey").stringValue = "resource." + id;
            serialized.FindProperty("_cap").floatValue = cap;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return definition;
        }

        private List<ResourceDefinition> AllFive() => new List<ResourceDefinition>
        {
            NewDefinition("comida", ResourceType.Food, 100f),
            NewDefinition("madera", ResourceType.Wood, 50f),
            NewDefinition("metal", ResourceType.Metal, 50f),
            NewDefinition("polvora", ResourceType.Powder, 50f),
            NewDefinition("textiles", ResourceType.Textiles, 50f)
        };

        [Test]
        public void ToCapRules_CincoDefiniciones_DevuelveElTopeDeCadaUna()
        {
            // 03_Balance §7.4: Comida 100; el resto 50.
            ResourceCapRules[] rules = ResourceDefinition.ToCapRules(AllFive());

            Assert.AreEqual(ResourceTypes.Count, rules.Length);
            Assert.AreEqual(Fixed4.FromUnits(100), rules.First(rule => rule.Type == ResourceType.Food).Cap);
            Assert.AreEqual(Fixed4.FromUnits(50), rules.First(rule => rule.Type == ResourceType.Textiles).Cap);
        }

        [Test]
        public void ToCapRules_FaltaUnRecurso_LanzaConElNombreDelQueFalta()
        {
            List<ResourceDefinition> four = AllFive();
            four.RemoveAt(3); // Powder

            var ex = Assert.Throws<InvalidOperationException>(() => ResourceDefinition.ToCapRules(four));

            StringAssert.Contains("Powder", ex.Message);
        }

        [Test]
        public void ToCapRules_IdRepetido_Lanza()
        {
            List<ResourceDefinition> list = AllFive();
            list.Add(NewDefinition("comida", ResourceType.Wood, 50f));

            Assert.Throws<InvalidOperationException>(() => ResourceDefinition.ToCapRules(list));
        }

        [Test]
        public void ToCapRules_DosDelMismoTipo_Lanza()
        {
            List<ResourceDefinition> list = AllFive();
            list.Add(NewDefinition("otra_comida", ResourceType.Food, 100f));

            Assert.Throws<InvalidOperationException>(() => ResourceDefinition.ToCapRules(list));
        }

        [Test]
        public void ToCapRules_UnoSinAsignar_Lanza()
        {
            List<ResourceDefinition> list = AllFive();
            list[1] = null;

            Assert.Throws<InvalidOperationException>(() => ResourceDefinition.ToCapRules(list));
        }

        [Test]
        public void ToCapRules_TopeQueNoEsMultiploDeUnCuarto_Lanza()
        {
            ResourceDefinition bad = NewDefinition("comida", ResourceType.Food, 100.1f);

            Assert.Throws<ArgumentException>(() => bad.ToCapRules());
        }

        [Test]
        public void ToCapRules_SinId_Lanza()
        {
            ResourceDefinition bad = NewDefinition("comida", ResourceType.Food, 100f);
            var serialized = new SerializedObject(bad);
            serialized.FindProperty("_id").stringValue = "";
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Assert.Throws<InvalidOperationException>(() => bad.ToCapRules());
        }

        [Test]
        public void ProjectResourceDefinitions_SonCincoConLosIdsNombresYTopesDelBalance()
        {
            // Decisión 05-11 (#10): ids comida, madera, metal, polvora, textiles; nameKey = resource.<id>; 03_Balance §7.4: topes.
            string[] guids = AssetDatabase.FindAssets("t:ResourceDefinition", new[] { DataFolder });
            Assert.AreEqual(ResourceTypes.Count, guids.Length,
                "Debe haber cinco ResourceDefinition en " + DataFolder + " (Create > Tupac Amaru > Resource Definition).");

            var definitions = guids
                .Select(guid => AssetDatabase.LoadAssetAtPath<ResourceDefinition>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToList();
            var expected = new Dictionary<ResourceType, (string id, int cap)>
            {
                { ResourceType.Food, ("comida", 100) },
                { ResourceType.Wood, ("madera", 50) },
                { ResourceType.Metal, ("metal", 50) },
                { ResourceType.Powder, ("polvora", 50) },
                { ResourceType.Textiles, ("textiles", 50) }
            };

            ResourceCapRules[] rules = ResourceDefinition.ToCapRules(definitions);
            foreach (ResourceDefinition definition in definitions)
            {
                (string id, int cap) = expected[definition.Type];
                Assert.AreEqual(id, definition.Id, "El id de " + definition.Type);
                Assert.AreEqual("resource." + id, definition.NameKey, "La nameKey de " + id);
                Assert.AreEqual(Fixed4.FromUnits(cap), rules.First(rule => rule.Type == definition.Type).Cap, "El tope de " + id);
            }
        }

        [Test]
        public void ProjectGameBalanceConfig_ReservaInicialCoincideConElBalance()
        {
            // TC-RES-05: Comida 40, Madera 10, Metal 6, Pólvora 12, Textiles 6 y 15 objetos en el Depósito (03_Balance §7.4).
            string[] configGuids = AssetDatabase.FindAssets("t:GameBalanceConfig", new[] { DataFolder });
            Assert.AreEqual(1, configGuids.Length, "Debe haber exactamente un GameBalanceConfig en " + DataFolder + ".");
            var config = AssetDatabase.LoadAssetAtPath<GameBalanceConfig>(AssetDatabase.GUIDToAssetPath(configGuids[0]));

            var definitions = AssetDatabase.FindAssets("t:ResourceDefinition", new[] { DataFolder })
                .Select(guid => AssetDatabase.LoadAssetAtPath<ResourceDefinition>(AssetDatabase.GUIDToAssetPath(guid)));
            var stockpiles = new FactionStockpiles(ResourceDefinition.ToCapRules(definitions));
            FactionStockpile rebel = stockpiles.Get(Faction.Rebel);

            config.ToInitialStock().ApplyTo(rebel);

            Assert.AreEqual(Fixed4.FromUnits(40), rebel.Resources.Get(ResourceType.Food));
            Assert.AreEqual(Fixed4.FromUnits(10), rebel.Resources.Get(ResourceType.Wood));
            Assert.AreEqual(Fixed4.FromUnits(6), rebel.Resources.Get(ResourceType.Metal));
            Assert.AreEqual(Fixed4.FromUnits(12), rebel.Resources.Get(ResourceType.Powder));
            Assert.AreEqual(Fixed4.FromUnits(6), rebel.Resources.Get(ResourceType.Textiles));
            Assert.AreEqual(3, rebel.Depot.Count("mosquete"));
            Assert.AreEqual(4, rebel.Depot.Count("lanza"));
            Assert.AreEqual(4, rebel.Depot.Count("huaraca"));
            Assert.AreEqual(2, rebel.Depot.Count("alforjas"));
            Assert.AreEqual(1, rebel.Depot.Count("explorador"));
            Assert.AreEqual(15, rebel.Depot.Items.Sum(item => item.Value), "3 + 4 + 4 + 1 montura + 2 + 1");
            Assert.AreEqual(Fixed4.Zero, stockpiles.Get(Faction.Realist).Resources.Get(ResourceType.Food), "En el MVP solo la rebelde tiene datos");
        }
    }
}
