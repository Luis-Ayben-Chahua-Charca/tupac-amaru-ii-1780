using System;
using System.Collections.Generic;
using TupacAmaru.Data.Buildings;
using TupacAmaru.Data.Config;
using TupacAmaru.Data.Map;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Presentation.Config;
using UnityEngine;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// Ajustes del editor de mapa (solo de editor): las definiciones que usa la ventana, con referencias explícitas
    /// (sin buscar en el <c>AssetDatabase</c>), y los datos del escenario para la validación y la prueba de recorrido.
    /// Así otro escenario puede tener otra ruta de prueba sin tocar el código. Ver 11_TDD §6.21.
    /// </summary>
    [CreateAssetMenu(fileName = "MapEditorSettings", menuName = "Tupac Amaru/Editor/Map Editor Settings")]
    public sealed class MapEditorSettings : ScriptableObject
    {
        [Header("Definiciones")]
        [Tooltip("Para el radio del hexágono (HexRadius): el editor dibuja con el mismo tamaño que el juego.")]
        [SerializeField] private GridVisualSettings _gridSettings;

        [Tooltip("Solo la sección de reglas de relieve por ahora.")]
        [SerializeField] private GameBalanceConfig _balanceConfig;

        [SerializeField] private TerrainDefinition[] _terrains = new TerrainDefinition[0];
        [SerializeField] private ResourceNodeDefinition[] _resources = new ResourceNodeDefinition[0];
        [SerializeField] private BuildingDefinition[] _buildings = new BuildingDefinition[0];

        [Header("Posiciones iniciales")]
        [Tooltip(
            "Tabla PROVISIONAL de bando por id (decisión 23-10): qué bando puede colocar cada unidad, líder o marcador. " +
            "Se reemplaza en US-04 por UnitDefinition.faction. 'Allowed As Spawn' apagado = no se coloca al inicio (Avilés llega por evento).")]
        [SerializeField] private SpawnUnitRule[] _spawnUnits = DefaultSpawnUnits();

        [Header("Escenario")]
        [Tooltip("Id del pueblo de origen de la ruta de prueba, p. ej. tungasuca.")]
        [SerializeField] private string _probeFrom;

        [Tooltip("Id del pueblo de destino de la ruta de prueba, p. ej. cusco.")]
        [SerializeField] private string _probeTo;

        [Tooltip("Id del pueblo donde debe estar la Plaza de Armas, p. ej. cusco. Es un dato aparte de la ruta de prueba.")]
        [SerializeField] private string _plazaSettlement;

        [Tooltip("Movimientos con los que se mide la prueba de recorrido, p. ej. 2 y 3.")]
        [SerializeField] private int[] _probeMovements = new int[0];

        [Tooltip("Objetivo de la prueba de recorrido: turnos mínimos (TC-MAP-14: 7). 0 = sin objetivo.")]
        [SerializeField] private int _probeMinTurns;

        [Tooltip("Objetivo de la prueba de recorrido: turnos máximos (TC-MAP-14: 10).")]
        [SerializeField] private int _probeMaxTurns;

        [Header("Imagen de referencia (solo editor)")]
        [Tooltip("Imagen de fondo para calcar el corredor (un mapa histórico o un boceto). No entra al build.")]
        [SerializeField] private Texture2D _referenceImage;

        [Range(0f, 1f)]
        [SerializeField] private float _referenceOpacity = 0.5f;

        [Tooltip("Ancho de la imagen en unidades del mundo. 0 = el ancho del mapa.")]
        [SerializeField] private float _referenceWidth;

        [Tooltip("Desplazamiento (x, z) de la imagen respecto del centro del mapa.")]
        [SerializeField] private Vector2 _referenceOffset;

        public GridVisualSettings GridSettings => _gridSettings;
        public Texture2D ReferenceImage => _referenceImage;
        public float ReferenceOpacity => _referenceOpacity;
        public float ReferenceWidth => _referenceWidth;
        public Vector2 ReferenceOffset => _referenceOffset;
        public TerrainDefinition[] Terrains => _terrains;
        public ResourceNodeDefinition[] Resources => _resources;
        public BuildingDefinition[] Buildings => _buildings;
        public string ProbeFrom => _probeFrom;
        public string ProbeTo => _probeTo;
        public string PlazaSettlement => _plazaSettlement;
        public int[] ProbeMovements => _probeMovements;
        public int ProbeMinTurns => _probeMinTurns;
        public int ProbeMaxTurns => _probeMaxTurns;
        public SpawnUnitRule[] SpawnUnits => _spawnUnits;

        /// <summary>
        /// Arma el validador y las reglas del Dominio con las definiciones asignadas. Falla con un mensaje claro si falta
        /// alguna referencia o algún valor del Inspector es inválido.
        /// </summary>
        public MapEditorContext BuildContext()
        {
            if (_balanceConfig == null)
                throw new InvalidOperationException("Falta asignar el GameBalanceConfig en MapEditorSettings.");

            var terrains = new List<TerrainRules>();
            foreach (TerrainDefinition terrain in _terrains) terrains.Add(Required(terrain, "terreno").ToRules());

            var resources = new List<ResourceRules>();
            foreach (ResourceNodeDefinition resource in _resources) resources.Add(Required(resource, "recurso").ToRules());

            var buildings = new List<BuildingRules>();
            foreach (BuildingDefinition building in _buildings) buildings.Add(Required(building, "edificio").ToRules());

            ReliefRules[] reliefs = _balanceConfig.ToReliefRules();
            var rivers = new RiverRules(terrains, reliefs);
            var placement = new PlacementValidator(terrains, reliefs);
            var spawnSides = new SpawnSideRules(_spawnUnits);
            var validator = new MapValidator(placement, buildings, terrains, rivers, spawnSides);
            return new MapEditorContext(validator, rivers, new TerrainLayerRules(terrains), resources, buildings, placement, spawnSides);
        }

        // Contenido inicial de la tabla provisional (decisión 23-10): es dato del asset, editable en el Inspector.
        private static SpawnUnitRule[] DefaultSpawnUnits() => new[]
        {
            new SpawnUnitRule(UnitIds.Comunero, Faction.Rebel),
            new SpawnUnitRule(UnitIds.TupacAmaru, Faction.Rebel),
            new SpawnUnitRule(UnitIds.Micaela, Faction.Rebel),
            new SpawnUnitRule(UnitIds.Tomasa, Faction.Rebel),
            new SpawnUnitRule(UnitIds.Horse, Faction.Rebel),
            new SpawnUnitRule(UnitIds.PackAnimal, Faction.Rebel),
            new SpawnUnitRule(UnitIds.LineSoldier, Faction.Realist),
            new SpawnUnitRule(UnitIds.Dragoon, Faction.Realist),
            new SpawnUnitRule(UnitIds.SpearAuxiliary, Faction.Realist),
            new SpawnUnitRule(UnitIds.Militia, Faction.Realist),
            new SpawnUnitRule(UnitIds.Lookout, Faction.Realist),
            new SpawnUnitRule(UnitIds.Pumacahua, Faction.Realist),
            new SpawnUnitRule(UnitIds.Aviles, Faction.Realist, false)
        };

        /// <summary>
        /// La función de costo de movimiento del juego (terrenos de estos ajustes + <c>GameBalanceConfig</c>), para la prueba de
        /// recorrido. Aparte de <see cref="BuildContext"/>: pintar y validar no necesitan los datos de movimiento.
        /// </summary>
        public MovementCost BuildMovementCost()
        {
            if (_balanceConfig == null)
                throw new InvalidOperationException("Falta asignar el GameBalanceConfig en MapEditorSettings.");

            var terrains = new List<TerrainRules>();
            foreach (TerrainDefinition terrain in _terrains) terrains.Add(Required(terrain, "terreno").ToRules());
            return _balanceConfig.ToMovementCost(terrains);
        }

        private static T Required<T>(T definition, string kind) where T : UnityEngine.Object
        {
            if (definition == null)
                throw new InvalidOperationException($"Hay un {kind} sin asignar en las listas de MapEditorSettings.");
            return definition;
        }
    }
}
