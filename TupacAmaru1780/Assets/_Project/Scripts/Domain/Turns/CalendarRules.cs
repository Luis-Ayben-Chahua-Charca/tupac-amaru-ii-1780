using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.Turns
{
    /// <summary>
    /// Reglas del calendario (11_TDD §6.2; 03_Balance §3): turnos por fase (L), número de fases y los hitos. El último turno es
    /// <c>EndTurn = fases × L</c> (60 con L = 20 y tres fases). El orden de los hitos es el de los datos y se conserva: es el
    /// orden en que se disparan dentro de un mismo turno. Los valores salen de <c>GameBalanceConfig</c> y de los hitos de datos.
    /// </summary>
    public sealed class CalendarRules
    {
        private readonly List<CalendarEventRules> _events = new List<CalendarEventRules>();

        /// <summary>Turnos por fase (L).</summary>
        public int TurnsPerPhase { get; }

        public int PhaseCount { get; }

        /// <summary>Último turno de la partida.</summary>
        public int EndTurn => TurnsPerPhase * PhaseCount;

        public IReadOnlyList<CalendarEventRules> Events => _events;

        public CalendarRules(int turnsPerPhase, int phaseCount, IEnumerable<CalendarEventRules> events)
        {
            if (turnsPerPhase < 1)
                throw new ArgumentOutOfRangeException(nameof(turnsPerPhase), "Una fase dura al menos un turno.");
            if (phaseCount < 1)
                throw new ArgumentOutOfRangeException(nameof(phaseCount), "La partida tiene al menos una fase.");

            TurnsPerPhase = turnsPerPhase;
            PhaseCount = phaseCount;

            var ids = new HashSet<string>();
            foreach (CalendarEventRules rules in events ?? throw new ArgumentNullException(nameof(events)))
            {
                if (rules == null) throw new ArgumentException("Hay un hito nulo en el calendario.", nameof(events));
                if (!ids.Add(rules.Id))
                    throw new ArgumentException($"El hito '{rules.Id}' está repetido en el calendario.", nameof(events));
                if (rules.PhasePercent > phaseCount * 100)
                    throw new ArgumentOutOfRangeException(nameof(events), $"El hito '{rules.Id}' cae después del fin del calendario.");
                _events.Add(rules);
            }
        }
    }
}
