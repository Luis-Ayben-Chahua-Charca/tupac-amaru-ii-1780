using System;

namespace TupacAmaru.Core.Events
{
    /// <summary>
    /// Registro de un evento publicado, entregado al sumidero de log del <see cref="EventBus"/>.
    /// Core no lo formatea: la Presentación lo pasa a <c>Debug.Log</c> y las pruebas lo guardan en una lista.
    /// El paso del turno (<c>Step</c>) se agrega con la máquina de turnos (US-08).
    /// Ver 11_Arquitectura_Tecnica_TDD §13.
    /// </summary>
    public sealed class EventLogEntry
    {
        public int Turn { get; }
        public string EventName { get; }
        public string Cause { get; }

        public EventLogEntry(int turn, string eventName, string cause)
        {
            if (string.IsNullOrEmpty(eventName))
                throw new ArgumentException("El registro necesita el nombre del evento.", nameof(eventName));
            Turn = turn;
            EventName = eventName;
            Cause = cause;
        }

        public override string ToString() => $"T{Turn} {EventName}: {Cause}";
    }
}
