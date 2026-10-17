using TupacAmaru.Domain.Map;
using UnityEngine;

namespace TupacAmaru.Data.Map
{
    /// <summary>
    /// Mapa del escenario como ScriptableObject: ancho × alto, casillas por capas y Plaza de Armas.
    /// Lo escribe el editor de mapa (US-12). Solo guarda datos; la conversión al Dominio la hace
    /// <see cref="MapLoader"/>. Pueblos, rutas de patrulla y puntos de aparición se agregan después.
    /// Ver 11_Arquitectura_Tecnica_TDD §4.1.
    /// </summary>
    [CreateAssetMenu(fileName = "MapDefinition", menuName = "Tupac Amaru/Map Definition")]
    public sealed class MapDefinition : ScriptableObject
    {
        [SerializeField] private int _width = 30;
        [SerializeField] private int _height = 15;

        [Tooltip("Casillas fila por fila: índice = fila × ancho + columna.")]
        [SerializeField] private TileSpec[] _tiles = new TileSpec[0];

        [SerializeField] private int _plazaCol;
        [SerializeField] private int _plazaRow;

        public int Width => _width;
        public int Height => _height;
        public TileSpec[] Tiles => _tiles;

        public MapSpec ToSpec() =>
            new MapSpec(_width, _height, _tiles, new TupacAmaru.Domain.Grid.OffsetCoord(_plazaCol, _plazaRow));

        public MapData ToMapData() => MapLoader.Load(ToSpec());
    }
}
