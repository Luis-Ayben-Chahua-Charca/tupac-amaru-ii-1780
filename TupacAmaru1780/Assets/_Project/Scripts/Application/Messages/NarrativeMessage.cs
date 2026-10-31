using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Text;

namespace TupacAmaru.Core.Messages
{
    /// <summary>
    /// Un mensaje del panel Z5a (13_Wireframes §3; 11_TDD §6.23): el turno, la clave del texto con sus parámetros y de qué clase es. No
    /// lleva texto: lo resuelve la vista con el catálogo, así una clave que falta se ve como <c>⟦clave⟧</c>.
    /// </summary>
    public sealed class NarrativeMessage
    {
        private static readonly TextArg[] NoArgs = new TextArg[0];

        public NarrativeMessage(int turn, string textKey, MessageKind kind, IReadOnlyList<TextArg> args = null)
        {
            if (string.IsNullOrEmpty(textKey))
                throw new ArgumentException("Un mensaje necesita la clave de su texto.", nameof(textKey));

            Turn = turn;
            TextKey = textKey;
            Kind = kind;
            Args = args ?? NoArgs;
        }

        public int Turn { get; }

        public string TextKey { get; }

        public MessageKind Kind { get; }

        /// <summary>Valores de los parámetros del texto; vacío si el texto no los necesita o aún no se conocen.</summary>
        public IReadOnlyList<TextArg> Args { get; }
    }
}
