using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Buildings
{
    /// <summary>
    /// Valida si un edificio puede colocarse en una casilla (11_TDD §5.5, 03_Balance §7.8).
    /// Lo usan el editor de mapa y <c>MapValidator</c>. Las razones son claves para la interfaz.
    /// </summary>
    public sealed class PlacementValidator
    {
        public const string TileOccupied = "placement.tileOccupied";
        public const string ImpassableTerrain = "placement.impassableTerrain";
        public const string ReliefForbidsBuilding = "placement.reliefForbidsBuilding";
        public const string TerrainNotAllowed = "placement.terrainNotAllowed";
        public const string ReliefNotAllowed = "placement.reliefNotAllowed";
        public const string MissingResource = "placement.missingResource";

        private readonly Dictionary<string, TerrainRules> _terrains = new Dictionary<string, TerrainRules>();
        private readonly Dictionary<Relief, ReliefRules> _reliefs = new Dictionary<Relief, ReliefRules>();

        public PlacementValidator(IEnumerable<TerrainRules> terrainRules, IEnumerable<ReliefRules> reliefRules)
        {
            foreach (TerrainRules rules in terrainRules ?? throw new ArgumentNullException(nameof(terrainRules)))
                _terrains[rules.Id] = rules;
            foreach (ReliefRules rules in reliefRules ?? throw new ArgumentNullException(nameof(reliefRules)))
                _reliefs[rules.Relief] = rules;
        }

        public ValidationResult CanPlace(BuildingRules building, Tile tile)
        {
            if (tile.Building != null || tile.Construction != null)
                return ValidationResult.Fail(TileOccupied);
            if (Terrain(tile).IsImpassable)
                return ValidationResult.Fail(ImpassableTerrain);
            if (!Relief(tile).AllowsBuilding)
                return ValidationResult.Fail(ReliefForbidsBuilding);
            if (!building.AllowsTerrain(tile.Terrain))
                return ValidationResult.Fail(TerrainNotAllowed);
            if (!building.AllowsRelief(tile.Relief))
                return ValidationResult.Fail(ReliefNotAllowed);
            if (!building.IsResourceSatisfied(tile.Resource))
                return ValidationResult.Fail(MissingResource);
            return ValidationResult.Ok;
        }

        private TerrainRules Terrain(Tile tile)
        {
            if (!_terrains.TryGetValue(tile.Terrain, out TerrainRules rules))
                throw new ArgumentException($"No hay reglas para el terreno '{tile.Terrain}'.");
            return rules;
        }

        private ReliefRules Relief(Tile tile)
        {
            if (!_reliefs.TryGetValue(tile.Relief, out ReliefRules rules))
                throw new ArgumentException($"No hay reglas para el relieve '{tile.Relief}'.");
            return rules;
        }
    }
}
