using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Horses
{
    /// <summary>
    /// Caballo como entidad (11_TDD §6.9, #34): de qué bando es, dónde está y si está ensillado. El lugar solo lo cambia
    /// <see cref="HorseRegistry.MoveTo"/>, la única entrada, para que esté en exactamente un lugar (I17). El jinete lleva además el objeto
    /// de montura en su composición (<c>Loadout.MountId</c>), que da las estadísticas del caballo.
    /// </summary>
    public sealed class Horse
    {
        internal Horse(HorseId id, Faction side, bool saddled)
        {
            Id = id;
            Side = side;
            Saddled = saddled;
        }

        public HorseId Id { get; }

        public Faction Side { get; }

        public HorseLocation Location { get; internal set; }

        /// <summary>Casilla del Establo (<see cref="HorseLocation.InStable"/>) o donde está suelto (<see cref="HorseLocation.Loose"/>).</summary>
        public HexCoord? Tile { get; internal set; }

        /// <summary>La unidad que lo monta (<see cref="HorseLocation.Mounted"/>).</summary>
        public UnitId? Rider { get; internal set; }

        /// <summary>El arriero que lo lleva en la reata (<see cref="HorseLocation.Led"/>, #35).</summary>
        public UnitId? LeaderArriero { get; internal set; }

        /// <summary>Ensillado: para siempre (03 §7.6). Solo uno ensillado se monta.</summary>
        public bool Saddled { get; internal set; }
    }
}
