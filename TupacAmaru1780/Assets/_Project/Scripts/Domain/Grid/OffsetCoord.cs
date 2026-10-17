using System;

namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Coordenada rectangular "odd-r" (columna, fila) de un mapa de ancho × alto.
    /// Las filas impares se desplazan media casilla a la derecha (pointy-top).
    /// Ver 11_Arquitectura_Tecnica_TDD §5.1.
    /// </summary>
    public readonly struct OffsetCoord : IEquatable<OffsetCoord>
    {
        public int Col { get; }
        public int Row { get; }

        public OffsetCoord(int col, int row)
        {
            Col = col;
            Row = row;
        }

        public HexCoord ToHex() => new HexCoord(Col - (Row - (Row & 1)) / 2, Row);

        public static OffsetCoord FromHex(HexCoord hex) =>
            new OffsetCoord(hex.Q + (hex.R - (hex.R & 1)) / 2, hex.R);

        public bool Equals(OffsetCoord other) => Col == other.Col && Row == other.Row;
        public override bool Equals(object obj) => obj is OffsetCoord other && Equals(other);
        public override int GetHashCode() => (Col * 397) ^ Row;
        public override string ToString() => $"({Col}, {Row})";
    }
}
