using System;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Hecho que el Dominio devuelve por cada paso de la partida (<c>TurnStarted</c>, <c>MilestoneFired</c>,
    /// <c>OrderCompleted</c>…). La capa Core los publica en el <c>EventBus</c> y la Presentación solo escucha.
    /// Cada hecho lleva su turno y una causa legible, para explicar al jugador por qué pasó algo.
    /// <see cref="Step"/> dice en qué paso del turno ocurrió el hecho; es <see cref="TurnStep.None"/> si no depende de un
    /// paso (decisión 29-10): los hechos de órdenes y de visión siguen así, y solo los del propio pipeline lo llevan.
    /// Ver 11_Arquitectura_Tecnica_TDD §2 y §6.1.
    /// </summary>
    public abstract class DomainEvent
    {
        public int Turn { get; }

        /// <summary>Por qué ocurrió el hecho, en texto legible.</summary>
        public string Cause { get; }

        /// <summary>Paso del turno en que ocurrió; <see cref="TurnStep.None"/> si no depende de un paso.</summary>
        public TurnStep Step { get; }

        protected DomainEvent(int turn, string cause) : this(turn, TurnStep.None, cause)
        {
        }

        protected DomainEvent(int turn, TurnStep step, string cause)
        {
            if (!Enum.IsDefined(typeof(TurnStep), step))
                throw new ArgumentOutOfRangeException(nameof(step), "El paso del turno no es válido.");
            if (turn < 0)
                throw new ArgumentOutOfRangeException(nameof(turn), "El turno no puede ser negativo.");
            if (string.IsNullOrEmpty(cause))
                throw new ArgumentException("Un hecho del Dominio necesita una causa.", nameof(cause));
            Turn = turn;
            Cause = cause;
            Step = step;
        }
    }
}
