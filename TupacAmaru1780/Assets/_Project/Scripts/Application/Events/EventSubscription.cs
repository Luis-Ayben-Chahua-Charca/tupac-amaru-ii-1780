using System;

namespace TupacAmaru.Core.Events
{
    /// <summary>
    /// Suscripción de un manejador a un tipo de evento. Se devuelve como <see cref="IDisposable"/>:
    /// al liberarla (una o varias veces) el manejador deja de recibir eventos.
    /// </summary>
    internal sealed class EventSubscription : IDisposable
    {
        private readonly EventBus _bus;

        public Type EventType { get; }
        public Action<Domain.State.DomainEvent> Handler { get; }

        /// <summary>Falso una vez dada de baja; la entrega en curso la salta.</summary>
        public bool IsActive { get; private set; } = true;

        public EventSubscription(EventBus bus, Type eventType, Action<Domain.State.DomainEvent> handler)
        {
            _bus = bus;
            EventType = eventType;
            Handler = handler;
        }

        public void Dispose()
        {
            if (!IsActive) return;
            IsActive = false;
            _bus.Remove(this);
        }
    }
}
