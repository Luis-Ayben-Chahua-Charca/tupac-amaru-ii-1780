using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Domain.State
{
    /// <summary>Una orden de fabricación entregó su objeto al Depósito (paso 1c; #32). El trabajador ya quedó libre.</summary>
    public sealed class ItemProduced : DomainEvent
    {
        public Faction Faction { get; }

        public string ItemId { get; }

        /// <summary>Casilla del taller donde se fabricó.</summary>
        public HexCoord Building { get; }

        public UnitId Worker { get; }

        public ItemProduced(int turn, string cause, Faction faction, string itemId, HexCoord building, UnitId worker)
            : base(turn, TurnStep.Production, cause)
        {
            Faction = faction;
            ItemId = itemId;
            Building = building;
            Worker = worker;
        }
    }
}
