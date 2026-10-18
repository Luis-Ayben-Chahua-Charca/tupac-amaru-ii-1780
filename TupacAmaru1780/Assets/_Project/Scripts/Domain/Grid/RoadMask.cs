using System;

namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Máscara de 6 bits: el bit i está encendido si el vecino en la dirección i
    /// (orden de <see cref="HexCoord.AllDirections"/>) también tiene camino. Es un valor calculado
    /// por <see cref="RoadNetwork"/>. Ver 11_Arquitectura_Tecnica_TDD §5.3.
    /// </summary>
    public readonly struct RoadMask : IEquatable<RoadMask>
    {
        public static readonly RoadMask None = new RoadMask(0);

        public int Bits { get; }

        private RoadMask(int bits)
        {
            Bits = bits;
        }

        public bool Has(int direction)
        {
            HexDirections.Validate(direction);
            return (Bits & (1 << direction)) != 0;
        }

        public RoadMask With(int direction, bool value)
        {
            HexDirections.Validate(direction);
            return new RoadMask(value ? Bits | (1 << direction) : Bits & ~(1 << direction));
        }

        public bool Equals(RoadMask other) => Bits == other.Bits;
        public override bool Equals(object obj) => obj is RoadMask other && Equals(other);
        public override int GetHashCode() => Bits;
        public override string ToString() => Convert.ToString(Bits, 2).PadLeft(HexDirections.Count, '0');
    }
}
