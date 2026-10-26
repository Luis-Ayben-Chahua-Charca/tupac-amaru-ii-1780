using System;
using TupacAmaru.Core.Events;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.State;

namespace TupacAmaru.Core.Commands
{
    /// <summary>
    /// Ejecuta una orden con el Dominio y publica en el <see cref="EventBus"/> los hechos que devuelve: el Dominio no publica,
    /// la capa Core sí (11_TDD §3.3). Es la puerta por la que el panel (US-30), el clic derecho y la IA mandan órdenes.
    /// C# puro (sin UnityEngine). Una orden rechazada no publica nada.
    /// </summary>
    public sealed class CommandRunner
    {
        private readonly CommandExecutor _executor;
        private readonly EventBus _bus;

        public CommandRunner(CommandExecutor executor, EventBus bus)
        {
            _executor = executor ?? throw new ArgumentNullException(nameof(executor));
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
        }

        public CommandResult Run(ICommand command, int turn)
        {
            CommandResult result = _executor.Execute(command, turn);
            foreach (DomainEvent domainEvent in result.Events) _bus.Publish(domainEvent);
            return result;
        }
    }
}
