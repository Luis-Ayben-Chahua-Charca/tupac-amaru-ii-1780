using System.Collections.Generic;
using TupacAmaru.Data.Map;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Vision;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Vista de una casilla: la forma de relieve (hijo <c>Visual</c>), el tinte de la tapa, los detalles (o los props del
    /// recurso, #49) y los árboles en los anclajes del modelo. Solo lee datos; nunca modifica el estado de juego. La
    /// crea <see cref="MapView"/>. Reemplazar el contenido de <c>Visual</c> por otro modelo con los mismos
    /// anclajes no requiere cambios de código (TC-3D-10). Es el único escritor del <c>MaterialPropertyBlock</c> de la casilla:
    /// combina el tinte de la tapa con la niebla (US-06; 07 §5.4). En «no explorado» apaga detalles y árboles. Ver 11_TDD §6.20 y 07 §6.1.
    /// </summary>
    public sealed class TileView : MonoBehaviour
    {
        // 07_Biblia_de_Arte §6.1.2: ranura 0 = tapa (tintable), ranura 1 = laderas.
        private const int CapSlot = 0;
        private const string VisualName = "Visual";
        private const string CenterAnchor = "anchor_center";
        private const string DecorAnchorPrefix = "anchor_decor_";
        private const string TreeAnchorPrefix = "anchor_tree_";

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private readonly Dictionary<string, Transform> _anchors = new Dictionary<string, Transform>();
        private readonly List<GameObject> _trees = new List<GameObject>();
        private readonly List<GameObject> _details = new List<GameObject>();
        private readonly List<Renderer> _shapeRenderers = new List<Renderer>();
        private readonly List<Renderer> _detailRenderers = new List<Renderer>();
        private readonly List<Renderer> _treeRenderers = new List<Renderer>();
        private readonly List<Material> _materials = new List<Material>();

        private ReliefVisualSet _reliefSet;
        private ReliefHeights _heights;
        private GridVisualSettings _settings;
        private Transform _visual;
        private MaterialPropertyBlock _block;
        private float _surfaceHeight;
        private bool _canDecorate;
        private Color _capTint = Color.white;
        private VisibilityState _fogState = VisibilityState.Visible;
        private FogVisualSettings _fog;

        public HexCoord Coord { get; private set; }

        /// <summary>Hijo <c>Visual</c>: contiene la forma de relieve (o la pieza propia de laguna).</summary>
        public Transform Visual => _visual;

        /// <summary>
        /// Punto donde se apoya la unidad o el edificio: el <c>anchor_center</c> de la forma, o la cima
        /// del relieve si el modelo no tiene anclaje.
        /// </summary>
        public Vector3 SurfacePoint =>
            _anchors.TryGetValue(CenterAnchor, out Transform center)
                ? center.position
                : transform.position + Vector3.up * _surfaceHeight;

        public void Initialize(HexCoord coord, PlanePoint center, ReliefVisualSet reliefSet, ReliefHeights heights, GridVisualSettings settings)
        {
            Coord = coord;
            _reliefSet = reliefSet;
            _heights = heights;
            _settings = settings;
            transform.localPosition = new Vector3(center.X, 0f, center.Z);
            gameObject.name = $"Tile_{coord.Q}_{coord.R}";

            var visual = new GameObject(VisualName);
            _visual = visual.transform;
            _visual.SetParent(transform, false);
        }

        /// <summary>
        /// Redibuja lo que cambió. <paramref name="resource"/> es la definición del recurso de la casilla (o <c>null</c>): si tiene
        /// props, ocupan los <c>anchor_decor</c> en lugar de los detalles del terreno (#49). Las capas de camino y río las dibujan
        /// sus propias vistas.
        /// </summary>
        public void Refresh(Tile tile, TerrainDefinition terrain, ResourceNodeDefinition resource, TileLayers layers)
        {
            const TileLayers shapeLayers = TileLayers.Terrain | TileLayers.Relief;
            if ((layers & shapeLayers) != TileLayers.None)
            {
                RebuildShape(tile, terrain);
                RebuildDecor(tile, terrain, resource);
                RebuildTrees(tile, terrain);
            }
            else
            {
                if ((layers & TileLayers.Resource) != TileLayers.None) RebuildDecor(tile, terrain, resource);
                if ((layers & TileLayers.Cover) != TileLayers.None) RebuildTrees(tile, terrain);
            }

            ApplyFog();
        }

        /// <summary>Estado de niebla de la casilla (US-06): tiñe la forma, los detalles y los árboles y, si no está explorada, oculta los detalles (también los props del recurso, 07 §6.1.1) y los árboles.</summary>
        public void SetFog(VisibilityState state, FogVisualSettings fog)
        {
            _fogState = state;
            _fog = fog;
            ApplyFog();
        }

        private void RebuildShape(Tile tile, TerrainDefinition terrain)
        {
            ClearChildren(_visual);
            _anchors.Clear();
            _trees.Clear();
            _details.Clear();
            _shapeRenderers.Clear();
            _detailRenderers.Clear();
            _treeRenderers.Clear();
            _capTint = Color.white;
            _canDecorate = false;
            _surfaceHeight = _heights.TopOf(tile.Relief);

            if (terrain != null && terrain.VisualPrefab != null)
            {
                // Laguna (y, más adelante, ciudad): pieza propia, sin tinte, detalles ni árboles.
                GameObject piece = Instantiate(terrain.VisualPrefab, _visual);
                CollectAnchors(piece.transform);
                _shapeRenderers.AddRange(piece.GetComponentsInChildren<Renderer>());
                return;
            }

            GameObject prefab = _reliefSet.Pick(tile.Relief, tile.Coord);
            if (prefab == null)
            {
                Debug.LogWarning($"{name}: ReliefVisualSet no tiene formas para el relieve {tile.Relief}.", this);
                return;
            }

            GameObject shape = Instantiate(prefab, _visual);
            shape.transform.localRotation = Quaternion.Euler(0f, 60f * ReliefVisualSet.RotationSteps(tile.Coord), 0f);
            CollectAnchors(shape.transform);

            if (terrain == null)
            {
                Debug.LogWarning($"{name}: no hay TerrainDefinition para '{tile.Terrain}'; la tapa queda sin tinte.", this);
                return;
            }
            TintCap(shape, terrain.PaletteColor);
            _canDecorate = true;
        }

        private void TintCap(GameObject shape, Color color)
        {
            _capTint = color;
            _shapeRenderers.AddRange(shape.GetComponentsInChildren<Renderer>());
            if (_block == null) _block = new MaterialPropertyBlock();
            foreach (Renderer shapeRenderer in shape.GetComponentsInChildren<Renderer>())
            {
                shapeRenderer.GetPropertyBlock(_block, CapSlot);
                _block.SetColor(BaseColorId, color);
                shapeRenderer.SetPropertyBlock(_block, CapSlot);
            }
        }

        // Los anchor_decor llevan los props del recurso si los tiene (cultivos, #49) o, si no, los detalles del terreno. Nunca
        // anchor_center. La pieza propia (laguna, ciudad) no lleva ninguno.
        private void RebuildDecor(Tile tile, TerrainDefinition terrain, ResourceNodeDefinition resource)
        {
            foreach (GameObject detail in _details)
            {
                if (detail == null) continue;
                detail.transform.SetParent(null);
                Destroy(detail);
            }
            _details.Clear();
            _detailRenderers.Clear();
            if (!_canDecorate || terrain == null) return;

            if (resource != null && resource.HasVisualProps)
                PlaceDecor(resource.VisualProps, resource.VisualAnchorCount, tile.Coord,
                    TileVisualHash.StreamResourcePropBase, TileVisualHash.StreamResourceYawBase);
            else
                PlaceDecor(terrain.DetailProps, terrain.DetailAnchorCount, tile.Coord,
                    TileVisualHash.StreamDecorBase, TileVisualHash.StreamDecorYawBase);
        }

        private void PlaceDecor(GameObject[] props, int anchorCount, HexCoord coord, int propStream, int yawStream)
        {
            if (props == null || props.Length == 0) return;

            for (int i = 1; i <= anchorCount; i++)
            {
                if (!_anchors.TryGetValue($"{DecorAnchorPrefix}{i:00}", out Transform anchor)) continue;
                GameObject prop = props[TileVisualHash.Pick(coord, props.Length, propStream + i)];
                if (prop == null) continue;

                GameObject instance = Instantiate(prop, anchor);
                _details.Add(instance);
                _detailRenderers.AddRange(instance.GetComponentsInChildren<Renderer>());
                int yawSteps = TileVisualHash.Pick(coord, HexDirections.Count, yawStream + i);
                instance.transform.localRotation = Quaternion.Euler(0f, 60f * yawSteps, 0f);
            }
        }

        private void RebuildTrees(Tile tile, TerrainDefinition terrain)
        {
            foreach (GameObject tree in _trees)
            {
                if (tree != null) Destroy(tree);
            }
            _trees.Clear();
            _treeRenderers.Clear();

            bool canHaveTrees = tile.Cover == CoverType.Forest
                                && tile.Relief != Relief.Mountain
                                && (terrain == null || terrain.VisualPrefab == null);
            GameObject[] species = _settings.TreePrefabs;
            if (!canHaveTrees || species == null || species.Length == 0) return;

            int min = _settings.TreesMin;
            int count = min + TileVisualHash.Pick(tile.Coord, _settings.TreesMax - min + 1, TileVisualHash.StreamTreeCount);
            for (int i = 1; i <= count; i++)
            {
                if (!_anchors.TryGetValue($"{TreeAnchorPrefix}{i:00}", out Transform anchor)) continue;
                GameObject prefab = species[TileVisualHash.Pick(tile.Coord, species.Length, TileVisualHash.StreamTreeSpeciesBase + i)];
                if (prefab == null) continue;
                GameObject tree = Instantiate(prefab, anchor);
                _trees.Add(tree);
                _treeRenderers.AddRange(tree.GetComponentsInChildren<Renderer>());
            }
        }

        // Escribe el color de la niebla (multiplicador) en cada ranura; la tapa de la forma conserva además su tinte. Sin ajustes de niebla no toca nada.
        private void ApplyFog()
        {
            if (_fog == null) return;

            Color factor = _fog.FactorOf(_fogState);
            bool showDetail = _fogState != VisibilityState.Unexplored; // 07 §5.4: sin matorral, ichu, piedras ni árboles
            SetActive(_details, showDetail);
            SetActive(_trees, showDetail);

            Paint(_shapeRenderers, factor, _capTint);
            Paint(_detailRenderers, factor, Color.white);
            Paint(_treeRenderers, factor, Color.white);
        }

        private static void SetActive(List<GameObject> objects, bool active)
        {
            foreach (GameObject item in objects)
                if (item != null) item.SetActive(active);
        }

        private void Paint(List<Renderer> renderers, Color factor, Color capTint)
        {
            if (_block == null) _block = new MaterialPropertyBlock();
            foreach (Renderer target in renderers)
            {
                if (target == null) continue;
                target.GetSharedMaterials(_materials);
                for (int slot = 0; slot < _materials.Count; slot++)
                {
                    target.GetPropertyBlock(_block, slot);
                    _block.SetColor(BaseColorId, slot == CapSlot ? factor * capTint : factor);
                    target.SetPropertyBlock(_block, slot);
                }
            }
        }

        private void CollectAnchors(Transform root)
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>())
            {
                if (child.name.StartsWith("anchor_")) _anchors[child.name] = child;
            }
        }

        private static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                // Destroy actúa al final del cuadro: se desprende ya para que no cuente como hijo.
                Transform child = parent.GetChild(i);
                child.SetParent(null);
                Destroy(child.gameObject);
            }
        }
    }
}
