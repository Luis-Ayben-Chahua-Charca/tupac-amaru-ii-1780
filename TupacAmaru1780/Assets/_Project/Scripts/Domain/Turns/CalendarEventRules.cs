using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.Turns
{
    /// <summary>
    /// Un hito del calendario tal como lo declaran los datos (11_TDD §4.1 y §6.2; 03_Balance §3): su id, en qué fracción de
    /// fase cae y las fracciones de sus avisos previos. Las fracciones son <b>enteros en centésimas de fase</b> (100 = una fase
    /// completa; 2,5 → 250), como los porcentajes de camino: así <c>floor(fracción × L)</c> es exacto, sin errores de coma flotante.
    /// El Dominio no conoce ids de contenido: llegan por datos. <see cref="TextKey"/> es la clave del texto de 04_Guion que usa la
    /// interfaz; el Dominio solo la transporta. Los efectos de los hitos llegan con sus historias del S5.
    /// </summary>
    public sealed class CalendarEventRules
    {
        private readonly int[] _warningPercents;

        public string Id { get; }

        /// <summary>Fracción de fase en centésimas: 0 = T0, 100 = fin de la primera fase.</summary>
        public int PhasePercent { get; }

        /// <summary>Fracciones de fase de los avisos previos, en centésimas, en orden creciente y siempre antes del hito.</summary>
        public IReadOnlyList<int> WarningPercents => _warningPercents;

        public string TextKey { get; }

        public CalendarEventRules(string id, int phasePercent, IEnumerable<int> warningPercents, string textKey)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("Un hito del calendario necesita un id.", nameof(id));
            if (phasePercent < 0)
                throw new ArgumentOutOfRangeException(nameof(phasePercent), $"El hito '{id}' no puede caer antes del inicio.");

            var warnings = new List<int>(warningPercents ?? throw new ArgumentNullException(nameof(warningPercents)));
            foreach (int warning in warnings)
            {
                if (warning < 0 || warning >= phasePercent)
                    throw new ArgumentOutOfRangeException(nameof(warningPercents), $"Un aviso del hito '{id}' debe caer antes del hito (vale {warning}).");
            }
            warnings.Sort();

            Id = id;
            PhasePercent = phasePercent;
            _warningPercents = warnings.ToArray();
            TextKey = textKey;
        }
    }
}
