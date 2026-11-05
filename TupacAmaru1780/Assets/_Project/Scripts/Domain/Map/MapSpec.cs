using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Descripción completa de un mapa antes de cargarlo: tamaño, casillas fila por fila
    /// (<c>índice = fila × ancho + columna</c>), la Plaza de Armas, los pueblos y las posiciones iniciales.
    /// </summary>
    public sealed class MapSpec
    {
        public int Width { get; }
        public int Height { get; }
        public TileSpec[] Tiles { get; }
        /// <summary>Plaza de Armas: una sola casilla, opcional (<c>null</c> = sin plaza; decisión 22-10).</summary>
        public OffsetCoord? PlazaDeArmas { get; }
        public SettlementSpec[] Settlements { get; }

        /// <summary>Posiciones iniciales: lista única de unidades, líderes y marcadores (decisión 23-10).</summary>
        public SpawnSpec[] Spawns { get; }

        public MapSpec(
            int width, int height, TileSpec[] tiles, OffsetCoord? plazaDeArmas, SettlementSpec[] settlements,
            SpawnSpec[] spawns = null)
        {
            Width = width;
            Height = height;
            Tiles = tiles;
            PlazaDeArmas = plazaDeArmas;
            Settlements = settlements ?? new SettlementSpec[0];
            Spawns = spawns ?? new SpawnSpec[0];
        }
    }
}
