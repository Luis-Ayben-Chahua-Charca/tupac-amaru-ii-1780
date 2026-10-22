using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Pathfinding
{
    /// <summary>
    /// Prueba de recorrido: cuántos turnos de marcha cuesta ir de una casilla a otra con un movimiento dado
    /// (objetivo Tungasuca → Cusco: 7–10 turnos, TC-MAP-14). Toma la ruta más barata del A* y la recorre turno a
    /// turno, casilla a casilla: en cada turno se avanza mientras el costo acumulado no pase del movimiento; lo que
    /// sobra se pierde. Con la regla <c>minOneTileMove</c>, con el movimiento completo se puede entrar a una vecina
    /// que cuesta más que el movimiento, y se gasta todo. Ver 11_TDD §5.6 y 03_Balance §6.2.
    /// </summary>
    public sealed class RouteProbe
    {
        private readonly MapGrid _grid;
        private readonly MovementCost _cost;
        private readonly AStarPathfinder _pathfinder;

        public RouteProbe(MapGrid grid, MovementCost cost)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _cost = cost ?? throw new ArgumentNullException(nameof(cost));
            _pathfinder = new AStarPathfinder(grid, cost);
        }

        public RouteProbeResult Measure(HexCoord from, HexCoord to, Fixed4 movement, IPathConstraints constraints = null)
        {
            if (movement.IsNegative)
                throw new ArgumentException("El movimiento no puede ser negativo.", nameof(movement));

            PathResult path = _pathfinder.FindPath(from, to, constraints);
            if (!path.Found) return new RouteProbeResult(false, 0, Fixed4.Zero);
            if (path.Steps.Count == 1) return new RouteProbeResult(true, 0, Fixed4.Zero);
            if (!(movement > Fixed4.Zero)) return new RouteProbeResult(false, 0, Fixed4.Zero);

            int turns = 1;
            Fixed4 remaining = movement;
            bool enteredThisTurn = false;

            for (int i = 1; i < path.Steps.Count; i++)
            {
                Fixed4 step = StepCost(path.Steps[i - 1], path.Steps[i]);
                if (TryAdvance(step, movement, ref remaining, ref enteredThisTurn)) continue;

                // No cabe en lo que queda del turno: el sobrante se pierde y empieza otro.
                turns++;
                remaining = movement;
                enteredThisTurn = false;
                if (!TryAdvance(step, movement, ref remaining, ref enteredThisTurn))
                    return new RouteProbeResult(false, 0, path.TotalCost);
            }
            return new RouteProbeResult(true, turns, path.TotalCost);
        }

        private bool TryAdvance(Fixed4 step, Fixed4 movement, ref Fixed4 remaining, ref bool enteredThisTurn)
        {
            if (step <= remaining)
            {
                remaining -= step;
                enteredThisTurn = true;
                return true;
            }

            // minOneTileMove: con el movimiento completo y sin haber entrado a ninguna casilla este turno.
            if (_cost.MinOneTileMove && !enteredThisTurn && remaining == movement)
            {
                remaining = Fixed4.Zero;
                enteredThisTurn = true;
                return true;
            }
            return false;
        }

        private Fixed4 StepCost(HexCoord from, HexCoord to)
        {
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                if (from.Neighbor(direction) != to) continue;
                if (_cost.TryGetEnterCost(_grid.Get(from), direction, _grid.Get(to), out Fixed4 cost)) return cost;
                break;
            }
            throw new InvalidOperationException($"El paso {from} → {to} de la ruta no es válido.");
        }
    }
}
