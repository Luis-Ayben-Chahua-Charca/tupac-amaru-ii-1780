using System;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Hecho que el Dominio devuelve por cada paso de la partida (<c>TurnStarted</c>, <c>MilestoneFired</c>,
    /// <c>OrderCompleted</c>…). La capa Core los publica en el <c>EventBus</c> y la Presentación solo escucha.
    /// Cada hecho lleva su turno y una causa legible, para explicar al jugador por qué pasó algo.
    /// El paso del turno (<c>Step</c>) se agrega con la máquina de turnos (US-08).
    /// Ver 11_Arquitectura_Tecnica_TDD §2 y §6.1.
    /// </summary>
    public abstract class DomainEvent
    {
        public int Turn { get; }

        /// <summary>Por qué ocurrió el hecho, en texto legible.</summary>
        public string Cause { get; }

        protected DomainEvent(int turn, string cause)
        {
            if (turn < 0)
                throw new ArgumentOutOfRangeException(nameof(turn), "El turno no puede ser negativo.");
            if (string.IsNullOrEmpty(cause))
                throw new ArgumentException("Un hecho del Dominio necesita una causa.", nameof(cause));
            Turn = turn;
            Cause = cause;
        }
    }
}
