using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Comprueba un mapa cargado y devuelve todos sus errores a la vez, cada uno con su casilla (TC-MAP-11).
    /// Lo usa el editor de mapa. Comprueba: que exista la Plaza de Armas y esté dentro de la zona del Cusco, camino transitable entre dos
    /// pueblos, edificios que pasan <see cref="PlacementValidator"/>, <c>RiverMask</c> simétrica y sin aristas hacia
    /// fuera del mapa (TC-MAP-15), ríos solo donde lo permiten el terreno y el relieve (TC-MAP-17) y concordancia entre
    /// pueblo y tipo de zona, cupos no negativos y posiciones iniciales (con id, dentro del mapa, fuera del agua y una
    /// sola unidad por casilla, I23; y, si se da la tabla de bandos, un id que su bando pueda tener). Ver 11_TDD §5.4.
    /// </summary>
    public sealed class MapValidator
    {
        private readonly PlacementValidator _placement;
        private readonly Dictionary<string, BuildingRules> _buildings = new Dictionary<string, BuildingRules>();
        private readonly Dictionary<string, TerrainRules> _terrains = new Dictionary<string, TerrainRules>();
        private readonly RiverRules _rivers;
        private readonly TerrainLayerRules _layers;
        private readonly SpawnSideRules _spawnSides;

        /// <param name="spawnSides">Tabla de bando por id; si es <c>null</c> no se comprueba el bando de las posiciones.</param>
        public MapValidator(
            PlacementValidator placement,
            IEnumerable<BuildingRules> buildings,
            IEnumerable<TerrainRules> terrains,
            RiverRules rivers,
            SpawnSideRules spawnSides = null)
        {
            _spawnSides = spawnSides;
            _placement = placement ?? throw new ArgumentNullException(nameof(placement));
            _rivers = rivers ?? throw new ArgumentNullException(nameof(rivers));
            foreach (BuildingRules rules in buildings ?? throw new ArgumentNullException(nameof(buildings)))
                _buildings[rules.Id] = rules;
            var terrainList = new List<TerrainRules>(terrains ?? throw new ArgumentNullException(nameof(terrains)));
            foreach (TerrainRules rules in terrainList)
                _terrains[rules.Id] = rules;
            _layers = new TerrainLayerRules(terrainList);
        }

        /// <param name="routeFrom">Pueblo de origen de la ruta de prueba (Tungasuca).</param>
        /// <param name="routeTo">Pueblo de destino de la ruta de prueba (el Cusco).</param>
        /// <param name="plazaSettlement">Pueblo donde debe estar la Plaza de Armas (el Cusco): es un dato distinto de la ruta.</param>
        public IReadOnlyList<MapIssue> Validate(
            MapData map, SettlementId routeFrom, SettlementId routeTo, SettlementId plazaSettlement)
        {
            if (map == null) throw new ArgumentNullException(nameof(map));

            var issues = new List<MapIssue>();
            CheckPlaza(map, plazaSettlement, issues);
            CheckRoute(map, routeFrom, routeTo, issues);
            CheckSettlements(map, issues);
            CheckSpawns(map, issues);
            for (int i = 0; i < map.Grid.Count; i++)
            {
                Tile tile = map.Grid.Tiles[i];
                CheckZone(tile, issues);
                CheckWaterLayers(map, tile, issues);
                CheckResourceTerrain(tile, issues);
                CheckBuilding(tile, issues);
                CheckRiver(map.Grid, tile, issues);
            }
            return issues;
        }

        private static void CheckPlaza(MapData map, SettlementId plazaSettlement, List<MapIssue> issues)
        {
            if (!map.PlazaDeArmas.HasValue)
            {
                issues.Add(new MapIssue(MapIssueKind.PlazaMissing, null, null, "El mapa no tiene Plaza de Armas."));
                return;
            }
            if (!map.TryGetSettlement(plazaSettlement, out _))
            {
                issues.Add(new MapIssue(MapIssueKind.SettlementMissing, null, null,
                    $"No existe el pueblo '{plazaSettlement}' donde debe estar la Plaza de Armas."));
                return;
            }

            HexCoord plaza = map.PlazaDeArmas.Value;
            if (map.IsInZone(plaza, plazaSettlement)) return;
            issues.Add(new MapIssue(MapIssueKind.PlazaOutsideCuscoZone, plaza, null,
                $"La Plaza de Armas {Format(plaza)} debe estar dentro de la zona de '{plazaSettlement}'."));
        }

        private void CheckRoute(MapData map, SettlementId from, SettlementId to, List<MapIssue> issues)
        {
            bool missing = false;
            foreach (SettlementId id in new[] { from, to })
            {
                if (map.TryGetSettlement(id, out _)) continue;
                issues.Add(new MapIssue(MapIssueKind.SettlementMissing, null, null, $"No existe el pueblo '{id}' en el mapa."));
                missing = true;
            }
            if (missing || HasPassableRoute(map, map.GetSettlement(from), map.GetSettlement(to))) return;

            issues.Add(new MapIssue(MapIssueKind.NoRoute, null, null,
                $"No hay camino transitable de '{from}' a '{to}': las lagunas lo cortan."));
        }

        // Búsqueda en anchura sobre las casillas de terreno transitable, desde todas las del pueblo de origen.
        private bool HasPassableRoute(MapData map, Settlement from, Settlement to)
        {
            MapGrid grid = map.Grid;
            var visited = new bool[grid.Count];
            var queue = new Queue<int>();
            foreach (HexCoord coord in from.Zone)
            {
                grid.TryGetIndex(coord, out int index);
                if (!IsPassable(grid.Tiles[index]) || visited[index]) continue;
                visited[index] = true;
                queue.Enqueue(index);
            }

            var target = new HashSet<HexCoord>(to.Zone);
            while (queue.Count > 0)
            {
                Tile tile = grid.Tiles[queue.Dequeue()];
                if (target.Contains(tile.Coord)) return true;
                for (int direction = 0; direction < HexDirections.Count; direction++)
                {
                    if (!grid.TryGetIndex(tile.Coord.Neighbor(direction), out int neighbor) || visited[neighbor]) continue;
                    if (!IsPassable(grid.Tiles[neighbor])) continue;
                    visited[neighbor] = true;
                    queue.Enqueue(neighbor);
                }
            }
            return false;
        }

        private bool IsPassable(Tile tile)
        {
            if (!_terrains.TryGetValue(tile.Terrain, out TerrainRules rules))
                throw new ArgumentException($"No hay reglas para el terreno '{tile.Terrain}'.");
            return !rules.IsImpassable;
        }

        private static void CheckSettlements(MapData map, List<MapIssue> issues)
        {
            foreach (Settlement settlement in map.Settlements)
            {
                if (settlement.NeutralQuota >= 0) continue;
                issues.Add(new MapIssue(MapIssueKind.NegativeQuota, null, null,
                    $"El pueblo '{settlement.Id}' tiene cupo negativo ({settlement.NeutralQuota})."));
            }
        }

        // Una unidad por casilla (I23); caballo y animal de carga son marcadores y no cuentan. Se informa una vez por casilla.
        private void CheckSpawns(MapData map, List<MapIssue> issues)
        {
            var unitsAt = new Dictionary<HexCoord, int>();
            var overlapped = new List<HexCoord>();
            foreach (SpawnSpec spawn in map.Spawns)
            {
                HexCoord coord = spawn.Position.ToHex();
                if (string.IsNullOrEmpty(spawn.UnitId))
                {
                    issues.Add(new MapIssue(MapIssueKind.SpawnWithoutId, coord, null,
                        $"La posición inicial de la casilla {Format(coord)} no dice qué unidad es."));
                    continue;
                }
                if (_spawnSides != null) CheckSpawnSide(spawn, coord, issues);
                if (!map.Grid.TryGet(coord, out Tile tile))
                {
                    issues.Add(new MapIssue(MapIssueKind.SpawnOutsideMap, coord, null,
                        $"La posición inicial '{spawn.UnitId}' {Format(coord)} está fuera del mapa."));
                    continue;
                }
                if (_layers.IsWater(tile.Terrain)) AddLayerIssue(tile, MapLayer.Spawn, issues);
                if (UnitIds.IsMarker(spawn.UnitId)) continue;

                unitsAt.TryGetValue(coord, out int count);
                unitsAt[coord] = count + 1;
                if (count == 1) overlapped.Add(coord);
            }
            foreach (HexCoord coord in overlapped)
            {
                issues.Add(new MapIssue(MapIssueKind.SpawnOverlap, coord, null,
                    $"Hay {unitsAt[coord]} unidades en la casilla {Format(coord)}: solo cabe una por casilla."));
            }
        }

        private void CheckSpawnSide(SpawnSpec spawn, HexCoord coord, List<MapIssue> issues)
        {
            ValidationResult result = _spawnSides.CanSpawn(spawn.Side, spawn.UnitId);
            if (result.IsValid) return;

            string detail;
            switch (result.ReasonKey)
            {
                case SpawnSideRules.WrongSide: detail = $"no es del bando {(spawn.Side == Faction.Rebel ? "rebelde" : "realista")}"; break;
                case SpawnSideRules.NotAllowed: detail = "no se coloca como posición inicial (llega por evento)"; break;
                default: detail = "no está en la tabla de unidades"; break;
            }
            issues.Add(new MapIssue(MapIssueKind.SpawnNotAllowed, coord, null,
                $"La posición inicial '{spawn.UnitId}' {Format(coord)} {detail}."));
        }

        private static void CheckZone(Tile tile, List<MapIssue> issues)
        {
            bool hasSettlement = tile.SettlementId.HasValue;
            bool hasZone = tile.Zone != ZoneKind.None;
            if (hasSettlement == hasZone) return;

            string detail = hasSettlement
                ? $"pertenece al pueblo '{tile.SettlementId.Value}' pero no tiene tipo de zona"
                : $"tiene zona {tile.Zone} pero no pertenece a ningún pueblo";
            issues.Add(new MapIssue(MapIssueKind.ZoneInconsistent, tile.Coord, null, $"La casilla {Format(tile.Coord)} {detail}."));
        }

        // Una casilla de agua solo admite terreno (decisión 22-10); los ríos los revisa CheckRiver.
        private void CheckWaterLayers(MapData map, Tile tile, List<MapIssue> issues)
        {
            if (!_layers.IsWater(tile.Terrain)) return;

            if (tile.Relief != Relief.Flat) AddLayerIssue(tile, MapLayer.Relief, issues);
            if (tile.Road != RoadLevel.None) AddLayerIssue(tile, MapLayer.Road, issues);
            if (tile.Resource != null) AddLayerIssue(tile, MapLayer.Resource, issues);
            if (tile.Cover != CoverType.None || tile.WoodStock != Fixed4.Zero) AddLayerIssue(tile, MapLayer.Cover, issues);
            if (tile.Building != null || tile.Construction != null) AddLayerIssue(tile, MapLayer.Building, issues);
            if (tile.SettlementId.HasValue || tile.Zone != ZoneKind.None) AddLayerIssue(tile, MapLayer.Settlement, issues);
            if (map.PlazaDeArmas.HasValue && map.PlazaDeArmas.Value == tile.Coord) AddLayerIssue(tile, MapLayer.Plaza, issues);
            if (tile.DefenseBonus != 0) AddLayerIssue(tile, MapLayer.Defense, issues);
        }

        // Un terreno con rejectsResource (Ciudad/pueblo, decisión 26-11) no admite recurso; el agua ya lo informa CheckWaterLayers.
        private void CheckResourceTerrain(Tile tile, List<MapIssue> issues)
        {
            if (tile.Resource == null || _layers.IsWater(tile.Terrain) || !_layers.RejectsResource(tile.Terrain)) return;

            issues.Add(new MapIssue(MapIssueKind.ResourceNotAllowedOnTerrain, tile.Coord, null,
                $"La casilla {Format(tile.Coord)} es de terreno '{tile.Terrain}' y no admite recurso: bórralo o cambia el terreno.",
                MapLayer.Resource));
        }

        private static void AddLayerIssue(Tile tile, MapLayer layer, List<MapIssue> issues)
        {
            issues.Add(new MapIssue(MapIssueKind.LayerNotAllowedOnWater, tile.Coord, null,
                $"La casilla {Format(tile.Coord)} es agua y no admite {TerrainLayerRules.Describe(layer)}.", layer));
        }

        private void CheckBuilding(Tile tile, List<MapIssue> issues)
        {
            if (tile.Building == null || _layers.IsWater(tile.Terrain)) return; // en el agua ya lo informa CheckWaterLayers

            string id = tile.Building.DefinitionId;
            if (!_buildings.TryGetValue(id, out BuildingRules rules))
            {
                issues.Add(new MapIssue(MapIssueKind.BuildingWithoutDefinition, tile.Coord, null,
                    $"El edificio '{id}' de la casilla {Format(tile.Coord)} no tiene definición."));
                return;
            }

            // La colocación se valida sobre una copia sin el edificio: si no, siempre saldría "casilla ocupada".
            var bare = new Tile(tile.Coord, tile.Terrain) { Relief = tile.Relief, Cover = tile.Cover, Resource = tile.Resource };
            ValidationResult result = _placement.CanPlace(rules, bare);
            if (result.IsValid) return;

            issues.Add(new MapIssue(MapIssueKind.BuildingNotAllowed, tile.Coord, null,
                $"El edificio '{id}' no se puede colocar en {Format(tile.Coord)}: {result.ReasonKey}."));
        }

        private void CheckRiver(MapGrid grid, Tile tile, List<MapIssue> issues)
        {
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                if (!tile.RiverMask.Has(direction)) continue;

                HexCoord neighbor = tile.Coord.Neighbor(direction);
                if (!grid.TryGet(neighbor, out Tile other))
                {
                    issues.Add(new MapIssue(MapIssueKind.RiverOutsideMap, tile.Coord, null,
                        $"El río de {Format(tile.Coord)} (arista {direction}) da hacia fuera del mapa."));
                }
                else
                {
                    bool symmetric = other.RiverMask.Has(HexDirections.Opposite(direction));
                    if (!symmetric)
                    {
                        issues.Add(new MapIssue(MapIssueKind.RiverAsymmetric, tile.Coord, neighbor,
                            $"El río entre {Format(tile.Coord)} y {Format(neighbor)} no es simétrico: falta el bit en la segunda casilla."));
                    }

                    // Una arista simétrica se revisa una sola vez (desde la casilla de menor índice).
                    grid.TryGetIndex(tile.Coord, out int tileIndex);
                    grid.TryGetIndex(neighbor, out int neighborIndex);
                    if (!symmetric || tileIndex < neighborIndex) CheckRiverAllowed(tile, other, issues);
                }
            }
        }

        private void CheckRiverAllowed(Tile tile, Tile other, List<MapIssue> issues)
        {
            ValidationResult result = _rivers.CanHaveRiver(tile.Terrain, tile.Relief, other.Terrain, other.Relief);
            if (result.IsValid) return;

            issues.Add(new MapIssue(MapIssueKind.RiverNotAllowed, tile.Coord, other.Coord,
                $"El río entre {Format(tile.Coord)} y {Format(other.Coord)} no está permitido: {result.ReasonKey}."));
        }

        private static string Format(HexCoord coord) => OffsetCoord.FromHex(coord).ToString();
    }
}
