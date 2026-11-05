using System;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Qué estado de niebla le toca a cada arista con río (US-06, decisión 29-10; 07 §5.4): una arista es de dos casillas, así que
    /// toma el estado más conocido de las dos (Visible &gt; Explorado &gt; No explorado). Así el río no queda iluminado en medio de una
    /// zona oscura ni se apaga junto a una casilla que se ve. Lógica pura, sin <c>UnityEngine</c>: la prueba <c>dotnet</c>.
    /// </summary>
    public static class RiverFog
    {
        /// <summary>El más conocido de dos estados: Visible &gt; Explorado &gt; No explorado.</summary>
        public static VisibilityState MostKnown(VisibilityState a, VisibilityState b) => (VisibilityState)Math.Max((int)a, (int)b);

        /// <summary>Estado de la arista de <paramref name="coord"/> hacia <paramref name="direction"/>; una vecina fuera del mapa cuenta como no explorada.</summary>
        public static VisibilityState EdgeState(VisibilityMap map, HexCoord coord, int direction)
        {
            if (map == null) throw new ArgumentNullException(nameof(map));
            return MostKnown(map.StateOf(coord), map.StateOf(coord.Neighbor(direction)));
        }

        /// <summary>
        /// La casilla que dibuja la arista de <paramref name="coord"/> hacia <paramref name="direction"/> y su dirección propia (E, NE o NW):
        /// las tres primeras aristas son suyas; las otras tres las dibuja la vecina por el lado contrario (<see cref="RiverLayout"/>).
        /// </summary>
        public static void OwnedEdge(HexCoord coord, int direction, out HexCoord owner, out int ownerDirection)
        {
            if (direction < 0 || direction >= HexDirections.Count)
                throw new ArgumentOutOfRangeException(nameof(direction), "La dirección debe estar entre 0 y 5.");

            if (RiverLayout.IsOwned(direction))
            {
                owner = coord;
                ownerDirection = direction;
                return;
            }
            owner = coord.Neighbor(direction);
            ownerDirection = direction - RiverLayout.OwnedDirections;
        }
    }
}
