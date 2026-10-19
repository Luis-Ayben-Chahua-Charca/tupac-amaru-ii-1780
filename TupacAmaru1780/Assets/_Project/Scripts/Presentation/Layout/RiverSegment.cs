using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Una instancia de río: la arista de <see cref="Coord"/> hacia <see cref="Direction"/>, con el
    /// punto medio y el giro Y (grados Unity) que le corresponden. Ver <see cref="RiverLayout"/>.
    /// </summary>
    public readonly struct RiverSegment
    {
        public HexCoord Coord { get; }
        public int Direction { get; }
        public PlanePoint Midpoint { get; }

        /// <summary>Giro alrededor de Y (sentido de Unity) de una pieza con su eje largo en X.</summary>
        public float YawDegrees { get; }

        public RiverSegment(HexCoord coord, int direction, PlanePoint midpoint, float yawDegrees)
        {
            Coord = coord;
            Direction = direction;
            Midpoint = midpoint;
            YawDegrees = yawDegrees;
        }
    }
}
