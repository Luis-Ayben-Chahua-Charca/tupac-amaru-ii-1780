using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Casillas de origen y de destino de la prueba de recorrido (TC-MAP-14): el origen es la primera casilla del pueblo de
    /// salida (en orden de índice) y el destino, la Plaza de Armas si está dentro de la zona del pueblo de llegada o, si no, la
    /// primera casilla de esa zona. Así la medida es repetible y apunta al objetivo del juego (tomar la Plaza). Es dato del
    /// escenario: los ids de pueblo los da quien llama (<c>MapEditorSettings</c>). Ver 11_TDD §5.6 y §6.21.
    /// </summary>
    public static class RouteEndpoints
    {
        public static void Resolve(MapData map, SettlementId from, SettlementId to, out HexCoord start, out HexCoord goal)
        {
            if (map == null) throw new ArgumentNullException(nameof(map));

            Settlement origin = Require(map, from);
            Settlement destination = Require(map, to);
            start = origin.Zone[0];
            goal = map.PlazaDeArmas.HasValue && map.IsInZone(map.PlazaDeArmas.Value, to) ? map.PlazaDeArmas.Value : destination.Zone[0];
        }

        private static Settlement Require(MapData map, SettlementId id)
        {
            if (!map.TryGetSettlement(id, out Settlement settlement))
                throw new ArgumentException($"No existe el pueblo '{id}' en el mapa.");
            if (settlement.Zone.Count == 0)
                throw new ArgumentException($"El pueblo '{id}' no tiene casillas: pinta su zona.");
            return settlement;
        }
    }
}
