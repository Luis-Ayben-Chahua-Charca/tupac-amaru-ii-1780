using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Una o más capas de una casilla cambiaron (terreno, relieve, cobertura, recurso, camino, río o
    /// edificio). Sustituye a <c>RoadChanged</c>. Lo publican el editor de mapa (US-12) y los sistemas que
    /// modifican la casilla; las vistas (<c>TileView</c>, <c>RoadView</c>, <c>RiverView</c>) lo escuchan.
    /// Si cambia el camino o el río, la vista también redibuja las 6 vecinas, porque dependen de ellas.
    /// Ver 11_Arquitectura_Tecnica_TDD §6.20.
    /// </summary>
    public sealed class TileChanged : DomainEvent
    {
        public HexCoord Coord { get; }

        /// <summary>Capas que cambiaron; nunca <see cref="TileLayers.None"/>.</summary>
        public TileLayers Layers { get; }

        public TileChanged(int turn, string cause, HexCoord coord, TileLayers layers)
            : base(turn, cause)
        {
            if (layers == TileLayers.None)
                throw new ArgumentException("Un cambio de casilla necesita al menos una capa.", nameof(layers));
            Coord = coord;
            Layers = layers;
        }

        public bool Affects(TileLayers layers) => (Layers & layers) != TileLayers.None;
    }
}
