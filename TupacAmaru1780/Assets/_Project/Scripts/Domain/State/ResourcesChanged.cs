using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// La reserva general de un bando cambió (decisión 05-11, #10). Lo publica quien gasta o gana recursos (la reserva inicial, y
    /// después #9, #30 y #32) y el HUD lo escucha para volver a leer las cifras de Z1; nada calcula por fotograma. No lleva las
    /// cantidades: quien escucha consulta la reserva del bando.
    /// </summary>
    public sealed class ResourcesChanged : DomainEvent
    {
        /// <summary>Bando cuya reserva cambió.</summary>
        public Faction Faction { get; }

        public ResourcesChanged(int turn, string cause, Faction faction) : base(turn, cause)
        {
            Faction = faction;
        }
    }
}
