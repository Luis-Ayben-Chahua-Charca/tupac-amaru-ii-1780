using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Altura de la cima de cada relieve, en metros, como valor puro. La vista lo arma desde el asset
    /// <c>ReliefHeights</c>; <see cref="HexPicker"/> lo recibe por parámetro. Ver 11_TDD §6.20.
    /// </summary>
    public readonly struct ReliefTopHeights
    {
        public float Flat { get; }
        public float Hill { get; }
        public float Mountain { get; }

        public ReliefTopHeights(float flat, float hill, float mountain)
        {
            Flat = flat;
            Hill = hill;
            Mountain = mountain;
        }

        public float TopOf(Relief relief)
        {
            switch (relief)
            {
                case Relief.Flat: return Flat;
                case Relief.Hill: return Hill;
                case Relief.Mountain: return Mountain;
                default: throw new ArgumentOutOfRangeException(nameof(relief), relief, "Relieve desconocido.");
            }
        }
    }
}
