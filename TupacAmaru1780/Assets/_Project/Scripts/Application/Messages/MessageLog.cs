using System;
using System.Collections.Generic;
using TupacAmaru.Core.Events;
using TupacAmaru.Domain.State;

namespace TupacAmaru.Core.Messages
{
    /// <summary>
    /// Registro de mensajes del panel Z5a (US-11; 11_TDD §6.23): escucha <see cref="MilestoneFired"/> en el <see cref="EventBus"/> y guarda
    /// un <see cref="NarrativeMessage"/> por aviso o hito, del más reciente al más antiguo, con el número de no leídos (el punto del icono
    /// de pergamino). Sin tope en el MVP. Es estado de la interfaz, no de <c>GameState</c>: no se guarda con la partida. Un hito sin clave
    /// de texto no genera mensaje (no hay nada que mostrar). C# puro.
    /// </summary>
    public sealed class MessageLog : IDisposable
    {
        private readonly List<NarrativeMessage> _messages = new List<NarrativeMessage>();
        private readonly IDisposable _subscription;

        public MessageLog(EventBus bus)
        {
            if (bus == null) throw new ArgumentNullException(nameof(bus));
            _subscription = bus.Subscribe<MilestoneFired>(OnMilestoneFired);
        }

        /// <summary>El registro cambió: llegó un mensaje o se marcaron como leídos.</summary>
        public event Action Changed;

        /// <summary>Los mensajes, del más reciente al más antiguo.</summary>
        public IReadOnlyList<NarrativeMessage> Messages => _messages;

        public int UnreadCount { get; private set; }

        public bool HasUnread => UnreadCount > 0;

        /// <summary>Agrega un mensaje (queda el primero y sin leer). Los hitos entran solos; esto es para los futuros <c>Info</c>.</summary>
        public void Add(NarrativeMessage message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            _messages.Insert(0, message);
            UnreadCount++;
            Changed?.Invoke();
        }

        /// <summary>El jugador abrió el panel: ya no hay mensajes sin leer.</summary>
        public void MarkAllRead()
        {
            if (UnreadCount == 0) return;

            UnreadCount = 0;
            Changed?.Invoke();
        }

        public void Dispose() => _subscription.Dispose();

        private void OnMilestoneFired(MilestoneFired fired)
        {
            if (string.IsNullOrEmpty(fired.TextKey)) return;
            Add(new NarrativeMessage(fired.Turn, fired.TextKey, fired.IsWarning ? MessageKind.Warning : MessageKind.Milestone));
        }
    }
}
