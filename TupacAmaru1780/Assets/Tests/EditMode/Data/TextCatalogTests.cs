using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TupacAmaru.Data.Narrative;
using TupacAmaru.Domain.Text;
using UnityEditor;
using UnityEngine;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Catálogo de textos (#138; 11_TDD §6.18; 04_Guion §12): TC-TEXT-04 (toda clave usada por un <c>.asset</c> existe en el catálogo) y el
    /// comportamiento de <see cref="TextCatalog"/> con filas inválidas. Una clave de un asset puede ser la base de variantes
    /// (<c>E-01</c> con <c>E-01.preparado</c>, 04_Guion §12.1).
    /// </summary>
    public class TextCatalogTests
    {
        private const string DataFolder = "Assets/_Project/Data";

        private static readonly Regex ArraySuffix = new Regex(@"\.Array\.data\[\d+\]$");

        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object created in _created) Object.DestroyImmediate(created);
            _created.Clear();
        }

        private TextCatalog InMemory(params (string key, string text)[] rows)
        {
            var catalog = ScriptableObject.CreateInstance<TextCatalog>();
            _created.Add(catalog);
            var entries = new List<TextEntry>();
            foreach ((string key, string text) in rows) entries.Add(new TextEntry(key, text));
            catalog.SetEntries(entries);
            return catalog;
        }

        private static TextCatalog ProjectCatalog()
        {
            string[] guids = AssetDatabase.FindAssets("t:TextCatalog", new[] { DataFolder });
            Assert.AreEqual(1, guids.Length,
                "Debe haber exactamente un TextCatalog en " + DataFolder + " (crearlo con Create > Tupac Amaru > Text Catalog).");
            return AssetDatabase.LoadAssetAtPath<TextCatalog>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        // Un campo es una clave de texto si se llama ...Key o ...Keys (con o sin '_' delante), sea suelto o elemento de una lista.
        private static bool IsKeyPath(string propertyPath)
        {
            string path = ArraySuffix.Replace(propertyPath, string.Empty);
            string last = path.Substring(path.LastIndexOf('.') + 1).TrimStart('_');
            return last.EndsWith("Key", System.StringComparison.Ordinal) || last.EndsWith("Keys", System.StringComparison.Ordinal);
        }

        private static List<(string asset, string field, string key)> KeysUsedByAssets()
        {
            var used = new List<(string, string, string)>();
            foreach (string guid in AssetDatabase.FindAssets(string.Empty, new[] { DataFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                if (asset == null || asset is TextCatalog) continue;

                var serialized = new SerializedObject(asset);
                SerializedProperty property = serialized.GetIterator();
                while (property.Next(true))
                {
                    if (property.propertyType != SerializedPropertyType.String || !IsKeyPath(property.propertyPath)) continue;
                    if (string.IsNullOrEmpty(property.stringValue)) continue;
                    used.Add((path, property.propertyPath, property.stringValue));
                }
            }

            return used;
        }

        // ---------- TC-TEXT-04 ----------

        [Test]
        public void Catalogo_DelProyecto_NoTieneFilasInvalidas() // TC-TEXT-04
        {
            IReadOnlyList<string> problems = ProjectCatalog().Validate();

            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        [Test]
        public void ClavesDeLosAssets_ExistenEnElCatalogo() // TC-TEXT-04 · 04 §12
        {
            TextCatalog catalog = ProjectCatalog();
            List<(string asset, string field, string key)> used = KeysUsedByAssets();
            Assert.IsNotEmpty(used, "No se encontró ninguna clave de texto en " + DataFolder + ": el recorrido no está funcionando.");

            var missing = new List<string>();
            foreach ((string asset, string field, string key) in used)
                if (!catalog.HasKeyOrVariants(key)) missing.Add($"{asset} · {field} → '{key}'");

            Assert.IsEmpty(missing, "Claves usadas por un asset que faltan en el catálogo:\n" + string.Join("\n", missing));
        }

        // ---------- TextCatalog en memoria ----------

        [Test]
        public void Resolve_ConParametros_SustituyeDesdeElCatalogo() // TC-TEXT-02
        {
            TextCatalog catalog = InMemory(("n02", "{lider} se retira a Tinta. Volverá en {n} turnos."));

            Assert.AreEqual("Pumacahua se retira a Tinta. Volverá en 3 turnos.",
                catalog.Resolve("n02", new TextArg("lider", "Pumacahua"), new TextArg("n", 3)));
        }

        [Test]
        public void Resolve_ClaveFaltante_DevuelveElMarcador() // TC-TEXT-03
        {
            TextCatalog catalog = InMemory(("res.maiz", "Maíz"));

            Assert.AreEqual("⟦move.noPath⟧", catalog.Resolve("move.noPath"));
            Assert.IsFalse(catalog.Contains("move.noPath"));
        }

        [Test]
        public void Validate_FilasInvalidas_ReportaCadaProblema()
        {
            TextCatalog catalog = InMemory(("", "sin clave"), ("a", ""), ("b", "uno"), ("b", "dos"));

            IReadOnlyList<string> problems = catalog.Validate();

            Assert.AreEqual(3, problems.Count, string.Join("\n", problems));
            StringAssert.Contains("'a'", string.Join("\n", problems));
            StringAssert.Contains("'b'", string.Join("\n", problems));
        }

        [Test]
        public void Resolve_FilaInvalida_SeOmiteYElJuegoSigue()
        {
            TextCatalog catalog = InMemory(("a", ""), ("b", "uno"), ("b", "dos"));

            Assert.AreEqual("⟦a⟧", catalog.Resolve("a"));
            Assert.AreEqual("uno", catalog.Resolve("b"));
        }

        [Test]
        public void HasKeyOrVariants_ClaveBase_AceptaVariantes() // 04 §12.1
        {
            TextCatalog catalog = InMemory(("E-01.preparado", "a"), ("E-01.noPreparado", "b"), ("E-01a", "aviso"));

            Assert.IsTrue(catalog.HasKeyOrVariants("E-01"));
            Assert.IsTrue(catalog.HasKeyOrVariants("E-01a"));
            Assert.IsFalse(catalog.HasKeyOrVariants("E-02"));
        }
    }
}
