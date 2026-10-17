using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Descripción completa de un mapa antes de cargarlo: tamaño, casillas fila por fila
    /// (<c>índice = fila × ancho + columna</c>) y la Plaza de Armas.
    /// </summary>
    public sealed class MapSpec
    {
        public int Width { get; }
        public int Height { get; }
        public TileSpec[] Tiles { get; }
        public OffsetCoord PlazaDeArmas { get; }

        public MapSpec(int width, int height, TileSpec[] tiles, OffsetCoord plazaDeArmas)
        {
            Width = width;
            Height = height;
            Tiles = tiles;
            PlazaDeArmas = plazaDeArmas;
        }
    }
}
