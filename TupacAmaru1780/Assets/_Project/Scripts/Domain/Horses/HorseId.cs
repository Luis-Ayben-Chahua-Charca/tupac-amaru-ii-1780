using System;

namespace TupacAmaru.Domain.Horses
{
    /// <summary>Identificador de un caballo (#34). Correlativo desde 1 en el <see cref="HorseRegistry"/>.</summary>
    public readonly struct HorseId : IEquatable<HorseId>, IComparable<HorseId>
    {
        public HorseId(int value)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "El id de un caballo debe ser mayor que cero.");
            Value = value;
        }

        public int Value { get; }

        public bool Equals(HorseId other) => Value == other.Value;
        public override bool Equals(object obj) => obj is HorseId other && Equals(other);
        public override int GetHashCode() => Value;
        public int CompareTo(HorseId other) => Value.CompareTo(other.Value);
        public override string ToString() => "H" + Value;
        public static bool operator ==(HorseId a, HorseId b) => a.Value == b.Value;
        public static bool operator !=(HorseId a, HorseId b) => a.Value != b.Value;
    }
}
