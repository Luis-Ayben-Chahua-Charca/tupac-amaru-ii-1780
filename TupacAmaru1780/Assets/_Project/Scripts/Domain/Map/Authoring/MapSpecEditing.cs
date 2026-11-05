using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map.Authoring
{
    /// <summary>
    /// Funciones puras del editor de mapa sobre <see cref="MapSpec"/> y <see cref="TileSpec"/>: elegir las casillas
    /// de un pincel, pintar una capa, escribir un río simétrico con su regla, colocar la Plaza de Armas y redimensionar.
    /// La ventana del editor solo las llama (decisión 22-10), así se prueban con <c>dotnet test</c> y no solo a mano.
    /// Las casillas se indexan por <c>fila × ancho + columna</c>. Es código de edición: no forma parte de las reglas
    /// de partida. Ver 11_TDD §6.21.
    /// </summary>
    public static class MapSpecEditing
    {
        public const string PlazaOutsideMap = "plaza.outsideMap";

        /// <summary>Índices de las casillas del mapa a distancia hexagonal ≤ <paramref name="radius"/> del centro (0 = una casilla).</summary>
        public static void BrushIndices(int width, int height, OffsetCoord center, int radius, List<int> result)
        {
            if (radius < 0) throw new ArgumentOutOfRangeException(nameof(radius), "El radio del pincel no puede ser negativo.");
            result.Clear();

            HexCoord origin = center.ToHex();
            for (int row = 0; row < height; row++)
            for (int col = 0; col < width; col++)
            {
                if (origin.DistanceTo(new OffsetCoord(col, row).ToHex()) <= radius)
                    result.Add(row * width + col);
            }
        }

        /// <summary>
        /// Aplica el pincel a las casillas indicadas cambiando solo su capa. Una casilla de agua solo admite la capa de
        /// terreno (<see cref="TerrainLayerRules"/>): las otras capas se rechazan con razón, y pintar un terreno de agua
        /// limpia las capas incompatibles de la casilla (camino, recurso, bosque, relieve, edificio, pueblo, ríos de sus
        /// aristas en las dos casillas y la Plaza de Armas), todo en una sola llamada. Borrar una capa siempre se puede, salvo el recurso
        /// de una casilla con un edificio que lo pide: con <paramref name="resourceRules"/> el pincel de recurso lo rechaza con su razón (#149).
        /// </summary>
        public static BrushResult Apply(
            TileSpec[] tiles,
            int width,
            int height,
            IReadOnlyList<int> indices,
            TileBrush brush,
            TerrainLayerRules rules,
            ref OffsetCoord? plaza,
            ResourceBrushRules resourceRules = null)
        {
            var result = new BrushResult();
            for (int i = 0; i < indices.Count; i++)
            {
                int index = indices[i];
                if (brush.Layer == BrushLayer.Terrain)
                {
                    PaintTerrain(tiles, width, height, index, brush.TerrainId, rules, ref plaza, result);
                }
                else
                {
                    if (brush.Layer == BrushLayer.Resource && resourceRules != null)
                    {
                        ValidationResult guarded = resourceRules.CanSetResource(tiles[index], brush.ResourceId);
                        if (!guarded.IsValid)
                        {
                            result.Reject(guarded.ReasonKey);
                            continue;
                        }
                    }
                    if (PaintsLayer(brush, out MapLayer layer))
                    {
                        ValidationResult allowed = rules.CanHold(tiles[index].Terrain, layer);
                        if (!allowed.IsValid)
                        {
                            result.Reject(allowed.ReasonKey);
                            continue;
                        }
                    }
                    WriteLayer(tiles, index, brush);
                }
                result.Painted++;
            }
            return result;
        }

        // El pincel pone una capa (no la borra): relieve distinto de plano, cobertura, recurso o camino.
        private static bool PaintsLayer(TileBrush brush, out MapLayer layer)
        {
            switch (brush.Layer)
            {
                case BrushLayer.Relief: layer = MapLayer.Relief; return brush.Relief != Relief.Flat;
                case BrushLayer.Cover: layer = MapLayer.Cover; return brush.Cover != CoverType.None;
                case BrushLayer.Resource: layer = MapLayer.Resource; return !string.IsNullOrEmpty(brush.ResourceId);
                case BrushLayer.Road: layer = MapLayer.Road; return brush.Road != RoadLevel.None;
                case BrushLayer.Defense: layer = MapLayer.Defense; return brush.DefenseBonus != 0;
                default: layer = default; return false;
            }
        }

        private static void WriteLayer(TileSpec[] tiles, int index, TileBrush brush)
        {
            switch (brush.Layer)
            {
                case BrushLayer.Relief: tiles[index].Relief = brush.Relief; break;
                case BrushLayer.Cover:
                    tiles[index].Cover = brush.Cover;
                    tiles[index].WoodStockQuarters = brush.WoodStockQuarters;
                    break;
                case BrushLayer.Resource: tiles[index].ResourceId = brush.ResourceId; break;
                case BrushLayer.Road: tiles[index].Road = brush.Road; break;
                case BrushLayer.Defense: tiles[index].DefenseBonus = brush.DefenseBonus; break;
                default: throw new ArgumentOutOfRangeException(nameof(brush), "Capa de pincel desconocida.");
            }
        }

        private static void PaintTerrain(
            TileSpec[] tiles, int width, int height, int index, string terrainId, TerrainLayerRules rules,
            ref OffsetCoord? plaza, BrushResult result)
        {
            if (rules.IsWater(terrainId)) CleanForWater(tiles, width, height, index, ref plaza, result);
            tiles[index].Terrain = terrainId;
        }

        // Quita lo que una casilla de agua no admite. Los ríos se apagan con TrySetRiver (los dos bits) y los caminos
        // solo guardan su nivel: la RoadMask de las vecinas se recalcula al cargar con RoadNetwork.
        private static void CleanForWater(
            TileSpec[] tiles, int width, int height, int index, ref OffsetCoord? plaza, BrushResult result)
        {
            var coord = new OffsetCoord(index % width, index / width);
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                if ((tiles[index].RiverBits & (1 << direction)) == 0) continue;
                TrySetRiver(tiles, width, height, coord, direction, false, null);
                result.RemovedRivers++;
            }

            if (tiles[index].Road != RoadLevel.None) { tiles[index].Road = RoadLevel.None; result.RemovedRoads++; }
            if (!string.IsNullOrEmpty(tiles[index].ResourceId)) { tiles[index].ResourceId = string.Empty; result.RemovedResources++; }
            if (tiles[index].Cover != CoverType.None || tiles[index].WoodStockQuarters != 0)
            {
                tiles[index].Cover = CoverType.None;
                tiles[index].WoodStockQuarters = 0;
                result.RemovedCovers++;
            }
            if (tiles[index].Relief != Relief.Flat) { tiles[index].Relief = Relief.Flat; result.RemovedReliefs++; }
            if (!string.IsNullOrEmpty(tiles[index].BuildingId)) { tiles[index].BuildingId = string.Empty; result.RemovedBuildings++; }
            if (!string.IsNullOrEmpty(tiles[index].SettlementId) || tiles[index].Zone != ZoneKind.None)
            {
                tiles[index].SettlementId = string.Empty;
                tiles[index].Zone = ZoneKind.None;
                result.RemovedSettlements++;
            }
            if (tiles[index].DefenseBonus != 0) { tiles[index].DefenseBonus = 0; result.RemovedDefenses++; }
            if (plaza.HasValue && plaza.Value.Equals(coord))
            {
                plaza = null;
                result.RemovedPlaza = true;
            }
        }

        /// <summary>
        /// Pinta o borra el río de la arista de <paramref name="coord"/> en <paramref name="direction"/> escribiendo el bit
        /// en <b>las dos</b> casillas. Pintar aplica <see cref="RiverRules"/> y devuelve la razón si no se puede; borrar
        /// siempre se puede y apaga ambos bits.
        /// </summary>
        public static ValidationResult TrySetRiver(
            TileSpec[] tiles, int width, int height, OffsetCoord coord, int direction, bool paint, RiverRules rules)
        {
            HexDirections.Validate(direction);
            if (!TryIndex(width, height, coord, out int index)) return ValidationResult.Fail(RiverRules.OutsideMap);

            OffsetCoord neighborCoord = OffsetCoord.FromHex(coord.ToHex().Neighbor(direction));
            bool hasNeighbor = TryIndex(width, height, neighborCoord, out int neighbor);
            if (paint)
            {
                if (!hasNeighbor) return ValidationResult.Fail(RiverRules.OutsideMap);
                ValidationResult allowed = rules.CanHaveRiver(
                    tiles[index].Terrain, tiles[index].Relief, tiles[neighbor].Terrain, tiles[neighbor].Relief);
                if (!allowed.IsValid) return allowed;
            }

            int opposite = HexDirections.Opposite(direction);
            tiles[index].RiverBits = WithBit(tiles[index].RiverBits, direction, paint);
            if (hasNeighbor) tiles[neighbor].RiverBits = WithBit(tiles[neighbor].RiverBits, opposite, paint);
            return ValidationResult.Ok;
        }

        /// <summary>
        /// Comprueba que la Plaza de Armas se pueda colocar en la casilla: dentro del mapa y fuera del agua. El editor
        /// la mueve, no crea otra.
        /// </summary>
        public static ValidationResult TryPlacePlaza(
            TileSpec[] tiles, int width, int height, OffsetCoord target, TerrainLayerRules rules)
        {
            if (!TryIndex(width, height, target, out int index)) return ValidationResult.Fail(PlazaOutsideMap);
            return rules.CanHold(tiles[index].Terrain, MapLayer.Plaza);
        }

        /// <summary>
        /// Cambia el tamaño del mapa conservando las casillas por columna y fila; las nuevas se rellenan con
        /// <paramref name="fillTerrain"/>. La Plaza de Armas y las posiciones iniciales se conservan si siguen dentro;
        /// si no, se quitan.
        /// </summary>
        public static MapSpec Resize(MapSpec spec, int newWidth, int newHeight, string fillTerrain)
        {
            if (spec == null) throw new ArgumentNullException(nameof(spec));
            if (spec.Tiles == null || spec.Tiles.Length != spec.Width * spec.Height)
                throw new ArgumentException(
                    $"El mapa dice tener {spec.Width} × {spec.Height} casillas pero guarda {spec.Tiles?.Length ?? 0}.", nameof(spec));
            if (newWidth <= 0 || newHeight <= 0)
                throw new ArgumentOutOfRangeException(nameof(newWidth), "El tamaño del mapa debe ser mayor que cero.");
            if (string.IsNullOrEmpty(fillTerrain))
                throw new ArgumentException("Se necesita un terreno de relleno.", nameof(fillTerrain));

            var tiles = new TileSpec[newWidth * newHeight];
            for (int row = 0; row < newHeight; row++)
            for (int col = 0; col < newWidth; col++)
            {
                bool existed = col < spec.Width && row < spec.Height;
                tiles[row * newWidth + col] = existed
                    ? spec.Tiles[row * spec.Width + col]
                    : new TileSpec { Terrain = fillTerrain };
            }

            OffsetCoord? plaza = spec.PlazaDeArmas;
            if (plaza.HasValue && !TryIndex(newWidth, newHeight, plaza.Value, out _)) plaza = null;
            var spawns = new List<SpawnSpec>(spec.Spawns.Length);
            foreach (SpawnSpec spawn in spec.Spawns)
                if (TryIndex(newWidth, newHeight, spawn.Position, out _)) spawns.Add(spawn);

            return new MapSpec(newWidth, newHeight, tiles, plaza, spec.Settlements, spawns.ToArray());
        }

        private static bool TryIndex(int width, int height, OffsetCoord coord, out int index)
        {
            bool inside = coord.Col >= 0 && coord.Col < width && coord.Row >= 0 && coord.Row < height;
            index = inside ? coord.Row * width + coord.Col : -1;
            return inside;
        }

        private static int WithBit(int bits, int direction, bool on) => on ? bits | (1 << direction) : bits & ~(1 << direction);
    }
}
