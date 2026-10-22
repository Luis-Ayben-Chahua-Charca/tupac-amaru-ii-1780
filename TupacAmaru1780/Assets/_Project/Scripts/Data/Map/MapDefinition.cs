using System.Collections.Generic;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using UnityEngine;

namespace TupacAmaru.Data.Map
{
    /// <summary>
    /// Mapa del escenario como ScriptableObject: ancho × alto, casillas por capas, Plaza de Armas y
    /// pueblos (mínimo de US-01). Lo escribe el editor de mapa (US-12). Solo guarda datos; la conversión
    /// al Dominio la hace <see cref="MapLoader"/>. El tamaño real vive en el asset del escenario (D-04):
    /// aquí nace en 0 × 0. <c>spawns[]</c> y <c>referenceImage</c> llegan con US-12 y <c>patrolRoutes[]</c>
    /// con US-20. Ver 11_Arquitectura_Tecnica_TDD §4.1.
    /// </summary>
    [CreateAssetMenu(fileName = "MapDefinition", menuName = "Tupac Amaru/Map Definition")]
    public sealed class MapDefinition : ScriptableObject
    {
        [SerializeField] private int _width;
        [SerializeField] private int _height;

        [Tooltip("Casillas fila por fila: índice = fila × ancho + columna.")]
        [SerializeField] private TileSpec[] _tiles = new TileSpec[0];

        [Tooltip("Plaza de Armas: una sola casilla, opcional. Sin marcar = el mapa no tiene plaza.")]
        [SerializeField] private bool _hasPlaza;
        [SerializeField] private int _plazaCol;
        [SerializeField] private int _plazaRow;

        [SerializeField] private SettlementSpec[] _settlements = new SettlementSpec[0];

        public int Width => _width;
        public int Height => _height;
        public TileSpec[] Tiles => _tiles;
        public SettlementSpec[] Settlements => _settlements;

        public MapSpec ToSpec() =>
            new MapSpec(_width, _height, _tiles, _hasPlaza ? new OffsetCoord(_plazaCol, _plazaRow) : (OffsetCoord?)null, _settlements);

        /// <param name="resourceRules">Reglas de recurso (de <c>ResourceNodeDefinition.ToRules()</c>).</param>
        public MapData ToMapData(IEnumerable<ResourceRules> resourceRules) => MapLoader.Load(ToSpec(), resourceRules);
    }
}
