using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.Turns
{
    /// <summary>
    /// Un hito del calendario tal como lo declaran los datos (11_TDD §4.1 y §6.2; 03_Balance §3): su id, en qué fracción de
    /// fase cae, las fracciones de sus avisos previos y las claves de texto del hito y de cada aviso. Las fracciones son
    /// <b>enteros en centésimas de fase</b> (100 = una fase completa; 2,5 → 250), como los porcentajes de camino: así
    /// <c>floor(fracción × L)</c> es exacto, sin errores de coma flotante. El Dominio no conoce ids de contenido: llegan por datos.
    /// Las claves (<see cref="TextKey"/>, <see cref="WarningTextKeys"/>) son las de 04_Guion que usa la interfaz; el Dominio solo las
    /// transporta. Cada aviso tiene su propia clave: <see cref="WarningTextKeys"/> es paralelo a <see cref="WarningPercents"/>
    /// (decisión 29-10). Los efectos de los hitos llegan con sus historias del S5.
    /// </summary>
    public sealed class CalendarEventRules
    {
        private readonly int[] _warningPercents;
        private readonly string[] _warningTextKeys;

        public string Id { get; }

        /// <summary>Fracción de fase en centésimas: 0 = T0, 100 = fin de la primera fase.</summary>
        public int PhasePercent { get; }

        /// <summary>Fracciones de fase de los avisos previos, en centésimas, en orden creciente y siempre antes del hito.</summary>
        public IReadOnlyList<int> WarningPercents => _warningPercents;

        /// <summary>Clave de texto de cada aviso, en el mismo orden y con el mismo largo que <see cref="WarningPercents"/>.</summary>
        public IReadOnlyList<string> WarningTextKeys => _warningTextKeys;

        /// <summary>Clave de texto del hito.</summary>
        public string TextKey { get; }

        public CalendarEventRules(
            string id, int phasePercent, IEnumerable<int> warningPercents, IEnumerable<string> warningTextKeys, string textKey)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("Un hito del calendario necesita un id.", nameof(id));
            if (phasePercent < 0)
                throw new ArgumentOutOfRangeException(nameof(phasePercent), $"El hito '{id}' no puede caer antes del inicio.");

            var percents = new List<int>(warningPercents ?? throw new ArgumentNullException(nameof(warningPercents)));
            var keys = new List<string>(warningTextKeys ?? throw new ArgumentNullException(nameof(warningTextKeys)));
            if (percents.Count != keys.Count)
                throw new ArgumentException(
                    $"El hito '{id}' tiene {percents.Count} fracciones de aviso y {keys.Count} claves de texto: deben ser paralelas.",
                    nameof(warningTextKeys));

            foreach (int warning in percents)
            {
                if (warning < 0 || warning >= phasePercent)
                    throw new ArgumentOutOfRangeException(nameof(warningPercents), $"Un aviso del hito '{id}' debe caer antes del hito (vale {warning}).");
            }

            // Orden creciente de fracción; cada clave viaja con su aviso (orden estable).
            var order = new int[percents.Count];
            for (int i = 0; i < order.Length; i++) order[i] = i;
            Array.Sort(order, (a, b) => percents[a] != percents[b] ? percents[a].CompareTo(percents[b]) : a.CompareTo(b));

            Id = id;
            PhasePercent = phasePercent;
            _warningPercents = new int[order.Length];
            _warningTextKeys = new string[order.Length];
            for (int i = 0; i < order.Length; i++)
            {
                _warningPercents[i] = percents[order[i]];
                _warningTextKeys[i] = keys[order[i]];
            }
            TextKey = textKey;
        }
    }
}
