using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Coordenada hexagonal axial (q, r) para una rejilla pointy-top.
    /// La tercera coordenada cúbica es s = -q - r.
    /// Ver 11_Arquitectura_Tecnica_TDD §5.
    /// </summary>
    public readonly struct HexCoord : IEquatable<HexCoord>
    {
        public int Q { get; }
        public int R { get; }
        public int S => -Q - R;

        public HexCoord(int q, int r)
        {
            Q = q;
            R = r;
        }

        public static readonly HexCoord Zero = new HexCoord(0, 0);

        // Orden de las 6 direcciones: E, NE, NW, W, SW, SE (pointy-top, axial).
        private static readonly HexCoord[] Directions =
        {
            new HexCoord(+1, 0), new HexCoord(+1, -1), new HexCoord(0, -1),
            new HexCoord(-1, 0), new HexCoord(-1, +1), new HexCoord(0, +1)
        };

        /// <summary>Las 6 direcciones unitarias en orden fijo.</summary>
        public static IReadOnlyList<HexCoord> AllDirections => Directions;

        public static HexCoord Direction(int index)
        {
            if (index < 0 || index >= Directions.Length)
                throw new ArgumentOutOfRangeException(nameof(index), "La dirección debe estar entre 0 y 5.");
            return Directions[index];
        }

        public HexCoord Neighbor(int direction) => this + Direction(direction);

        /// <summary>Los 6 vecinos adyacentes, en el mismo orden que <see cref="AllDirections"/>.</summary>
        public IEnumerable<HexCoord> Neighbors()
        {
            for (int i = 0; i < Directions.Length; i++)
                yield return this + Directions[i];
        }

        /// <summary>Distancia en pasos: max(|dq|, |dr|, |ds|).</summary>
        public int DistanceTo(HexCoord other)
        {
            int dq = Math.Abs(Q - other.Q);
            int dr = Math.Abs(R - other.R);
            int ds = Math.Abs(S - other.S);
            return Math.Max(dq, Math.Max(dr, ds));
        }

        public static int Distance(HexCoord a, HexCoord b) => a.DistanceTo(b);

        public static HexCoord operator +(HexCoord a, HexCoord b) => new HexCoord(a.Q + b.Q, a.R + b.R);
        public static HexCoord operator -(HexCoord a, HexCoord b) => new HexCoord(a.Q - b.Q, a.R - b.R);
        public static bool operator ==(HexCoord a, HexCoord b) => a.Equals(b);
        public static bool operator !=(HexCoord a, HexCoord b) => !a.Equals(b);

        public bool Equals(HexCoord other) => Q == other.Q && R == other.R;
        public override bool Equals(object obj) => obj is HexCoord other && Equals(other);
        public override int GetHashCode() => (Q * 397) ^ R;
        public override string ToString() => $"({Q}, {R})";
    }
}
