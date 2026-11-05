using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Pathfinding
{
    /// <summary>
    /// Resultado de <see cref="AStarPathfinder.FindPath"/>: la ruta de menor costo, con la casilla de origen
    /// como primer paso, y su costo total; o "sin ruta". El buscador reutiliza este objeto entre consultas
    /// (sin asignaciones): vale hasta la siguiente llamada, y quien quiera conservarlo debe copiarlo.
    /// </summary>
    public sealed class PathResult
    {
        private readonly List<HexCoord> _steps = new List<HexCoord>();

        public bool Found { get; private set; }

        /// <summary>Costo total de la ruta; cero si no hay ruta o si el origen es el destino.</summary>
        public Fixed4 TotalCost { get; private set; }

        /// <summary>Casillas de la ruta, del origen al destino; vacía si no hay ruta.</summary>
        public IReadOnlyList<HexCoord> Steps => _steps;

        internal void SetNotFound()
        {
            Found = false;
            TotalCost = Fixed4.Zero;
            _steps.Clear();
        }

        internal List<HexCoord> BeginFound(Fixed4 totalCost)
        {
            Found = true;
            TotalCost = totalCost;
            _steps.Clear();
            return _steps;
        }
    }
}
