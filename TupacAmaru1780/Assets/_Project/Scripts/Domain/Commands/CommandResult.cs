using System.Collections.Generic;
using TupacAmaru.Domain.State;

namespace TupacAmaru.Domain.Commands
{
    /// <summary>
    /// Resultado de ejecutar una orden: si se aplicó, la razón del rechazo si no, y los hechos que produjo, para que la capa
    /// Core los publique en el <c>EventBus</c> (el Dominio no publica). Un rechazo no cambia nada y no trae eventos.
    /// </summary>
    public sealed class CommandResult
    {
        private static readonly DomainEvent[] NoEvents = new DomainEvent[0];

        public bool IsValid { get; }

        /// <summary>Clave de la razón del rechazo; <c>null</c> si la orden se aplicó.</summary>
        public string ReasonKey { get; }

        public IReadOnlyList<DomainEvent> Events { get; }

        private CommandResult(bool isValid, string reasonKey, IReadOnlyList<DomainEvent> events)
        {
            IsValid = isValid;
            ReasonKey = reasonKey;
            Events = events;
        }

        public static CommandResult Applied(params DomainEvent[] events) => new CommandResult(true, null, events);

        public static CommandResult Rejected(string reasonKey) => new CommandResult(false, reasonKey, NoEvents);
    }
}
