using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Domain.Pathfinding
{
    /// <summary>
    /// Planifica el movimiento de una unidad a una casilla: la única función que usan la previsualización, el validador de
    /// comandos y la ejecución, así la ruta previsualizada es la ejecutada (TC-MOV-09, TC-MOV-17). Aplica el presupuesto
    /// (<c>MovementLeft</c>, sin movimiento parcial), la regla <c>minOneTileMove</c> y la de una unidad por casilla (I23)
    /// con <see cref="UnitPathConstraints"/>. No cambia ningún estado. Ver 11_TDD §5.6.
    /// </summary>
    public sealed class MovePlanner
    {
        public const string OutsideMap = "move.outsideMap";
        public const string SameTile = "move.sameTile";
        public const string NoMovementLeft = "move.noMovementLeft";
        public const string Impassable = "move.impassable";
        public const string Occupied = "move.occupied";
        public const string NoPath = "move.noPath";
        public const string OutOfRange = "move.outOfRange";

        /// <summary>Está forrajeando: no puede moverse ese turno (11_TDD §6.4, #30).</summary>
        public const string Foraging = "move.foraging";

        private readonly MapGrid _grid;
        private readonly MovementCost _cost;
        private readonly UnitRoster _roster;
        private readonly IVisibilityQuery _visibility;
        private readonly AStarPathfinder _pathfinder;

        /// <param name="visibility">Qué enemigos ve el bando; <c>null</c> = todos (hasta US-06).</param>
        public MovePlanner(MapGrid grid, MovementCost cost, UnitRoster roster, IVisibilityQuery visibility = null)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _cost = cost ?? throw new ArgumentNullException(nameof(cost));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _visibility = visibility ?? VisibilityQueries.AllVisible;
            _pathfinder = new AStarPathfinder(grid, cost);
        }

        /// <summary>
        /// Plan para llevar a <paramref name="unit"/> a <paramref name="destination"/> con el movimiento que le queda. Orden
        /// de las razones: fuera del mapa, misma casilla, sin movimiento, intransitable, ocupada, sin ruta, fuera de alcance.
        /// </summary>
        public MovePlan Plan(Unit unit, HexCoord destination)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (!_grid.TryGet(destination, out Tile target)) return MovePlan.Rejected(OutsideMap);
            if (destination == unit.Position) return MovePlan.Rejected(SameTile);
            if (unit.IsBusy) return MovePlan.Rejected(Unit.BusyReason); // Ocupada: trabaja o fabrica (TC-CMD-02, #32)
            if (unit.IsForaging) return MovePlan.Rejected(Foraging);
            if (unit.MovementLeft <= Fixed4.Zero) return MovePlan.Rejected(NoMovementLeft);
            if (_cost.IsImpassable(target)) return MovePlan.Rejected(Impassable);

            var constraints = new UnitPathConstraints(_roster, unit, _visibility);
            if (!constraints.CanEndAt(destination)) return MovePlan.Rejected(Occupied);

            // Sin víveres al empezar el turno: 1 casilla vecina transitable, cualquiera sea su costo, y gasta todo (03 §6.2, TC-RAT-03).
            if (unit.StartedTurnStarving)
            {
                if (unit.Position.DistanceTo(destination) != 1) return MovePlan.Rejected(OutOfRange);
                var single = new List<HexCoord> { unit.Position, destination };
                return MovePlan.Valid(single, DirectCost(unit.Position, destination), unit.MovementLeft, Fixed4.Zero);
            }

            // Alcance: la misma consulta que el panel usa para resaltar casillas, con minOneTileMove incluido.
            ReachableSet reachable = _pathfinder.Reachable(unit.Position, unit.MovementLeft, constraints, unit.HasFullMovement);
            bool inRange = reachable.Contains(destination);

            PathResult path = _pathfinder.FindPath(unit.Position, destination, constraints);
            if (!path.Found) return MovePlan.Rejected(NoPath);
            if (!inRange) return MovePlan.Rejected(OutOfRange);

            Fixed4 pathCost = path.TotalCost;
            if (pathCost <= unit.MovementLeft)
                return MovePlan.Valid(new List<HexCoord>(path.Steps), pathCost, pathCost, unit.MovementLeft - pathCost);

            // minOneTileMove: la vecina cuesta más que el movimiento, la unidad entra directo y gasta todo.
            var direct = new List<HexCoord> { unit.Position, destination };
            return MovePlan.Valid(direct, DirectCost(unit.Position, destination), unit.MovementLeft, Fixed4.Zero);
        }

        // Costo de entrar directo a una casilla vecina (el caso de minOneTileMove, el único con la ruta más cara que el movimiento).
        private Fixed4 DirectCost(HexCoord from, HexCoord to)
        {
            Tile origin = _grid.Get(from);
            Tile target = _grid.Get(to);
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                if (from.Neighbor(direction) != to) continue;
                _cost.TryGetEnterCost(origin, direction, target, out Fixed4 step);
                return step;
            }
            throw new InvalidOperationException($"La casilla {to} no es vecina de {from}.");
        }
    }
}
