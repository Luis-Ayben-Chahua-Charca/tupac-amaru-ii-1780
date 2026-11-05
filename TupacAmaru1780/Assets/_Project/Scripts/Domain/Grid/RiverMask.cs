using System;

namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Máscara de 6 bits con el mismo orden que <see cref="RoadMask"/>: el bit i está encendido
    /// si la arista hacia el vecino en la dirección i tiene río. Debe ser simétrica entre casillas
    /// vecinas; <see cref="RiverNetwork"/> siempre escribe ambos lados. Ver 11_TDD §5.2.
    /// </summary>
    public readonly struct RiverMask : IEquatable<RiverMask>
    {
        public static readonly RiverMask None = new RiverMask(0);

        public int Bits { get; }

        private RiverMask(int bits)
        {
            Bits = bits;
        }

        /// <summary>Carga una máscara tal como se pintó (6 bits), sin forzar la simetría.</summary>
        internal static RiverMask FromBits(int bits)
        {
            if (bits < 0 || bits >= (1 << HexDirections.Count))
                throw new ArgumentOutOfRangeException(nameof(bits), "La máscara de río debe caber en 6 bits.");
            return new RiverMask(bits);
        }

        public bool Has(int direction)
        {
            HexDirections.Validate(direction);
            return (Bits & (1 << direction)) != 0;
        }

        public RiverMask With(int direction, bool value)
        {
            HexDirections.Validate(direction);
            return new RiverMask(value ? Bits | (1 << direction) : Bits & ~(1 << direction));
        }

        public bool Equals(RiverMask other) => Bits == other.Bits;
        public override bool Equals(object obj) => obj is RiverMask other && Equals(other);
        public override int GetHashCode() => Bits;
        public override string ToString() => Convert.ToString(Bits, 2).PadLeft(HexDirections.Count, '0');
    }
}
