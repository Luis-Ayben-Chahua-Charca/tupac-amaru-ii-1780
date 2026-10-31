using System.Collections.Generic;
using TupacAmaru.Domain.Text;
using UnityEngine;

namespace TupacAmaru.Data.Narrative
{
    /// <summary>
    /// Catálogo de textos del jugador por clave, como ScriptableObject (#138; 11_TDD §6.18; 04_Guion §12). Es el único lugar donde el
    /// juego busca texto: el resto del código solo transporta claves. El contenido se copia a mano desde 04_Guion, que sigue siendo la
    /// fuente de autor. Una clave que falta se ve como <c>⟦clave⟧</c>, también en la build. La resolución la hace <see cref="TextTable"/>
    /// (Dominio); aquí una fila inválida (clave vacía, repetida o sin texto) no rompe el juego —se omite y se ve el marcador— y
    /// <see cref="Validate"/> la reporta para que la prueba de claves falle.
    /// </summary>
    [CreateAssetMenu(fileName = "TextCatalog", menuName = "Tupac Amaru/Text Catalog")]
    public sealed class TextCatalog : ScriptableObject, ITextProvider
    {
        [Tooltip("Filas {clave, texto} copiadas de 04_Guion §12 (y de §4 y §6 para hitos y tooltips).")]
        [SerializeField] private List<TextEntry> _entries = new List<TextEntry>();

        private TextTable _table;

        public IReadOnlyList<TextEntry> Entries => _entries;

        public bool Contains(string key) => Table.Contains(key);

        /// <summary>La clave existe o tiene variantes <c>clave.variante</c> (04_Guion §12.1).</summary>
        public bool HasKeyOrVariants(string key) => Table.HasKeyOrVariants(key);

        public string Resolve(string key, params TextArg[] args) => Table.Resolve(key, args);

        /// <summary>Problemas de las filas, uno por línea y en español; vacío si el catálogo está bien.</summary>
        public IReadOnlyList<string> Validate()
        {
            var problems = new List<string>();
            var seen = new HashSet<string>();
            for (int i = 0; i < _entries.Count; i++)
            {
                TextEntry entry = _entries[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.Key))
                {
                    problems.Add($"{name}: la fila {i} no tiene clave.");
                    continue;
                }

                if (string.IsNullOrEmpty(entry.Text)) problems.Add($"{name}: la clave '{entry.Key}' (fila {i}) no tiene texto.");
                if (!seen.Add(entry.Key)) problems.Add($"{name}: la clave '{entry.Key}' (fila {i}) está repetida.");
            }

            return problems;
        }

        private TextTable Table => _table ?? (_table = BuildTable());

        // Tolerante: omite las filas inválidas (la primera de una clave repetida gana) para que el juego siga y muestre ⟦clave⟧.
        private TextTable BuildTable()
        {
            var valid = new List<KeyValuePair<string, string>>(_entries.Count);
            var seen = new HashSet<string>();
            foreach (TextEntry entry in _entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.Key) || string.IsNullOrEmpty(entry.Text)) continue;
                if (seen.Add(entry.Key)) valid.Add(new KeyValuePair<string, string>(entry.Key, entry.Text));
            }

            return new TextTable(valid);
        }

        private void OnEnable() => _table = null;

        private void OnValidate() => _table = null;

#if UNITY_EDITOR
        /// <summary>Solo para pruebas del editor: reemplaza las filas y descarta la tabla en memoria.</summary>
        public void SetEntries(IEnumerable<TextEntry> entries)
        {
            _entries = new List<TextEntry>(entries);
            _table = null;
        }
#endif
    }
}
