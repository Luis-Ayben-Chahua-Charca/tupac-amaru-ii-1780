using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Convierte un <see cref="MapSpec"/> (datos pintados) en un <see cref="MapData"/> con su rejilla.
    /// Carga los datos tal como vienen: no valida la colocación ni la simetría de los ríos
    /// (eso es de <c>MapValidator</c>, US-12). Ver 11_Arquitectura_Tecnica_TDD §4.2 y §5.4.
    /// </summary>
    public static class MapLoader
    {
        /// <param name="resourceRules">Reglas de cada recurso de casilla; dan su <c>workKind</c> y stock inicial.</param>
        public static MapData Load(MapSpec spec, IEnumerable<ResourceRules> resourceRules)
        {
            if (spec == null) throw new ArgumentNullException(nameof(spec));
            if (resourceRules == null) throw new ArgumentNullException(nameof(resourceRules));
            if (spec.Width <= 0 || spec.Height <= 0)
                throw new ArgumentException($"El mapa necesita ancho y alto mayores que cero (tiene {spec.Width} × {spec.Height}).", nameof(spec));
            if (spec.Tiles == null || spec.Tiles.Length != spec.Width * spec.Height)
                throw new ArgumentException(
                    $"El mapa de {spec.Width} × {spec.Height} necesita {spec.Width * spec.Height} casillas.", nameof(spec));

            Dictionary<string, ResourceRules> resources = IndexResources(resourceRules);
            var grid = new MapGrid(spec.Width, spec.Height, spec.Tiles[0].Terrain);
            for (int i = 0; i < spec.Tiles.Length; i++)
                Apply(grid.Tiles[i], spec.Tiles[i], resources);
            RoadNetwork.RecomputeAll(grid);

            HexCoord? plaza = spec.PlazaDeArmas.HasValue ? spec.PlazaDeArmas.Value.ToHex() : (HexCoord?)null;
            if (plaza.HasValue && !grid.Contains(plaza.Value))
                throw new ArgumentException($"La Plaza de Armas {spec.PlazaDeArmas.Value} está fuera del mapa.", nameof(spec));
            return new MapData(grid, plaza, BuildSettlements(spec.Settlements), spec.Spawns);
        }

        private static Dictionary<string, ResourceRules> IndexResources(IEnumerable<ResourceRules> resourceRules)
        {
            var resources = new Dictionary<string, ResourceRules>();
            foreach (ResourceRules rules in resourceRules)
                resources[rules.Id] = rules;
            return resources;
        }

        private static List<Settlement> BuildSettlements(SettlementSpec[] specs)
        {
            var settlements = new List<Settlement>(specs.Length);
            foreach (SettlementSpec data in specs)
                settlements.Add(new Settlement(
                    new SettlementId(data.Id), data.NameKey, data.IsIndestructible, data.NeutralQuota, data.InitialControl, data.IsSupplyBase));
            return settlements;
        }

        private static ResourceNode CreateResource(Tile tile, string resourceId, Dictionary<string, ResourceRules> resources)
        {
            if (string.IsNullOrEmpty(resourceId)) return null;
            if (!resources.TryGetValue(resourceId, out ResourceRules rules))
                throw new ArgumentException($"La casilla {tile.Coord} usa el recurso '{resourceId}', que no tiene reglas.");
            return rules.CreateNode();
        }

        private static void Apply(Tile tile, TileSpec data, Dictionary<string, ResourceRules> resources)
        {
            if (data.WoodStockQuarters < 0)
                throw new ArgumentException($"La casilla {tile.Coord} tiene stock de madera negativo.");

            tile.Terrain = data.Terrain;
            tile.Relief = data.Relief;
            tile.Cover = data.Cover;
            tile.WoodStock = Fixed4.FromQuarters(data.WoodStockQuarters);
            tile.Resource = CreateResource(tile, data.ResourceId, resources);
            tile.Road = data.Road;
            tile.RiverMask = RiverMask.FromBits(data.RiverBits);
            tile.DefenseBonus = data.DefenseBonus;
            tile.SettlementId = string.IsNullOrEmpty(data.SettlementId) ? (SettlementId?)null : new SettlementId(data.SettlementId);
            tile.Zone = data.Zone;
            tile.Building = string.IsNullOrEmpty(data.BuildingId) ? null : new Building(data.BuildingId);
        }
    }
}
