using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Pathfinding
{
    /// <summary>
    /// Costo de entrar de una casilla a su vecina. Es la única función de costo: la usan el A*, el alcance
    /// y la ejecución del movimiento, así la ruta previsualizada es la ejecutada. Ver 11_TDD §5.6.
    /// <code>
    /// base  = relieve Fijo ? valor del relieve : costo del terreno + valor del relieve
    /// base += suma de la cobertura
    /// costo = max(mínimo, base × porcentaje del camino de la casilla de destino)
    /// costo += recargo del río, si se cruza una arista con río y no hay puente
    /// </code>
    /// El recargo del río no se paga cuando ambas casillas tienen camino real unido por esa arista.
    /// </summary>
    public sealed class MovementCost
    {
        private readonly Dictionary<string, TerrainRules> _terrains = new Dictionary<string, TerrainRules>();
        private readonly Dictionary<Relief, ReliefRules> _reliefs = new Dictionary<Relief, ReliefRules>();
        private readonly Dictionary<CoverType, CoverRules> _covers = new Dictionary<CoverType, CoverRules>();
        private readonly RoadRules _roads;
        private readonly MovementRules _movement;

        /// <summary>Costo mínimo de cualquier paso: base de la heurística admisible del A*.</summary>
        public Fixed4 MinMoveCost => _movement.MinMoveCost;

        /// <summary>Si, con el movimiento completo, se puede entrar a una vecina que cuesta más que el movimiento.</summary>
        public bool MinOneTileMove => _movement.MinOneTileMove;

        public MovementCost(
            IEnumerable<TerrainRules> terrains,
            IEnumerable<ReliefRules> reliefs,
            IEnumerable<CoverRules> covers,
            RoadRules roads,
            MovementRules movement)
        {
            foreach (TerrainRules rules in terrains ?? throw new ArgumentNullException(nameof(terrains)))
                _terrains[rules.Id] = rules;
            foreach (ReliefRules rules in reliefs ?? throw new ArgumentNullException(nameof(reliefs)))
                _reliefs[rules.Relief] = rules;
            foreach (CoverRules rules in covers ?? throw new ArgumentNullException(nameof(covers)))
                _covers[rules.Cover] = rules;
            _roads = roads ?? throw new ArgumentNullException(nameof(roads));
            _movement = movement ?? throw new ArgumentNullException(nameof(movement));
        }

        /// <summary>Verdadero si el terreno de la casilla es intransitable (laguna): ninguna unidad entra.</summary>
        public bool IsImpassable(Tile tile) => Terrain(tile).IsImpassable;

        /// <summary>
        /// Costo de pasar de <paramref name="from"/> a <paramref name="to"/>, vecina en la dirección
        /// <paramref name="direction"/> (0..5). Falso si el terreno de destino es intransitable.
        /// </summary>
        public bool TryGetEnterCost(Tile from, int direction, Tile to, out Fixed4 cost)
        {
            TerrainRules terrain = Terrain(to);
            if (terrain.IsImpassable)
            {
                cost = Fixed4.Zero;
                return false;
            }

            ReliefRules relief = Relief(to);
            Fixed4 baseCost = relief.MoveMode == MoveMode.Fixed ? relief.MoveValue : terrain.MoveCost + relief.MoveValue;
            baseCost += Cover(to).MoveCostAdd;

            cost = Fixed4.Max(_movement.MinMoveCost, baseCost.ScalePercent(_roads.PercentFor(to.Road)));
            if (CrossesRiverWithoutBridge(from, direction, to)) cost += _movement.RiverCrossCost;
            return true;
        }

        private static bool CrossesRiverWithoutBridge(Tile from, int direction, Tile to)
        {
            if (!from.RiverMask.Has(direction)) return false;

            bool royalRoadAcross = from.Road == RoadLevel.RoyalRoad
                                   && to.Road == RoadLevel.RoyalRoad
                                   && from.RoadMask.Has(direction);
            return !royalRoadAcross;
        }

        private TerrainRules Terrain(Tile tile)
        {
            if (!_terrains.TryGetValue(tile.Terrain, out TerrainRules rules))
                throw new ArgumentException($"No hay reglas de movimiento para el terreno '{tile.Terrain}'.");
            return rules;
        }

        private ReliefRules Relief(Tile tile)
        {
            if (!_reliefs.TryGetValue(tile.Relief, out ReliefRules rules))
                throw new ArgumentException($"No hay reglas de movimiento para el relieve '{tile.Relief}'.");
            return rules;
        }

        private CoverRules Cover(Tile tile)
        {
            if (!_covers.TryGetValue(tile.Cover, out CoverRules rules))
                throw new ArgumentException($"No hay reglas de movimiento para la cobertura '{tile.Cover}'.");
            return rules;
        }
    }
}
