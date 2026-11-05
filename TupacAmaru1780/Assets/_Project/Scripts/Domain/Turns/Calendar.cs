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
        /// Turnos de los avisos del hito, en orden creciente (ver <see cref="Warnings"/>). Con L pequeño el <c>floor</c> puede juntar dos
        /// avisos en el mismo turno o llevar uno a T0 o al turno del propio hito: se descartan.
        /// </summary>
        public IReadOnlyList<int> WarningTurns(CalendarEventRules milestone)
        {
            var turns = new List<int>();
            foreach (CalendarWarning warning in Warnings(milestone)) turns.Add(warning.Turn);
            return turns;
        }

        /// <summary>
        /// Los avisos del hito ya resueltos: turno y clave de texto, en orden creciente. Cada clave viaja con su aviso aunque el
        /// <c>floor</c> descarte otro (decisión 29-10). Descarta los repetidos y los que no caen antes del hito y después del inicio.
        /// </summary>
        public IReadOnlyList<CalendarWarning> Warnings(CalendarEventRules milestone)
        {
            if (milestone == null) throw new ArgumentNullException(nameof(milestone));

            int milestoneTurn = MilestoneTurn(milestone);
            var warnings = new List<CalendarWarning>();
            for (int i = 0; i < milestone.WarningPercents.Count; i++)
            {
                int turn = TurnOf(milestone.WarningPercents[i]);
                if (turn < 1 || turn >= milestoneTurn || warnings.Exists(w => w.Turn == turn)) continue;
                warnings.Add(new CalendarWarning(turn, milestone.WarningTextKeys[i]));
            }
            return warnings;
        }

        /// <summary>
        /// Fase de un turno (decisión 31-10): <c>min(t ÷ L, fases − 1) + 1</c> con división entera. Con L = 20: T0–T19 → 1, T20–T39 → 2 y
        /// T40–T60 → 3 (T60 queda en la fase 3).
        /// </summary>
        public int PhaseOf(int turn)
        {
            if (turn < 0) throw new ArgumentOutOfRangeException(nameof(turn), "El turno no puede ser negativo.");
            return Math.Min(turn / _rules.TurnsPerPhase, _rules.PhaseCount - 1) + 1;
        }

        /// <summary>
        /// El próximo hito: el de menor turno estrictamente posterior a <paramref name="turn"/> (13_Wireframes §7: «Próximo hito: T20»).
        /// Falso si ya no quedan hitos. Los avisos no cuentan como hito.
        /// </summary>
        public bool TryGetNextMilestone(int turn, out CalendarEventRules milestone, out int milestoneTurn)
        {
            milestone = null;
            milestoneTurn = 0;
            foreach (CalendarEventRules candidate in _rules.Events)
            {
                int candidateTurn = MilestoneTurn(candidate);
                if (candidateTurn <= turn || (milestone != null && candidateTurn >= milestoneTurn)) continue;

                milestone = candidate;
                milestoneTurn = candidateTurn;
            }
            return milestone != null;
        }

        private int TurnOf(int percent) => (int)((long)percent * _rules.TurnsPerPhase / 100);
    }
}
