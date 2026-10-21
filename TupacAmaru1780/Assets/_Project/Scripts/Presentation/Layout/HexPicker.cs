using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Picking por rayo contra la altura de la cima de cada casilla, sin física ni colliders
    /// (11_TDD §6.20). Se cruza el rayo con el plano de cada altura de relieve, de la más alta a la más
    /// baja; se acepta la primera casilla cuya cima llega al menos a la altura de ese plano. Si es igual,
    /// el rayo tocó su cima; si es mayor, entró por su pared lateral.
    /// </summary>
    public sealed class HexPicker : IHexPicker
    {
        // Tolerancia al comparar alturas en coma flotante (metros).
        private const float HeightEpsilon = 1e-4f;

        private readonly HexLayout _layout;
        private readonly MapGrid _grid;
        private readonly ReliefTopHeights _heights;
        private readonly float[] _planes;

        public HexPicker(HexLayout layout, MapGrid grid, ReliefTopHeights heights)
        {
            _layout = layout;
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _heights = heights;
            _planes = DistinctDescending(heights);
        }

        public HexCoord? TryPick(Ray3 ray)
        {
            for (int i = 0; i < _planes.Length; i++)
            {
                float plane = _planes[i];
                if (!ray.TryIntersectHeight(plane, out PlanePoint point)) continue;

                HexCoord coord = _layout.FromWorld(point.X, point.Z);
                if (_grid.TryGet(coord, out Tile tile) && _heights.TopOf(tile.Relief) >= plane - HeightEpsilon)
                    return coord;
            }
            return null;
        }

        private static float[] DistinctDescending(ReliefTopHeights heights)
        {
            float[] all = { heights.Flat, heights.Hill, heights.Mountain };
            Array.Sort(all);
            Array.Reverse(all);

            var distinct = new float[all.Length];
            int count = 0;
            for (int i = 0; i < all.Length; i++)
            {
                if (count == 0 || Math.Abs(all[i] - distinct[count - 1]) > HeightEpsilon)
                    distinct[count++] = all[i];
            }
            Array.Resize(ref distinct, count);
            return distinct;
        }
    }
}
