namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Mantiene el nivel y la <see cref="RoadMask"/> de los caminos. Lo usan el editor y el juego.
    /// Ver 11_Arquitectura_Tecnica_TDD §5.3.
    /// </summary>
    public static class RoadNetwork
    {
        /// <summary>Cambia el nivel del camino de una casilla y recalcula la casilla y sus 6 vecinas.</summary>
        public static void SetRoad(MapGrid grid, HexCoord coord, RoadLevel level)
        {
            grid.Get(coord).Road = level;
            Recompute(grid, coord);
        }

        /// <summary>Recalcula la máscara de todas las casillas (al cargar un mapa).</summary>
        public static void RecomputeAll(MapGrid grid)
        {
            for (int i = 0; i < grid.Count; i++)
                RecomputeTile(grid, grid.Tiles[i]);
        }

        /// <summary>Recalcula la máscara de la casilla y la de sus 6 vecinas dentro del mapa.</summary>
        public static void Recompute(MapGrid grid, HexCoord coord)
        {
            RecomputeTile(grid, grid.Get(coord));
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                if (grid.TryGet(coord.Neighbor(direction), out Tile neighbor))
                    RecomputeTile(grid, neighbor);
            }
        }

        private static void RecomputeTile(MapGrid grid, Tile tile)
        {
            RoadMask mask = RoadMask.None;
            if (tile.Road != RoadLevel.None)
            {
                for (int direction = 0; direction < HexDirections.Count; direction++)
                {
                    bool linked = grid.TryGet(tile.Coord.Neighbor(direction), out Tile neighbor)
                                  && neighbor.Road != RoadLevel.None;
                    mask = mask.With(direction, linked);
                }
            }
            tile.RoadMask = mask;
        }
    }
}
