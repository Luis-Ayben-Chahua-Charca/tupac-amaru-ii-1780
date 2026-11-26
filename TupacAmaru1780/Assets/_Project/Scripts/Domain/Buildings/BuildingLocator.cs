using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Territory;

namespace TupacAmaru.Domain.Buildings
{
    /// <summary>
    /// Busca un edificio <b>propio</b> con una habilidad a ≤ un rango de una casilla (TC-BLD-01): Equipar a ≤ <c>equipRange</c>,
    /// Abastecerse a ≤ <c>resupplyRange</c>. Un edificio es propio si su bando controla el pueblo de la casilla
    /// (<see cref="Settlement.Control"/>); fuera de toda zona, o en un pueblo neutral, no tiene dueño (decisión 26-11).
    /// Sin ids de edificio en el código: la habilidad sale de los datos (<see cref="BuildingRules.Abilities"/>).
    /// </summary>
    public sealed class BuildingLocator
    {
        /// <summary>No hay ningún edificio con la habilidad a ≤ rango.</summary>
        public const string OutOfRange = "building.outOfRange";

        /// <summary>Hay edificios con la habilidad a ≤ rango, pero ninguno es del bando.</summary>
        public const string NotOwned = "building.notOwned";

        private readonly Dictionary<string, BuildingRules> _buildings = new Dictionary<string, BuildingRules>();

        public BuildingLocator(IEnumerable<BuildingRules> buildings)
        {
            foreach (BuildingRules rules in buildings ?? throw new ArgumentNullException(nameof(buildings)))
                _buildings[rules.Id] = rules;
        }

        /// <summary>Si <paramref name="faction"/> puede usar la habilidad desde <paramref name="from"/>; si no, la razón.</summary>
        public ValidationResult CanUse(MapData map, Faction faction, BuildingAbilityKind ability, HexCoord from, int range) =>
            Find(map, faction, ability, from, range, out _);

        /// <summary>El edificio propio más cercano con la habilidad (a igual distancia, el de menor índice del mapa).</summary>
        public bool TryFindOwned(
            MapData map, Faction faction, BuildingAbilityKind ability, HexCoord from, int range, out HexCoord at) =>
            Find(map, faction, ability, from, range, out at).IsValid;

        /// <summary>Bando dueño del edificio de la casilla: el que controla su pueblo; <c>null</c> fuera de zona o si es neutral.</summary>
        public static Faction? OwnerOf(MapData map, Tile tile)
        {
            if (map == null) throw new ArgumentNullException(nameof(map));
            if (tile == null) throw new ArgumentNullException(nameof(tile));
            if (!tile.SettlementId.HasValue || !map.TryGetSettlement(tile.SettlementId.Value, out Settlement settlement)) return null;

            switch (settlement.Control)
            {
                case SettlementControl.Rebel: return Faction.Rebel;
                case SettlementControl.Realist: return Faction.Realist;
                default: return null;
            }
        }

        private ValidationResult Find(
            MapData map, Faction faction, BuildingAbilityKind ability, HexCoord from, int range, out HexCoord at)
        {
            if (map == null) throw new ArgumentNullException(nameof(map));
            if (range < 0) throw new ArgumentOutOfRangeException(nameof(range), range, "El rango no puede ser negativo.");

            at = default;
            int best = int.MaxValue;
            bool foreign = false;
            IReadOnlyList<Tile> tiles = map.Grid.Tiles;
            for (int i = 0; i < tiles.Count; i++)
            {
                Tile tile = tiles[i];
                if (tile.Building == null) continue;
                int distance = from.DistanceTo(tile.Coord);
                if (distance > range) continue;
                if (!_buildings.TryGetValue(tile.Building.DefinitionId, out BuildingRules rules) || !rules.Has(ability)) continue;

                if (OwnerOf(map, tile) != faction)
                {
                    foreign = true;
                    continue;
                }
                if (distance >= best) continue;
                best = distance;
                at = tile.Coord;
            }

            if (best != int.MaxValue) return ValidationResult.Ok;
            return ValidationResult.Fail(foreign ? NotOwned : OutOfRange);
        }
    }
}
