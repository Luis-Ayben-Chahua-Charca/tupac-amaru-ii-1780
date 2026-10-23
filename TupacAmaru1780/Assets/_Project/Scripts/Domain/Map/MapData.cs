using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Mapa del escenario ya cargado: la rejilla, la Plaza de Armas (una sola casilla marcada) y los
    /// pueblos. La fuente de verdad de las zonas es la casilla (<c>SettlementId</c> y <c>ZoneKind</c>);
    /// al construirse, <see cref="MapData"/> deriva la zona de cada pueblo (casillas en orden de índice)
    /// la guarnición (spawns realistas dentro de su zona) y la destructibilidad de cada casilla.
    /// Ver 11_Arquitectura_Tecnica_TDD §5.4.
    /// </summary>
    public sealed class MapData
    {
        private readonly Dictionary<SettlementId, Settlement> _byId = new Dictionary<SettlementId, Settlement>();
        private readonly List<Settlement> _settlements = new List<Settlement>();
        private readonly List<SpawnSpec> _spawns = new List<SpawnSpec>();

        public MapGrid Grid { get; }

        /// <summary>
        /// Casilla de la Plaza de Armas: una sola y opcional (<c>null</c> = sin plaza, decisión 22-10). Que exista y que
        /// esté dentro de la zona del Cusco lo valida <c>MapValidator</c>.
        /// </summary>
        public HexCoord? PlazaDeArmas { get; }

        public IReadOnlyList<Settlement> Settlements => _settlements;

        /// <summary>Posiciones iniciales tal como se pintaron, en orden. Se cargan sin validar (lo hace <c>MapValidator</c>).</summary>
        public IReadOnlyList<SpawnSpec> Spawns => _spawns;

        public MapData(
            MapGrid grid, HexCoord? plazaDeArmas, IEnumerable<Settlement> settlements, IEnumerable<SpawnSpec> spawns = null)
        {
            Grid = grid ?? throw new ArgumentNullException(nameof(grid));
            if (plazaDeArmas.HasValue && !grid.Contains(plazaDeArmas.Value))
                throw new ArgumentException($"La Plaza de Armas {plazaDeArmas.Value} está fuera del mapa.", nameof(plazaDeArmas));
            PlazaDeArmas = plazaDeArmas;

            foreach (Settlement settlement in settlements ?? throw new ArgumentNullException(nameof(settlements)))
            {
                if (_byId.ContainsKey(settlement.Id))
                    throw new ArgumentException($"El pueblo '{settlement.Id}' está repetido.", nameof(settlements));
                _byId.Add(settlement.Id, settlement);
                _settlements.Add(settlement);
            }
            if (spawns != null) _spawns.AddRange(spawns);
            DeriveFromTiles();
            DeriveGarrisons();
        }

        public bool TryGetSettlement(SettlementId id, out Settlement settlement) => _byId.TryGetValue(id, out settlement);

        public Settlement GetSettlement(SettlementId id)
        {
            if (!_byId.TryGetValue(id, out Settlement settlement))
                throw new ArgumentException($"No existe el pueblo '{id}'.", nameof(id));
            return settlement;
        }

        /// <summary>Verdadero si la casilla existe y pertenece al pueblo indicado.</summary>
        public bool IsInZone(HexCoord coord, SettlementId settlement) =>
            Grid.TryGet(coord, out Tile tile) && tile.SettlementId.HasValue && tile.SettlementId.Value == settlement;

        private void DeriveFromTiles()
        {
            for (int i = 0; i < Grid.Count; i++)
            {
                Tile tile = Grid.Tiles[i];
                tile.IsDestructible = true;
                if (!tile.SettlementId.HasValue) continue;

                Settlement settlement = GetSettlementOfTile(tile);
                settlement.AddToZone(tile.Coord);
                tile.IsDestructible = !settlement.IsIndestructible;
            }
        }

        // Guarnición = unidades realistas (no marcadores) cuya casilla pertenece al pueblo. Un spawn fuera del mapa
        // o fuera de toda zona no entra en ninguna guarnición.
        private void DeriveGarrisons()
        {
            foreach (SpawnSpec spawn in _spawns)
            {
                if (spawn.Side != SpawnSide.Realist || UnitIds.IsMarker(spawn.UnitId)) continue;
                if (!Grid.TryGet(spawn.Position.ToHex(), out Tile tile) || !tile.SettlementId.HasValue) continue;
                _byId[tile.SettlementId.Value].AddToGarrison(spawn);
            }
        }

        private Settlement GetSettlementOfTile(Tile tile)
        {
            if (!_byId.TryGetValue(tile.SettlementId.Value, out Settlement settlement))
                throw new ArgumentException($"La casilla {tile.Coord} pertenece al pueblo '{tile.SettlementId.Value}', que no existe.");
            return settlement;
        }
    }
}
