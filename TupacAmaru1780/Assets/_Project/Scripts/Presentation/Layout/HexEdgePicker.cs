using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Elige la arista de una casilla más cercana a un punto del plano. Lo usa el pincel de aristas del editor de mapa:
    /// la dirección (0..5, orden de <see cref="HexCoord.AllDirections"/>) es la del vecino al otro lado de la arista.
    /// Es C# puro, igual que el resto de <c>Presentation/Layout</c>.
    /// </summary>
    public static class HexEdgePicker
    {
        private const double DegreesPerStep = 60.0;

        /// <summary>
        /// Dirección de la arista de <paramref name="coord"/> más cercana al punto (x, z). Las direcciones salen a
        /// 0°, 60°, 120°… medidos de +X hacia +Z, así que basta redondear el ángulo del punto respecto del centro.
        /// </summary>
        public static int NearestDirection(HexLayout layout, HexCoord coord, float x, float z)
        {
            PlanePoint center = layout.ToWorld(coord);
            double angle = Math.Atan2(z - center.Z, x - center.X) * 180.0 / Math.PI;
            int step = (int)Math.Round(angle / DegreesPerStep);
            return ((step % HexDirections.Count) + HexDirections.Count) % HexDirections.Count;
        }
    }
}
