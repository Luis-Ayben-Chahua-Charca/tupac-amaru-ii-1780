using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;

namespace TupacAmaru.Presentation.Sandbox
{
    /// <summary>
    /// Mapa de prueba de 12 × 10 en código para ver la rejilla 3D mientras no existen el editor de mapa (US-12)
    /// ni el mapa del escenario (D-04). Reúne los tres relieves, laguna, ciudad, bosque, sendero y camino real
    /// (también sobre colinas), un zigzag de río, un codo y una confluencia de 3 aristas. Datos solo de
    /// prueba, no de balance: se retira cuando llegue D-04.
    /// </summary>
    public static class SandboxMapFactory
    {
        public const int Width = 12;
        public const int Height = 10;

        public static MapData Create()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++)
                tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };

            PaintTerrain(tiles);
            var spec = new MapSpec(Width, Height, tiles, new OffsetCoord(0, 0), new SettlementSpec[0]);
            MapData map = MapLoader.Load(spec, new ResourceRules[0]);

            PaintRoads(map.Grid);
            PaintRivers(map.Grid);
            return map;
        }

        private static ref TileSpec At(TileSpec[] tiles, int col, int row) => ref tiles[row * Width + col];

        private static void PaintTerrain(TileSpec[] tiles)
        {
            // Puna al este, con tres montañas.
            for (int row = 0; row <= 5; row++)
            for (int col = 8; col < Width; col++)
                At(tiles, col, row).Terrain = TerrainIds.Puna;
            At(tiles, 9, 1).Relief = Relief.Mountain;
            At(tiles, 10, 1).Relief = Relief.Mountain;
            At(tiles, 10, 2).Relief = Relief.Mountain;

            // Colinas en el valle, una con bosque.
            At(tiles, 5, 1).Relief = Relief.Hill;
            At(tiles, 6, 1).Relief = Relief.Hill;
            At(tiles, 6, 1).Cover = CoverType.Forest;
            At(tiles, 5, 2).Relief = Relief.Hill;

            // Pradera con dos colinas que atraviesa el sendero.
            for (int row = 5; row <= 7; row++)
            for (int col = 6; col <= 7; col++)
                At(tiles, col, row).Terrain = TerrainIds.Pradera;
            At(tiles, 6, 6).Relief = Relief.Hill;
            At(tiles, 7, 6).Relief = Relief.Hill;

            // Bosque en el valle del sur.
            At(tiles, 4, 6).Cover = CoverType.Forest;
            At(tiles, 5, 6).Cover = CoverType.Forest;
            At(tiles, 3, 7).Cover = CoverType.Forest;
            At(tiles, 4, 7).Cover = CoverType.Forest;

            // Laguna de 2 × 2 y dos casillas de ciudad.
            for (int row = 7; row <= 8; row++)
            for (int col = 9; col <= 10; col++)
                At(tiles, col, row).Terrain = TerrainIds.Laguna;
            At(tiles, 0, 9).Terrain = TerrainIds.Ciudad;
            At(tiles, 1, 9).Terrain = TerrainIds.Ciudad;
        }

        private static void PaintRoads(MapGrid grid)
        {
            for (int col = 0; col <= 7; col++)
                RoadNetwork.SetRoad(grid, Hex(col, 4), RoadLevel.RoyalRoad);

            // Sendero que baja desde el camino real y cruza las colinas de la pradera.
            RoadNetwork.SetRoad(grid, Hex(2, 5), RoadLevel.Trail);
            for (int col = 2; col <= 7; col++)
                RoadNetwork.SetRoad(grid, Hex(col, 6), RoadLevel.Trail);
        }

        private static void PaintRivers(MapGrid grid)
        {
            // Zigzag a lo largo del límite entre las filas 2 y 3: arista NW y NE de cada casilla.
            for (int col = 0; col <= 3; col++)
            {
                HexCoord tile = Hex(col, 3);
                RiverNetwork.SetEdge(grid, tile, 2, true);
                RiverNetwork.SetEdge(grid, tile, 1, true);
            }

            // Confluencia de 3 aristas en el vértice que comparten (4, 8), su vecina este y su vecina noreste.
            HexCoord confluence = Hex(4, 8);
            RiverNetwork.SetEdge(grid, confluence, 0, true);
            RiverNetwork.SetEdge(grid, confluence, 1, true);
            RiverNetwork.SetEdge(grid, confluence.Neighbor(0), 2, true);
        }

        private static HexCoord Hex(int col, int row) => new OffsetCoord(col, row).ToHex();
    }
}
