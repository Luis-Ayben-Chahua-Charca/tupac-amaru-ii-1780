using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;

namespace TupacAmaru.Domain.Horses
{
    /// <summary>
    /// Establos del mapa (#34): las casillas con un edificio que tiene la habilidad <c>Stable</c>, con su dueño (el control del pueblo,
    /// 11 §6.8). Sin ids de edificio en el código: la habilidad viene de los datos.
    /// </summary>
    public sealed class StableLocator
    {
        private readonly MapData _map;
        private readonly List<HexCoord> _stables = new List<HexCoord>();

        public StableLocator(MapData map, IEnumerable<BuildingRules> buildings)
        {
            _map = map ?? throw new ArgumentNullException(nameof(map));
            var withStable = new HashSet<string>();
            foreach (BuildingRules rules in buildings ?? throw new ArgumentNullException(nameof(buildings)))
                if (rules.Has(BuildingAbilityKind.Stable)) withStable.Add(rules.Id);
            foreach (Tile tile in map.Grid.Tiles)
                if (tile.Building != null && withStable.Contains(tile.Building.DefinitionId)) _stables.Add(tile.Coord);
        }

        /// <summary>Todas las casillas con Establo, en el orden del mapa.</summary>
        public IReadOnlyList<HexCoord> All => _stables;

        /// <summary>Dueño del Establo de esa casilla (<c>null</c> si está fuera de toda zona o el pueblo es neutral).</summary>
        public Faction? OwnerOf(HexCoord stable) =>
            _map.Grid.TryGet(stable, out Tile tile) ? BuildingLocator.OwnerOf(_map, tile) : null;

        /// <summary>El Establo propio más cercano a ≤ <paramref name="range"/> casillas (empate: el primero del mapa).</summary>
        public bool TryFindOwned(Faction faction, HexCoord from, int range, out HexCoord stable)
        {
            stable = default;
            int best = int.MaxValue;
            foreach (HexCoord candidate in _stables)
            {
                int distance = from.DistanceTo(candidate);
                if (distance > range || distance >= best || OwnerOf(candidate) != faction) continue;
                best = distance;
                stable = candidate;
            }
            return best != int.MaxValue;
        }

        /// <summary>
        /// Un Establo propio dentro de la zona del pueblo de esa casilla (desmontar ahí guarda el caballo; decisión del humano, 29-11, Q5).
        /// </summary>
        public bool TryFindInZone(Faction faction, HexCoord at, out HexCoord stable)
        {
            stable = default;
            if (!_map.Grid.TryGet(at, out Tile tile) || !tile.SettlementId.HasValue) return false;
            foreach (HexCoord candidate in _stables)
            {
                if (!_map.Grid.TryGet(candidate, out Tile stableTile) || stableTile.SettlementId != tile.SettlementId) continue;
                if (OwnerOf(candidate) != faction) continue;
                stable = candidate;
                return true;
            }
            return false;
        }

        /// <summary>El Establo propio dentro de la zona de un pueblo que es base de abastecimiento (donde están los caballos iniciales).</summary>
        public bool TryFindInSupplyBase(Faction faction, out HexCoord stable)
        {
            foreach (HexCoord candidate in _stables)
            {
                if (OwnerOf(candidate) != faction || !_map.Grid.TryGet(candidate, out Tile tile) || !tile.SettlementId.HasValue) continue;
                if (_map.TryGetSettlement(tile.SettlementId.Value, out Settlement settlement) && settlement.IsSupplyBase)
                {
                    stable = candidate;
                    return true;
                }
            }
            stable = default;
            return false;
        }
    }
}
