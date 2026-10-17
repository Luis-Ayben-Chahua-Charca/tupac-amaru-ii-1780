using System;

namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Escribe los ríos en aristas de forma simétrica: enciende o apaga el bit en ambas casillas.
    /// La validación de colocación (<c>allowsRiver</c>, lagunas) es de <c>MapValidator</c> y del editor.
    /// Ver 11_Arquitectura_Tecnica_TDD §5.2.
    /// </summary>
    public static class RiverNetwork
    {
        public static void SetEdge(MapGrid grid, HexCoord coord, int direction, bool hasRiver)
        {
            Tile tile = grid.Get(coord);
            if (!grid.TryGet(coord.Neighbor(direction), out Tile neighbor))
                throw new ArgumentException(
                    $"La arista {direction} de {coord} no tiene casilla vecina dentro del mapa.", nameof(direction));

            tile.RiverMask = tile.RiverMask.With(direction, hasRiver);
            neighbor.RiverMask = neighbor.RiverMask.With(HexDirections.Opposite(direction), hasRiver);
        }
    }
}
