using UnityEngine;

namespace TupacAmaru.Presentation.Config
{
    /// <summary>
    /// Prefabs y parámetros de la rejilla 3D que no son relieve: tamaño del hexágono, árboles, caminos, río y
    /// rejilla superpuesta. Sin valores por defecto en código: los escribe el humano en el .asset.
    /// Ver 11_TDD §6.20 y 07_Biblia_de_Arte §6.1.
    /// </summary>
    [CreateAssetMenu(fileName = "GridVisualSettings", menuName = "Tupac Amaru/Presentation/Grid Visual Settings")]
    public sealed class GridVisualSettings : ScriptableObject
    {
        public const int MaxTrees = 4;

        [Header("Hexágono")]
        [Tooltip("Radio del centro a un vértice, en metros (los modelos rel_* son de radio 1 m).")]
        [SerializeField] private float _hexRadius;

        [Header("Edificios (07 §5, #37)")]
        [Tooltip("Escala del hijo Visual de todo edificio: 0,24 (07 §5.2). La aplica TileView al instanciar; los prefabs PF_Bld_* van a 1.")]
        [SerializeField] private float _buildingVisualScale;

        [Header("Bosque (07 §6.1.3)")]
        [Tooltip("Árboles de la cobertura de bosque (queñual y aliso).")]
        [SerializeField] private GameObject[] _treePrefabs = new GameObject[0];
        [Tooltip("Árboles mínimos por casilla de bosque (1 a 4).")]
        [SerializeField] private int _treesMin;
        [Tooltip("Árboles máximos por casilla de bosque (1 a 4).")]
        [SerializeField] private int _treesMax;

        [Header("Caminos (rayos modelados desde el centro hacia +X)")]
        [Tooltip("Listas de variantes por nivel; RoadView elige una por coordenada. Vacía = pieza greybox por código.")]
        [SerializeField] private GameObject[] _trailCenters = new GameObject[0];
        [SerializeField] private GameObject[] _trailRays = new GameObject[0];
        [SerializeField] private GameObject[] _royalRoadCenters = new GameObject[0];
        [SerializeField] private GameObject[] _royalRoadRays = new GameObject[0];
        [Tooltip("Material URP Lit/Unlit de las piezas greybox; se tiñe con el color de cada nivel.")]
        [SerializeField] private Material _greyboxRoadMaterial;
        [SerializeField] private Color _trailColor = Color.white;
        [SerializeField] private Color _royalRoadColor = Color.white;
        [Tooltip("Ancho de las piezas greybox, en metros.")]
        [SerializeField] private float _trailWidth;
        [SerializeField] private float _royalRoadWidth;
        [Tooltip("Grosor de las piezas greybox, en metros.")]
        [SerializeField] private float _roadThickness;
        [Tooltip("Cuánto se levanta el camino sobre la superficie, en metros.")]
        [SerializeField] private float _roadLift;

        [Header("Río")]
        [Tooltip("riv_segmento_01: una instancia por arista (07 §6.1.8).")]
        [SerializeField] private GameObject _riverSegmentPrefab;

        [Header("Rejilla superpuesta (tecla G)")]
        [Tooltip("Material URP Unlit; el color se aplica con _BaseColor.")]
        [SerializeField] private Material _gridLineMaterial;
        [SerializeField] private Color _gridLineColor = Color.white;
        [Tooltip("Cuánto se levantan las líneas sobre el borde, en metros.")]
        [SerializeField] private float _gridLineLift;

        public float HexRadius => _hexRadius;

        /// <summary>Escala del Visual de los edificios (decisión del humano, 28-11, #37); falla si no se escribió en el .asset.</summary>
        public float BuildingVisualScale => _buildingVisualScale > 0f
            ? _buildingVisualScale
            : throw new System.InvalidOperationException($"{name}: buildingVisualScale debe ser mayor que 0 (07 §5.2 da 0,24).");

        public GameObject[] TreePrefabs => _treePrefabs;
        public int TreesMin => Mathf.Clamp(_treesMin, 0, MaxTrees);
        public int TreesMax => Mathf.Clamp(_treesMax, TreesMin, MaxTrees);

        public GameObject[] TrailCenters => _trailCenters;
        public GameObject[] TrailRays => _trailRays;
        public GameObject[] RoyalRoadCenters => _royalRoadCenters;
        public GameObject[] RoyalRoadRays => _royalRoadRays;
        public Material GreyboxRoadMaterial => _greyboxRoadMaterial;
        public Color TrailColor => _trailColor;
        public Color RoyalRoadColor => _royalRoadColor;
        public float TrailWidth => _trailWidth;
        public float RoyalRoadWidth => _royalRoadWidth;
        public float RoadThickness => _roadThickness;
        public float RoadLift => _roadLift;

        public GameObject RiverSegmentPrefab => _riverSegmentPrefab;

        public Material GridLineMaterial => _gridLineMaterial;
        public Color GridLineColor => _gridLineColor;
        public float GridLineLift => _gridLineLift;
    }
}
