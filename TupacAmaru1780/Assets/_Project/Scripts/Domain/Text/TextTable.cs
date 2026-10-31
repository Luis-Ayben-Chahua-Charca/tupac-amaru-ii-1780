using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.Text
{
    /// <summary>
    /// Tabla clave → texto en memoria, la parte sin Unity del catálogo (11_TDD §6.18). Las claves distinguen mayúsculas (<c>E-01a</c> no es
    /// <c>E-01A</c>). Construirla con una clave vacía, repetida o sin texto lanza una excepción que nombra la clave: son errores de
    /// copia a mano que no deben llegar a la partida.
    /// </summary>
    public sealed class TextTable : ITextProvider
    {
        private readonly Dictionary<string, string> _texts = new Dictionary<string, string>(StringComparer.Ordinal);

        public TextTable(IEnumerable<KeyValuePair<string, string>> entries)
        {
            if (entries == null) throw new ArgumentNullException(nameof(entries));

            foreach (KeyValuePair<string, string> entry in entries)
            {
                if (string.IsNullOrWhiteSpace(entry.Key))
                    throw new ArgumentException("Hay una entrada del catálogo de textos sin clave.", nameof(entries));
                if (string.IsNullOrEmpty(entry.Value))
                    throw new ArgumentException($"La clave '{entry.Key}' del catálogo de textos no tiene texto.", nameof(entries));
                if (_texts.ContainsKey(entry.Key))
                    throw new ArgumentException($"La clave '{entry.Key}' está repetida en el catálogo de textos.", nameof(entries));

                _texts.Add(entry.Key, entry.Value);
            }
        }

        public int Count => _texts.Count;

        public IEnumerable<string> Keys => _texts.Keys;

        public bool Contains(string key) => !string.IsNullOrEmpty(key) && _texts.ContainsKey(key);

        /// <summary>
        /// La clave existe, o existe alguna variante suya <c>clave.variante</c> (04_Guion §12.1: el asset guarda la clave base y quien
        /// muestra el texto elige la variante). <c>E-01a</c> no es variante de <c>E-01</c>: la variante lleva un punto.
        /// </summary>
        public bool HasKeyOrVariants(string key)
        {
            if (string.IsNullOrEmpty(key)) return false;
            if (_texts.ContainsKey(key)) return true;

            string prefix = key + ".";
            foreach (string existing in _texts.Keys)
                if (existing.StartsWith(prefix, StringComparison.Ordinal)) return true;
            return false;
        }

        public string Resolve(string key, params TextArg[] args)
        {
            if (!string.IsNullOrEmpty(key) && _texts.TryGetValue(key, out string template))
                return TextTemplate.Format(template, args);

            return TextTemplate.Missing(key ?? string.Empty);
        }
    }
}
