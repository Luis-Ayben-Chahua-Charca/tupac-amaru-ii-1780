using System.Collections.Generic;
using TupacAmaru.Core.Messages;

namespace TupacAmaru.Presentation.Controllers
{
    /// <summary>
    /// Lo que dibuja el HUD, ya con los textos resueltos del catálogo (US-11; 13_Wireframes §3, §4 y §7). <see cref="HudController"/> lo
    /// reconstruye cuando llega un evento; <c>HudView</c> solo lo lee y no calcula nada por fotograma.
    /// </summary>
    public sealed class HudSnapshot
    {
        public readonly struct ResourceEntry
        {
            public ResourceEntry(string label, string tooltip)
            {
                Label = label;
                Tooltip = tooltip;
            }

            /// <summary>La etiqueta corta y la cifra, p. ej. «Com —».</summary>
            public string Label { get; }

            /// <summary>El nombre completo del recurso (tooltip).</summary>
            public string Tooltip { get; }
        }

        public readonly struct MessageEntry
        {
            public MessageEntry(int turn, string text, MessageKind kind)
            {
                Turn = turn;
                Text = text;
                Kind = kind;
            }

            public int Turn { get; }

            public string Text { get; }

            public MessageKind Kind { get; }
        }

        // Z1 · barra superior
        public bool HasTurn;
        public string TurnText = string.Empty;
        public string TurnTooltip = string.Empty;
        public string DetailText = string.Empty;
        public string NextMilestoneText = string.Empty;
        public readonly List<ResourceEntry> Resources = new List<ResourceEntry>();

        // Z4 · unidad seleccionada
        public bool HasUnit;
        public string NoSelectionText = string.Empty;
        public string UnitName = string.Empty;
        public string UnitFaction = string.Empty;
        public readonly List<string> UnitLines = new List<string>();

        // Z5a · mensajes
        public string MessagesTitle = string.Empty;
        public string NoMessagesText = string.Empty;
        public int Unread;
        public readonly List<MessageEntry> Messages = new List<MessageEntry>();
    }
}
