using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.Turns
{
    /// <summary>
    /// El calendario de la partida (11_TDD §6.2): convierte las fracciones de fase de los hitos y de sus avisos en turnos con
    /// <c>floor(fracción × L)</c>, siempre <c>floor</c> (03_Balance §3, decisión 29-10). Al cambiar L los hitos se mueven solos. La
    /// partida empieza en T1; el hito T0 (la intimación) se dispara antes, en <c>StartGame</c>. No guarda estado: lo que ya se disparó
    /// vive en <see cref="CalendarState"/>.
    /// </summary>
    public sealed class Calendar
    {
        private readonly CalendarRules _rules;

        public Calendar(CalendarRules rules)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        }

        public int TurnsPerPhase => _rules.TurnsPerPhase;

        public int PhaseCount => _rules.PhaseCount;

        /// <summary>Último turno de la partida.</summary>
        public int EndTurn => _rules.EndTurn;

        public IReadOnlyList<CalendarEventRules> Events => _rules.Events;

        /// <summary>Turno de un hito: <c>floor(fracción × L)</c>.</summary>
        public int MilestoneTurn(CalendarEventRules milestone)
        {
            if (milestone == null) throw new ArgumentNullException(nameof(milestone));
            return TurnOf(milestone.PhasePercent);
        }

        /// <summary>
        /// Turnos de los avisos del hito, en orden creciente. Con L pequeño el <c>floor</c> puede juntar dos avisos en el mismo turno o
        /// llevar uno a T0 o al turno del propio hito: se descartan los repetidos y los que no caen antes del hito y después del inicio.
        /// </summary>
        public IReadOnlyList<int> WarningTurns(CalendarEventRules milestone)
        {
            if (milestone == null) throw new ArgumentNullException(nameof(milestone));

            int milestoneTurn = MilestoneTurn(milestone);
            var turns = new List<int>();
            foreach (int percent in milestone.WarningPercents)
            {
                int turn = TurnOf(percent);
                if (turn < 1 || turn >= milestoneTurn || turns.Contains(turn)) continue;
                turns.Add(turn);
            }
            return turns;
        }

        private int TurnOf(int percent) => (int)((long)percent * _rules.TurnsPerPhase / 100);
    }
}
