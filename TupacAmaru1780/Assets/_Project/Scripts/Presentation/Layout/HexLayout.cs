using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Convierte <see cref="HexCoord"/> en puntos del plano XZ y al revés, para una rejilla pointy-top
    /// de <see cref="Radius"/> metros (del centro a un vértice). Las 6 direcciones de
    /// <see cref="HexCoord.AllDirections"/> (E, NE, NW, W, SW, SE) quedan a 0°, 60°, 120°… medidos de +X
    /// hacia +Z; por eso un aumento de <c>r</c> baja hacia el sur (−Z) y NE queda al norte.
    /// Es C# puro: no usa UnityEngine (11_TDD §6.20).
    /// </summary>
    public readonly struct HexLayout
    {
        private const double Sqrt3 = 1.7320508075688772;
        private const double DegreesPerStep = 60.0;
        private const double FirstCornerDegrees = 30.0;

        /// <summary>Distancia del centro a un vértice, en metros.</summary>
        public float Radius { get; }

        /// <summary>Distancia del centro al punto medio de una arista.</summary>
        public float Apothem => (float)(Radius * Sqrt3 / 2.0);

        public HexLayout(float radius)
        {
            if (!(radius > 0f))
                throw new ArgumentOutOfRangeException(nameof(radius), "El radio del hexágono debe ser mayor que cero.");
            Radius = radius;
        }

        /// <summary>Centro de la casilla en el plano.</summary>
        public PlanePoint ToWorld(HexCoord coord)
        {
            double x = Radius * Sqrt3 * (coord.Q + coord.R / 2.0);
            double z = -Radius * 1.5 * coord.R;
            return new PlanePoint((float)x, (float)z);
        }

        /// <summary>Casilla que contiene el punto (redondeo cúbico). No comprueba que esté dentro del mapa.</summary>
        public HexCoord FromWorld(float x, float z)
        {
            double q = (Sqrt3 / 3.0 * x + z / 3.0) / Radius;
            double r = -2.0 / 3.0 * z / Radius;
            return CubeRound(q, r);
        }

        /// <summary>
        /// Vértice <paramref name="index"/> (0..5) a 30° + 60°·index. La arista en la dirección d une los
        /// vértices d−1 y d (módulo 6).
        /// </summary>
        public PlanePoint Corner(HexCoord coord, int index)
        {
            if (index < 0 || index >= HexDirections.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "El vértice debe estar entre 0 y 5.");
            PlanePoint center = ToWorld(coord);
            double angle = (FirstCornerDegrees + DegreesPerStep * index) * Math.PI / 180.0;
            return new PlanePoint(center.X + (float)(Radius * Math.Cos(angle)), center.Z + (float)(Radius * Math.Sin(angle)));
        }

        /// <summary>Punto medio de la arista compartida con el vecino en <paramref name="direction"/>.</summary>
        public PlanePoint EdgeMidpoint(HexCoord coord, int direction)
        {
            if (direction < 0 || direction >= HexDirections.Count)
                throw new ArgumentOutOfRangeException(nameof(direction), "La dirección debe estar entre 0 y 5.");
            PlanePoint center = ToWorld(coord);
            double angle = DegreesPerStep * direction * Math.PI / 180.0;
            return new PlanePoint(center.X + (float)(Apothem * Math.Cos(angle)), center.Z + (float)(Apothem * Math.Sin(angle)));
        }

        private static HexCoord CubeRound(double q, double r)
        {
            double s = -q - r;
            double rq = Math.Round(q);
            double rr = Math.Round(r);
            double rs = Math.Round(s);
            double dq = Math.Abs(rq - q);
            double dr = Math.Abs(rr - r);
            double ds = Math.Abs(rs - s);

            if (dq > dr && dq > ds) rq = -rr - rs;
            else if (dr > ds) rr = -rq - rs;
            return new HexCoord((int)rq, (int)rr);
        }
    }
}
