namespace TupacAmaru.Domain.Actions
{
    /// <summary>Qué es una casilla del panel de órdenes (01_GDD §18.7, 13_Wireframes §6).</summary>
    public enum CommandSlotKind
    {
        /// <summary>Casilla fija de una acción de toda unidad o condicionada.</summary>
        Action,

        /// <summary>Casilla libre: reservada para una acción común futura; se muestra vacía.</summary>
        Free,

        /// <summary>Reservada y oculta (Patrullar, Construir): no se dibuja y su atajo no hace nada.</summary>
        Reserved,

        /// <summary>Habilidad de líder: solo los líderes la tienen.</summary>
        Leader
    }

    /// <summary>
    /// Una casilla fija del panel: su número, el atajo de teclado y la acción que la ocupa (<c>null</c> mientras la historia de esa
    /// acción no la registre: la casilla queda vacía en su posición).
    /// </summary>
    public sealed class CommandSlot
    {
        public CommandSlot(int number, string shortcut, string label, CommandSlotKind kind, UnitActionId? action = null)
        {
            Number = number;
            Shortcut = shortcut;
            Label = label;
            Kind = kind;
            Action = action;
        }

        /// <summary>Posición fija: 1–12 en la cuadrícula (fila por fila) y 13–15 para las de líder (L1–L3).</summary>
        public int Number { get; }

        /// <summary>
        /// Nombre de la tecla física tal como lo escribe el Input System (<c>1</c>, <c>minus</c>, <c>equals</c>, <c>f1</c>…). La capa de
        /// presentación lo convierte en la ruta <c>&lt;Keyboard&gt;/…</c> de un <c>InputAction</c>; el Dominio no usa <c>KeyCode</c>.
        /// </summary>
        public string Shortcut { get; }

        /// <summary>La tecla como se muestra al jugador (<c>-</c>, <c>=</c>, <c>F1</c>…); no es un texto del catálogo.</summary>
        public string Label { get; }

        public CommandSlotKind Kind { get; }

        /// <summary>La acción asignada a la casilla; <c>null</c> si todavía no hay ninguna.</summary>
        public UnitActionId? Action { get; }

        /// <summary>La casilla responde a su atajo cuando es de acción o de líder y tiene acción.</summary>
        public bool Responds => (Kind == CommandSlotKind.Action || Kind == CommandSlotKind.Leader) && Action.HasValue;
    }
}
