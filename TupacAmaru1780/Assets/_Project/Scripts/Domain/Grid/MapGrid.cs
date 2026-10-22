using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Rectángulo de casillas <see cref="Width"/> × <see cref="Height"/> guardado en un arreglo plano
    /// indexado por coordenada offset "odd-r". Ver 11_Arquitectura_Tecnica_TDD §5.1.
    /// </summary>
    public sealed class MapGrid
    {
        private readonly Tile[] _tiles;

        public int Width { get; }
        public int Height { get; }
        public int Count => _tiles.Length;

        /// <summary>Todas las casillas, fila por fila.</summary>
        public IReadOnlyList<Tile> Tiles => _tiles;

        public MapGrid(int width, int height, string defaultTerrain)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width), "El ancho debe ser mayor que cero.");
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height), "El alto debe ser mayor que cero.");
            if (string.IsNullOrEmpty(defaultTerrain))
                throw new ArgumentException("Se necesita un terreno por defecto.", nameof(defaultTerrain));

            Width = width;
            Height = height;
            _tiles = new Tile[width * height];
            for (int row = 0; row < height; row++)
            for (int col = 0; col < width; col++)
                _tiles[row * width + col] = new Tile(new OffsetCoord(col, row).ToHex(), defaultTerrain);
        }

        public bool Contains(HexCoord coord) => TryIndex(coord, out _);

        /// <summary>Índice de la casilla en <see cref="Tiles"/>; falso si está fuera del rectángulo. Para algoritmos sin asignaciones (A*).</summary>
        public bool TryGetIndex(HexCoord coord, out int index) => TryIndex(coord, out index);

        public bool TryGet(HexCoord coord, out Tile tile)
        {
            if (TryIndex(coord, out int index))
            {
                tile = _tiles[index];
                return true;
            }
            tile = null;
            return false;
        }

        public Tile Get(HexCoord coord)
        {
            if (!TryGet(coord, out Tile tile))
                throw new ArgumentOutOfRangeException(nameof(coord), $"La casilla {coord} está fuera del mapa.");
            return tile;
        }

        private bool TryIndex(HexCoord coord, out int index)
        {
            OffsetCoord offset = OffsetCoord.FromHex(coord);
            bool inside = offset.Col >= 0 && offset.Col < Width && offset.Row >= 0 && offset.Row < Height;
            index = inside ? offset.Row * Width + offset.Col : -1;
            return inside;
        }
    }
}
