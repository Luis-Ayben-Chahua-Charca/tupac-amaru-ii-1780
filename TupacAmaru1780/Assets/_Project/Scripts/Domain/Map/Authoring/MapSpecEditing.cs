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

        /// <summary>Aplica el pincel a las casillas indicadas cambiando solo su capa.</summary>
        public static void Apply(TileSpec[] tiles, IReadOnlyList<int> indices, TileBrush brush)
        {
            for (int i = 0; i < indices.Count; i++)
            {
                int index = indices[i];
                switch (brush.Layer)
                {
                    case BrushLayer.Terrain: tiles[index].Terrain = brush.TerrainId; break;
                    case BrushLayer.Relief: tiles[index].Relief = brush.Relief; break;
                    case BrushLayer.Cover:
                        tiles[index].Cover = brush.Cover;
                        tiles[index].WoodStockQuarters = brush.WoodStockQuarters;
                        break;
                    case BrushLayer.Resource: tiles[index].ResourceId = brush.ResourceId; break;
                    case BrushLayer.Road: tiles[index].Road = brush.Road; break;
                    default: throw new ArgumentOutOfRangeException(nameof(brush), "Capa de pincel desconocida.");
                }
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

        /// <summary>Comprueba que la Plaza de Armas se pueda colocar en la casilla (dentro del mapa). El editor la mueve, no crea otra.</summary>
        public static ValidationResult TryPlacePlaza(int width, int height, OffsetCoord target) =>
            TryIndex(width, height, target, out _) ? ValidationResult.Ok : ValidationResult.Fail(PlazaOutsideMap);

        /// <summary>
        /// Cambia el tamaño del mapa conservando las casillas por columna y fila; las nuevas se rellenan con
        /// <paramref name="fillTerrain"/>. La Plaza de Armas se conserva si sigue dentro; si no, se quita.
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
            return new MapSpec(newWidth, newHeight, tiles, plaza, spec.Settlements);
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
