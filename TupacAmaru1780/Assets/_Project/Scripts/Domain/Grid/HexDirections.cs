using System;

namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Utilidades sobre el índice de dirección (0..5) en el orden de <see cref="HexCoord.AllDirections"/>:
    /// E, NE, NW, W, SW, SE.
    /// </summary>
    public static class HexDirections
    {
        public const int Count = 6;

        /// <summary>Dirección contraria: la arista de B hacia A cuando A mira a B en <paramref name="direction"/>.</summary>
        public static int Opposite(int direction)
        {
            Validate(direction);
            return (direction + 3) % Count;
        }

        internal static void Validate(int direction)
        {
            if (direction < 0 || direction >= Count)
                throw new ArgumentOutOfRangeException(nameof(direction), "La dirección debe estar entre 0 y 5.");
        }
    }
}
