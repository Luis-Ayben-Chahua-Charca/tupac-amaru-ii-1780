using System;

namespace TupacAmaru.Domain.Common
{
    /// <summary>
    /// Identificador de un pueblo o ciudad del mapa (p. ej. "cusco", "tinta"). Se guarda como texto,
    /// igual que el resto de ids de datos. Ver 11_Arquitectura_Tecnica_TDD §5.2 y §5.4.
    /// </summary>
    public readonly struct SettlementId : IEquatable<SettlementId>
    {
        public string Value { get; }

        public SettlementId(string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("El pueblo necesita un id.", nameof(value));
            Value = value;
        }

        public bool Equals(SettlementId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is SettlementId other && Equals(other);
        public override int GetHashCode() => Value == null ? 0 : StringComparer.Ordinal.GetHashCode(Value);
        public override string ToString() => Value;

        public static bool operator ==(SettlementId a, SettlementId b) => a.Equals(b);
        public static bool operator !=(SettlementId a, SettlementId b) => !a.Equals(b);
    }
}
