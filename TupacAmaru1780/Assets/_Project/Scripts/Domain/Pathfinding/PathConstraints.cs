using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Pathfinding
{
    /// <summary>Restricciones de uso común.</summary>
    public static class PathConstraints
    {
        /// <summary>Sin restricciones: todas las casillas se pueden atravesar y terminar en ellas.</summary>
        public static readonly IPathConstraints None = new NoConstraints();

        private sealed class NoConstraints : IPathConstraints
        {
            public bool CanEnter(HexCoord coord) => true;

            public bool CanEndAt(HexCoord coord) => true;
        }
    }
}
