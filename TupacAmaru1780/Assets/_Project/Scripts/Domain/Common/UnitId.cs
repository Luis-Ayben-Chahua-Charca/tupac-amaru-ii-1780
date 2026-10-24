using System;

namespace TupacAmaru.Domain.Common
{
    /// <summary>
    /// Identificador de una unidad concreta de la partida (no de su definición: ese es un id de texto de datos).
    /// Lo asigna el <c>UnitRoster</c> en orden de creación, desde 1; no se reutiliza. Ver 11_TDD §2 y §6.3.
    /// </summary>
    public readonly struct UnitId : IEquatable<UnitId>, IComparable<UnitId>
    {
        public int Value { get; }

        public UnitId(int value)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "El id de una unidad debe ser mayor que cero.");
            Value = value;
        }

        public bool Equals(UnitId other) => Value == other.Value;
        public override bool Equals(object obj) => obj is UnitId other && Equals(other);
        public override int GetHashCode() => Value;
        public int CompareTo(UnitId other) => Value.CompareTo(other.Value);
        public override string ToString() => "U" + Value;

        public static bool operator ==(UnitId a, UnitId b) => a.Value == b.Value;
        public static bool operator !=(UnitId a, UnitId b) => a.Value != b.Value;
    }
}
