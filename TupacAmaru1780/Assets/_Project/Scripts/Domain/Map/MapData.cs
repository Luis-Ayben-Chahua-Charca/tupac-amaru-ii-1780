using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Mapa del escenario ya cargado: la rejilla de casillas y la Plaza de Armas (una sola casilla
    /// marcada). Pueblos, rutas de patrulla y puntos de aparición se agregan en sprints posteriores.
    /// Ver 11_Arquitectura_Tecnica_TDD §5.4.
    /// </summary>
    public sealed class MapData
    {
        public MapGrid Grid { get; }

        /// <summary>Casilla de la Plaza de Armas; debe estar dentro de la zona del Cusco (lo valida <c>MapValidator</c>).</summary>
        public HexCoord PlazaDeArmas { get; }

        public MapData(MapGrid grid, HexCoord plazaDeArmas)
        {
            Grid = grid ?? throw new ArgumentNullException(nameof(grid));
            if (!grid.Contains(plazaDeArmas))
                throw new ArgumentException($"La Plaza de Armas {plazaDeArmas} está fuera del mapa.", nameof(plazaDeArmas));
            PlazaDeArmas = plazaDeArmas;
        }

        public bool IsInZone(HexCoord coord, ZoneKind zone) =>
            Grid.TryGet(coord, out Tile tile) && tile.Zone == zone;
    }
}
