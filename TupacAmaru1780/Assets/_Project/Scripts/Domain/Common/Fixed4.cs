using System;

namespace TupacAmaru.Domain.Common
{
    /// <summary>
    /// Número de punto fijo que guarda cuartos (1,0 = 4) en un <see cref="int"/>.
    /// Se usa para raciones, costos de movimiento y recursos: evita las diferencias de
    /// <c>float</c> entre Unity (Mono/IL2CPP) y <c>dotnet test</c>.
    /// Ver 11_Arquitectura_Tecnica_TDD §4.3.
    /// </summary>
    public readonly struct Fixed4 : IEquatable<Fixed4>, IComparable<Fixed4>
    {
        private const int QuartersPerUnit = 4;

        /// <summary>Valor expresado en cuartos (4 = 1,0).</summary>
        public int Quarters { get; }

        private Fixed4(int quarters)
        {
            Quarters = quarters;
        }

        public static readonly Fixed4 Zero = new Fixed4(0);
        public static readonly Fixed4 Quarter = new Fixed4(1);
        public static readonly Fixed4 Half = new Fixed4(2);
        public static readonly Fixed4 ThreeQuarters = new Fixed4(3);
        public static readonly Fixed4 One = new Fixed4(QuartersPerUnit);

        public static Fixed4 FromQuarters(int quarters) => new Fixed4(quarters);

        public static Fixed4 FromUnits(int units) => new Fixed4(checked(units * QuartersPerUnit));

        public bool IsNegative => Quarters < 0;

        /// <summary>
        /// Aplica un porcentaje (50 = ×0,5; 150 = +50 %) y redondea hacia abajo al cuarto.
        /// Es la única función de redondeo de porcentajes del Dominio.
        /// </summary>
        public Fixed4 ScalePercent(int percent)
        {
            if (Quarters < 0)
                throw new ArgumentException("No se puede aplicar un porcentaje a un valor negativo.");
            if (percent < 0)
                throw new ArgumentOutOfRangeException(nameof(percent), "El porcentaje no puede ser negativo.");
            return new Fixed4((int)((long)Quarters * percent / 100));
        }

        public static Fixed4 Max(Fixed4 a, Fixed4 b) => a >= b ? a : b;
        public static Fixed4 Min(Fixed4 a, Fixed4 b) => a <= b ? a : b;

        public static Fixed4 operator +(Fixed4 a, Fixed4 b) => new Fixed4(checked(a.Quarters + b.Quarters));
        public static Fixed4 operator -(Fixed4 a, Fixed4 b) => new Fixed4(checked(a.Quarters - b.Quarters));
        public static Fixed4 operator *(Fixed4 a, int factor) => new Fixed4(checked(a.Quarters * factor));

        public static bool operator ==(Fixed4 a, Fixed4 b) => a.Quarters == b.Quarters;
        public static bool operator !=(Fixed4 a, Fixed4 b) => a.Quarters != b.Quarters;
        public static bool operator <(Fixed4 a, Fixed4 b) => a.Quarters < b.Quarters;
        public static bool operator >(Fixed4 a, Fixed4 b) => a.Quarters > b.Quarters;
        public static bool operator <=(Fixed4 a, Fixed4 b) => a.Quarters <= b.Quarters;
        public static bool operator >=(Fixed4 a, Fixed4 b) => a.Quarters >= b.Quarters;

        public bool Equals(Fixed4 other) => Quarters == other.Quarters;
        public override bool Equals(object obj) => obj is Fixed4 other && Equals(other);
        public override int GetHashCode() => Quarters;
        public int CompareTo(Fixed4 other) => Quarters.CompareTo(other.Quarters);

        /// <summary>Texto con coma decimal y sin dependencia de la cultura (p. ej. "0,75", "2,5").</summary>
        public override string ToString()
        {
            long abs = Math.Abs((long)Quarters);
            long whole = abs / QuartersPerUnit;
            int rest = (int)(abs % QuartersPerUnit);
            string sign = Quarters < 0 ? "-" : "";
            string[] fractions = { "", ",25", ",5", ",75" };
            return sign + whole + fractions[rest];
        }
    }
}
