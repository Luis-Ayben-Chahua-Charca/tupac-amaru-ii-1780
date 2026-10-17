using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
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
        public static MapData Load(MapSpec spec)
        {
            if (spec == null) throw new ArgumentNullException(nameof(spec));
            if (spec.Width <= 0 || spec.Height <= 0)
                throw new ArgumentException($"El mapa necesita ancho y alto mayores que cero (tiene {spec.Width} × {spec.Height}).", nameof(spec));
            if (spec.Tiles == null || spec.Tiles.Length != spec.Width * spec.Height)
                throw new ArgumentException(
                    $"El mapa de {spec.Width} × {spec.Height} necesita {spec.Width * spec.Height} casillas.", nameof(spec));

            var grid = new MapGrid(spec.Width, spec.Height, spec.Tiles[0].Terrain);
            for (int i = 0; i < spec.Tiles.Length; i++)
                Apply(grid.Tiles[i], spec.Tiles[i]);
            RoadNetwork.RecomputeAll(grid);

            return new MapData(grid, spec.PlazaDeArmas.ToHex(), BuildSettlements(spec.Settlements));
        }

        private static List<Settlement> BuildSettlements(SettlementSpec[] specs)
        {
            var settlements = new List<Settlement>(specs.Length);
            foreach (SettlementSpec data in specs)
                settlements.Add(new Settlement(new SettlementId(data.Id), data.NameKey, data.IsIndestructible));
            return settlements;
        }

        private static void Apply(Tile tile, TileSpec data)
        {
            if (data.WoodStockQuarters < 0)
                throw new ArgumentException($"La casilla {tile.Coord} tiene stock de madera negativo.");

            tile.Terrain = data.Terrain;
            tile.Relief = data.Relief;
            tile.Cover = data.Cover;
            tile.WoodStock = Fixed4.FromQuarters(data.WoodStockQuarters);
            tile.Resource = string.IsNullOrEmpty(data.ResourceId)
                ? null
                : new ResourceNode(data.ResourceId, Fixed4.FromQuarters(data.ResourceStockQuarters));
            tile.Road = data.Road;
            tile.RiverMask = RiverMask.FromBits(data.RiverBits);
            tile.DefenseBonus = data.DefenseBonus;
            tile.SettlementId = string.IsNullOrEmpty(data.SettlementId) ? (SettlementId?)null : new SettlementId(data.SettlementId);
            tile.Zone = data.Zone;
            tile.Building = string.IsNullOrEmpty(data.BuildingId) ? null : new Building(data.BuildingId);
        }
    }
}
