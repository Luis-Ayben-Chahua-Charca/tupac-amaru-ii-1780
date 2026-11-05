using System;
using System.Collections.Generic;
using TupacAmaru.Domain.State;

namespace TupacAmaru.Domain.Turns
{
    /// <summary>
    /// Dispara los hitos y avisos del calendario de un turno (11_TDD §6.1, paso 1a). Devuelve los <see cref="MilestoneFired"/> del
    /// turno dado, en el orden de los datos (dentro de cada hito, el aviso antes que el hito), y los marca en el
    /// <see cref="CalendarState"/>: repetir el mismo turno no vuelve a disparar nada (I4, TC-TURN-07). Solo dispara lo que cae
    /// exactamente en ese turno: al saltar turnos en depuración no se recupera lo que se saltó. Los efectos de los hitos llegan con
    /// sus historias del S5.
    /// </summary>
    public sealed class MilestoneScheduler
    {
        private readonly Calendar _calendar;
        private readonly CalendarState _state;

        public MilestoneScheduler(Calendar calendar, CalendarState state)
        {
            _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            _state = state ?? throw new ArgumentNullException(nameof(state));
        }

        /// <summary>Hitos y avisos que caen en <paramref name="turn"/> y aún no se dispararon. El turno 0 es el de la preparación.</summary>
        public IReadOnlyList<MilestoneFired> Fire(int turn)
        {
            if (turn < 0) throw new ArgumentOutOfRangeException(nameof(turn), "El turno no puede ser negativo.");

            var fired = new List<MilestoneFired>();
            foreach (CalendarEventRules milestone in _calendar.Events)
            {
                int milestoneTurn = _calendar.MilestoneTurn(milestone);
                foreach (CalendarWarning warning in _calendar.Warnings(milestone))
                {
                    if (warning.Turn != turn || !_state.TryMarkWarningShown(milestone.Id, turn)) continue;
                    fired.Add(new MilestoneFired(
                        turn, $"Se acerca un hito del calendario: faltan {milestoneTurn - turn} turnos", milestone.Id, true, milestoneTurn,
                        warning.TextKey));
                }

                if (milestoneTurn != turn || !_state.TryMarkMilestoneFired(milestone.Id)) continue;
                fired.Add(new MilestoneFired(
                    turn, "Llegó el turno de un hito del calendario", milestone.Id, false, milestoneTurn, milestone.TextKey));
            }
            return fired;
        }
    }
}
