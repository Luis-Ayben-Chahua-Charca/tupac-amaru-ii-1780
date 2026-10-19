using System.Collections.Generic;
using TupacAmaru.Data.Map;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.State;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Vista de una casilla: la forma de relieve (hijo <c>Visual</c>), el tinte de la tapa, los detalles y los
    /// árboles en los anclajes del modelo. Solo lee datos; nunca modifica el estado de juego. La
    /// crea <see cref="MapView"/>. Reemplazar el contenido de <c>Visual</c> por otro modelo con los mismos
    /// anclajes no requiere cambios de código (TC-3D-10). Ver 11_TDD §6.20 y 07 §6.1.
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

        private ReliefVisualSet _reliefSet;
        private ReliefHeights _heights;
        private GridVisualSettings _settings;
        private Transform _visual;
        private MaterialPropertyBlock _block;
        private float _surfaceHeight;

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

        /// <summary>Redibuja lo que cambió. Las capas de camino y río las dibujan sus propias vistas.</summary>
        public void Refresh(Tile tile, TerrainDefinition terrain, TileLayers layers)
        {
            const TileLayers shapeLayers = TileLayers.Terrain | TileLayers.Relief;
            if ((layers & shapeLayers) != TileLayers.None)
            {
                RebuildShape(tile, terrain);
                RebuildTrees(tile, terrain);
            }
            else if ((layers & TileLayers.Cover) != TileLayers.None)
            {
                RebuildTrees(tile, terrain);
            }
        }

        private void RebuildShape(Tile tile, TerrainDefinition terrain)
        {
            ClearChildren(_visual);
            _anchors.Clear();
            _trees.Clear();
            _surfaceHeight = _heights.TopOf(tile.Relief);

            if (terrain != null && terrain.VisualPrefab != null)
            {
                // Laguna (y, más adelante, ciudad): pieza propia, sin tinte, detalles ni árboles.
                GameObject piece = Instantiate(terrain.VisualPrefab, _visual);
                CollectAnchors(piece.transform);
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
            PlaceDetails(terrain, tile.Coord);
        }

        private void TintCap(GameObject shape, Color color)
        {
            if (_block == null) _block = new MaterialPropertyBlock();
            foreach (Renderer shapeRenderer in shape.GetComponentsInChildren<Renderer>())
            {
                shapeRenderer.GetPropertyBlock(_block, CapSlot);
                _block.SetColor(BaseColorId, color);
                shapeRenderer.SetPropertyBlock(_block, CapSlot);
            }
        }

        private void PlaceDetails(TerrainDefinition terrain, HexCoord coord)
        {
            GameObject[] props = terrain.DetailProps;
            if (props == null || props.Length == 0) return;

            for (int i = 1; i <= terrain.DetailAnchorCount; i++)
            {
                if (!_anchors.TryGetValue($"{DecorAnchorPrefix}{i:00}", out Transform anchor)) continue;
                GameObject prop = props[TileVisualHash.Pick(coord, props.Length, TileVisualHash.StreamDecorBase + i)];
                if (prop == null) continue;

                GameObject instance = Instantiate(prop, anchor);
                int yawSteps = TileVisualHash.Pick(coord, HexDirections.Count, TileVisualHash.StreamDecorYawBase + i);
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
                if (prefab != null) _trees.Add(Instantiate(prefab, anchor));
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
