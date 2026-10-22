using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Pathfinding
{
    /// <summary>
    /// Casillas alcanzables con un presupuesto de movimiento, cada una con su costo mínimo, en el orden en que
    /// las alcanza la búsqueda (determinista). No incluye la casilla de origen. El buscador reutiliza este objeto
    /// entre consultas: vale hasta la siguiente llamada.
    /// </summary>
    public sealed class ReachableSet
    {
        private readonly List<HexCoord> _coords = new List<HexCoord>();
        private readonly List<Fixed4> _costs = new List<Fixed4>();
        private readonly Dictionary<HexCoord, Fixed4> _byCoord = new Dictionary<HexCoord, Fixed4>();

        public int Count => _coords.Count;

        public HexCoord CoordAt(int index) => _coords[index];

        public Fixed4 CostAt(int index) => _costs[index];

        public bool TryGetCost(HexCoord coord, out Fixed4 cost) => _byCoord.TryGetValue(coord, out cost);

        public bool Contains(HexCoord coord) => _byCoord.ContainsKey(coord);

        internal void Clear()
        {
            _coords.Clear();
            _costs.Clear();
            _byCoord.Clear();
        }

        internal void Add(HexCoord coord, Fixed4 cost)
        {
            _coords.Add(coord);
            _costs.Add(cost);
            _byCoord[coord] = cost;
        }
    }
}
