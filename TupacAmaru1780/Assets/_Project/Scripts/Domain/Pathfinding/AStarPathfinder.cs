using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Pathfinding
{
    /// <summary>
    /// Buscador de rutas sobre un <see cref="MapGrid"/> con la función de costo de <see cref="MovementCost"/>.
    /// <see cref="FindPath"/> es un A* (heurística = distancia hexagonal × costo mínimo, admisible y consistente;
    /// desempate determinista por f, h e índice de casilla) y <see cref="Reachable"/> es un Dijkstra con el mismo
    /// costo. Ninguno recibe el presupuesto de la unidad en <c>FindPath</c>: quien consulta lo compara con el costo.
    /// Reutiliza arreglos, montículo y resultados entre consultas (sin GC); no es seguro entre hilos.
    /// Ver 11_TDD §5.6.
    /// </summary>
    public sealed class AStarPathfinder
    {
        private struct Node
        {
            public int F;
            public int H;
            public int Index;
            public int G;
        }

        private readonly MapGrid _grid;
        private readonly MovementCost _cost;
        private readonly int[] _g;
        private readonly int[] _parent;
        private readonly int[] _seen;     // = _query si _g/_parent son de la consulta en curso
        private readonly int[] _closed;   // = _query si la casilla ya se cerró en la consulta en curso
        private readonly PathResult _path = new PathResult();
        private readonly ReachableSet _reachable = new ReachableSet();
        private Node[] _heap = new Node[64];
        private int _heapCount;
        private int _query;

        public AStarPathfinder(MapGrid grid, MovementCost cost)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _cost = cost ?? throw new ArgumentNullException(nameof(cost));
            _g = new int[grid.Count];
            _parent = new int[grid.Count];
            _seen = new int[grid.Count];
            _closed = new int[grid.Count];
        }

        /// <summary>
        /// Ruta de menor costo de <paramref name="from"/> a <paramref name="to"/>, o "sin ruta". Si el origen es el
        /// destino devuelve una ruta de un paso con costo cero. El resultado se reutiliza en la siguiente consulta.
        /// </summary>
        public PathResult FindPath(HexCoord from, HexCoord to, IPathConstraints constraints = null)
        {
            constraints = constraints ?? PathConstraints.None;
            int start = IndexOf(from, nameof(from));
            int goal = IndexOf(to, nameof(to));

            if (start == goal)
            {
                _path.BeginFound(Fixed4.Zero).Add(from);
                return _path;
            }
            if (!constraints.CanEnter(to) || !constraints.CanEndAt(to))
            {
                _path.SetNotFound();
                return _path;
            }

            BeginQuery();
            int minStep = _cost.MinMoveCost.Quarters;
            Set(start, 0, -1);
            Push(0, from.DistanceTo(to) * minStep, start, 0);

            while (_heapCount > 0)
            {
                Node node = Pop();
                if (_closed[node.Index] == _query || node.G != _g[node.Index]) continue;
                _closed[node.Index] = _query;

                if (node.Index == goal) return BuildPath(goal);

                Expand(node, constraints, to, minStep, int.MaxValue);
            }

            _path.SetNotFound();
            return _path;
        }

        /// <summary>
        /// Casillas a las que se llega con un costo total de hasta <paramref name="budget"/> (inclusive), cada una con
        /// su costo mínimo. Excluye el origen, las casillas en las que no se puede terminar y todo lo que queda fuera
        /// del presupuesto: no hay movimiento parcial. Con <paramref name="hasFullMovement"/> y la regla
        /// <c>minOneTileMove</c>, añade además las vecinas transitables que cuestan más que el presupuesto: la unidad
        /// entra y gasta todo (su costo en la lista es el presupuesto). El resultado se reutiliza en la siguiente consulta.
        /// </summary>
        public ReachableSet Reachable(
            HexCoord from, Fixed4 budget, IPathConstraints constraints = null, bool hasFullMovement = false)
        {
            if (budget.IsNegative)
                throw new ArgumentException("El presupuesto de movimiento no puede ser negativo.", nameof(budget));
            constraints = constraints ?? PathConstraints.None;
            int start = IndexOf(from, nameof(from));

            _reachable.Clear();
            BeginQuery();
            Set(start, 0, -1);
            Push(0, 0, start, 0);

            while (_heapCount > 0)
            {
                Node node = Pop();
                if (_closed[node.Index] == _query || node.G != _g[node.Index]) continue;
                _closed[node.Index] = _query;

                HexCoord coord = _grid.Tiles[node.Index].Coord;
                if (node.Index != start && constraints.CanEndAt(coord))
                    _reachable.Add(coord, Fixed4.FromQuarters(node.G));

                Expand(node, constraints, default, 0, budget.Quarters);
            }

            if (hasFullMovement && _cost.MinOneTileMove && budget > Fixed4.Zero)
                AddOverBudgetNeighbors(from, start, budget, constraints);
            return _reachable;
        }

        // minOneTileMove: con el movimiento completo se puede entrar a una vecina transitable aunque cueste más.
        private void AddOverBudgetNeighbors(HexCoord from, int start, Fixed4 budget, IPathConstraints constraints)
        {
            Tile origin = _grid.Tiles[start];
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                HexCoord neighborCoord = from.Neighbor(direction);
                if (!_grid.TryGetIndex(neighborCoord, out int neighbor) || _reachable.Contains(neighborCoord)) continue;
                if (!constraints.CanEnter(neighborCoord) || !constraints.CanEndAt(neighborCoord)) continue;
                if (!_cost.TryGetEnterCost(origin, direction, _grid.Tiles[neighbor], out _)) continue;

                _reachable.Add(neighborCoord, budget);
            }
        }

        // Relaja los vecinos de un nodo. Con goalStep > 0 usa la heurística hacia el destino (A*); con 0, Dijkstra.
        private void Expand(Node node, IPathConstraints constraints, HexCoord goal, int goalStep, int maxCost)
        {
            Tile from = _grid.Tiles[node.Index];
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                HexCoord neighborCoord = from.Coord.Neighbor(direction);
                if (!_grid.TryGetIndex(neighborCoord, out int neighbor)) continue;
                if (_closed[neighbor] == _query || !constraints.CanEnter(neighborCoord)) continue;
                if (!_cost.TryGetEnterCost(from, direction, _grid.Tiles[neighbor], out Fixed4 step)) continue;

                int g = node.G + step.Quarters;
                if (g > maxCost) continue;
                if (_seen[neighbor] == _query && g >= _g[neighbor]) continue;

                Set(neighbor, g, node.Index);
                int h = goalStep > 0 ? neighborCoord.DistanceTo(goal) * goalStep : 0;
                Push(g + h, h, neighbor, g);
            }
        }

        private PathResult BuildPath(int goal)
        {
            var steps = _path.BeginFound(Fixed4.FromQuarters(_g[goal]));
            for (int index = goal; index != -1; index = _parent[index])
                steps.Add(_grid.Tiles[index].Coord);
            steps.Reverse();
            return _path;
        }

        private int IndexOf(HexCoord coord, string name)
        {
            if (!_grid.TryGetIndex(coord, out int index))
                throw new ArgumentException($"La casilla {coord} está fuera del mapa.", name);
            return index;
        }

        private void BeginQuery()
        {
            if (_query == int.MaxValue)
            {
                Array.Clear(_seen, 0, _seen.Length);
                Array.Clear(_closed, 0, _closed.Length);
                _query = 0;
            }
            _query++;
            _heapCount = 0;
        }

        private void Set(int index, int g, int parent)
        {
            _g[index] = g;
            _parent[index] = parent;
            _seen[index] = _query;
        }

        // Montículo binario con orden (f, h, índice de casilla): el desempate es determinista.
        private void Push(int f, int h, int index, int g)
        {
            if (_heapCount == _heap.Length) Array.Resize(ref _heap, _heap.Length * 2);

            int i = _heapCount++;
            var node = new Node { F = f, H = h, Index = index, G = g };
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (!Less(node, _heap[parent])) break;
                _heap[i] = _heap[parent];
                i = parent;
            }
            _heap[i] = node;
        }

        private Node Pop()
        {
            Node top = _heap[0];
            Node last = _heap[--_heapCount];
            int i = 0;
            while (true)
            {
                int child = 2 * i + 1;
                if (child >= _heapCount) break;
                if (child + 1 < _heapCount && Less(_heap[child + 1], _heap[child])) child++;
                if (!Less(_heap[child], last)) break;
                _heap[i] = _heap[child];
                i = child;
            }
            if (_heapCount > 0) _heap[i] = last;
            return top;
        }

        private static bool Less(Node a, Node b)
        {
            if (a.F != b.F) return a.F < b.F;
            if (a.H != b.H) return a.H < b.H;
            return a.Index < b.Index;
        }
    }
}
