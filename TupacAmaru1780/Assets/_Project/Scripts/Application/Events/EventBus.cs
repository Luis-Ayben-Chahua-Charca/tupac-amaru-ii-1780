using System;
using System.Collections.Generic;
using TupacAmaru.Domain.State;

namespace TupacAmaru.Core.Events
{
    /// <summary>
    /// Bus de eventos tipado: Core publica los <see cref="DomainEvent"/> que devuelve el Dominio y la
    /// Presentación se suscribe. C# puro (sin UnityEngine): el log de desarrollo se inyecta.
    /// Ver 11_Arquitectura_Tecnica_TDD §3.3 y §13.
    /// <para>
    /// Reglas: se entrega por tipo exacto del evento, en orden de suscripción; se usa desde un solo hilo.
    /// La lista de suscriptores se copia al suscribir o dar de baja, así <see cref="Publish"/> no asigna
    /// memoria. Una baja durante la entrega salta al suscriptor aún no atendido; una alta nueva recibe
    /// desde el siguiente evento. Un <c>Publish</c> dentro de un manejador se entrega en el acto.
    /// La excepción de un manejador se propaga al que publica.
    /// </para>
    /// </summary>
    public sealed class EventBus
    {
        private readonly Dictionary<Type, EventSubscription[]> _subscriptions =
            new Dictionary<Type, EventSubscription[]>();

        /// <summary>Sumidero del log de desarrollo; <c>null</c> = inactivo.</summary>
        public Action<EventLogEntry> LogSink { get; set; }

        public EventBus(Action<EventLogEntry> logSink = null)
        {
            LogSink = logSink;
        }

        /// <summary>Recibe los eventos de tipo exacto <typeparamref name="T"/>. Liberar el resultado da de baja.</summary>
        public IDisposable Subscribe<T>(Action<T> handler) where T : DomainEvent
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler), "El manejador no puede ser nulo.");

            var subscription = new EventSubscription(this, typeof(T), e => handler((T)e));
            _subscriptions.TryGetValue(subscription.EventType, out EventSubscription[] current);
            int length = current == null ? 0 : current.Length;
            var updated = new EventSubscription[length + 1];
            if (length > 0) Array.Copy(current, updated, length);
            updated[length] = subscription;
            _subscriptions[subscription.EventType] = updated;
            return subscription;
        }

        /// <summary>Entrega el evento a los suscriptores de su tipo; antes lo registra si hay sumidero de log.</summary>
        public void Publish(DomainEvent domainEvent)
        {
            if (domainEvent == null) throw new ArgumentNullException(nameof(domainEvent), "El evento no puede ser nulo.");

            Type type = domainEvent.GetType();
            LogSink?.Invoke(new EventLogEntry(domainEvent.Turn, type.Name, domainEvent.Cause));

            if (!_subscriptions.TryGetValue(type, out EventSubscription[] snapshot)) return;
            for (int i = 0; i < snapshot.Length; i++)
            {
                if (snapshot[i].IsActive) snapshot[i].Handler(domainEvent);
            }
        }

        internal void Remove(EventSubscription subscription)
        {
            if (!_subscriptions.TryGetValue(subscription.EventType, out EventSubscription[] current)) return;
            int index = Array.IndexOf(current, subscription);
            if (index < 0) return;

            if (current.Length == 1)
            {
                _subscriptions.Remove(subscription.EventType);
                return;
            }
            var updated = new EventSubscription[current.Length - 1];
            Array.Copy(current, 0, updated, 0, index);
            Array.Copy(current, index + 1, updated, index, current.Length - index - 1);
            _subscriptions[subscription.EventType] = updated;
        }
    }
}
