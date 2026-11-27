using System;
using System.Collections.Generic;
using TupacAmaru.Core.Events;
using TupacAmaru.Data.Buildings;
using TupacAmaru.Data.Map;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Vision;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Raíz de la vista del mapa: crea por código una casilla (<see cref="TileView"/>, <see cref="RoadView"/>,
    /// <see cref="RiverView"/>) por cada <see cref="Tile"/> de <see cref="MapData"/> y las mantiene al día
    /// escuchando <see cref="TileChanged"/>. Solo lee datos y eventos: nunca modifica el estado de juego.
    /// No necesita prefab de casilla. Ver 11_TDD §6.20.
    /// </summary>
    public sealed class MapView : MonoBehaviour
    {
        private sealed class Slot
        {
            public TileView Tile;
            public RoadView Road;
            public RiverView River;
        }

        [SerializeField] private ReliefVisualSet _reliefSet;
        [SerializeField] private ReliefHeights _heights;
        [SerializeField] private GridVisualSettings _settings;

        [Tooltip("Los 5 terrenos (valle, pradera, puna, laguna, ciudad); se buscan por id.")]
        [SerializeField] private TerrainDefinition[] _terrains = new TerrainDefinition[0];

        [Tooltip("Recursos de casilla con props visuales (los cultivos, #49); se buscan por id. Los que falten no muestran props.")]
        [SerializeField] private ResourceNodeDefinition[] _resources = new ResourceNodeDefinition[0];

        [Tooltip("Edificios con prefab visual (#49); se buscan por id. Un edificio del mapa sin su definición aquí no se dibuja.")]
        [SerializeField] private BuildingDefinition[] _buildings = new BuildingDefinition[0];

        private readonly Dictionary<HexCoord, Slot> _slots = new Dictionary<HexCoord, Slot>();
        private readonly Dictionary<string, TerrainDefinition> _terrainById = new Dictionary<string, TerrainDefinition>();
        private readonly Dictionary<string, ResourceNodeDefinition> _resourceById = new Dictionary<string, ResourceNodeDefinition>();
        private readonly Dictionary<string, BuildingDefinition> _buildingById = new Dictionary<string, BuildingDefinition>();

        private MapData _map;
        private Transform _tilesRoot;
        private IDisposable _subscription;

        public HexLayout Layout { get; private set; }
        public MapData Map => _map;
        public ReliefHeights Heights => _heights;
        public GridVisualSettings Settings => _settings;

        /// <summary>Crea la vista de todo el mapa y se suscribe a los cambios de casilla.</summary>
        public void Build(MapData map, EventBus bus)
        {
            if (map == null) throw new ArgumentNullException(nameof(map), "Falta el mapa que dibujar.");
            if (bus == null) throw new ArgumentNullException(nameof(bus), "Falta el EventBus.");
            if (_reliefSet == null || _heights == null || _settings == null)
                throw new InvalidOperationException(
                    "MapView necesita asignar ReliefVisualSet, ReliefHeights y GridVisualSettings en el Inspector.");

            Clear();
            _tilesRoot = new GameObject("Tiles").transform;
            _tilesRoot.SetParent(transform, false);
            _map = map;
            Layout = new HexLayout(_settings.HexRadius);
            Index(_terrains, t => t.Id, _terrainById, "terreno");
            Index(_resources, r => r.Id, _resourceById, "recurso");
            Index(_buildings, b => b.Id, _buildingById, "edificio");

            foreach (Tile tile in map.Grid.Tiles)
                _slots.Add(tile.Coord, CreateSlot(tile));
            _subscription = bus.Subscribe<TileChanged>(OnTileChanged);
        }

        public bool TryGetTileView(HexCoord coord, out TileView view)
        {
            bool found = _slots.TryGetValue(coord, out Slot slot);
            view = found ? slot.Tile : null;
            return found;
        }

        /// <summary>Punto donde se apoya una unidad o edificio en la casilla.</summary>
        public Vector3 GetSurfacePoint(HexCoord coord) => _slots[coord].Tile.SurfacePoint;

        /// <summary>
        /// Aplica el estado de niebla a la casilla (US-06): tiñe la casilla y su camino y, si no está explorada, oculta detalles y
        /// árboles. El río no se tiñe (MVP, 07 §5.4). Las casillas fuera del mapa se ignoran.
        /// </summary>
        public void SetFog(HexCoord coord, VisibilityState state, FogVisualSettings fog)
        {
            if (!_slots.TryGetValue(coord, out Slot slot)) return;
            slot.Tile.SetFog(state, fog);
            slot.Road.SetFog(fog.FactorOf(state));
        }

        /// <summary>
        /// Aplica a un río el estado de su arista (decisión 29-10): <paramref name="owner"/> es la casilla que lo dibuja y
        /// <paramref name="ownerDirection"/> su dirección propia (E, NE o NW); ver <c>RiverFog.OwnedEdge</c>. Fuera del mapa se ignora.
        /// </summary>
        public void SetRiverFog(HexCoord owner, int ownerDirection, VisibilityState state, FogVisualSettings fog)
        {
            if (_slots.TryGetValue(owner, out Slot slot)) slot.River.SetEdgeFog(ownerDirection, fog.FactorOf(state));
        }

        private void OnDestroy() => _subscription?.Dispose();

        private Slot CreateSlot(Tile tile)
        {
            var tileObject = new GameObject();
            tileObject.transform.SetParent(_tilesRoot, false);
            TileView tileView = tileObject.AddComponent<TileView>();
            tileView.Initialize(tile.Coord, Layout.ToWorld(tile.Coord), _reliefSet, _heights, _settings);

            RoadView road = CreateChild<RoadView>(tileObject.transform, "Road");
            road.Initialize(Layout, _heights, _settings);
            RiverView river = CreateChild<RiverView>(tileObject.transform, "River");
            river.Initialize(Layout, _heights, _settings);

            tileView.Refresh(
                tile, TerrainOf(tile), ResourceOf(tile), BuildingOf(tile), TileLayers.Terrain | TileLayers.Relief | TileLayers.Cover);
            road.Refresh(tile);
            river.Refresh(tile);
            return new Slot { Tile = tileView, Road = road, River = river };
        }

        private static T CreateChild<T>(Transform parent, string childName) where T : Component
        {
            var child = new GameObject(childName);
            child.transform.SetParent(parent, false);
            return child.AddComponent<T>();
        }

        private void OnTileChanged(TileChanged change)
        {
            if (!_slots.TryGetValue(change.Coord, out Slot slot)) return;
            Tile tile = _map.Grid.Get(change.Coord);

            if (change.Affects(TileLayers.Terrain | TileLayers.Relief | TileLayers.Cover | TileLayers.Resource | TileLayers.Building))
                slot.Tile.Refresh(tile, TerrainOf(tile), ResourceOf(tile), BuildingOf(tile), change.Layers);

            // El camino y el río dependen de las vecinas (máscaras y aristas propias): se redibujan juntas.
            if (change.Affects(TileLayers.Road))
                ForSelfAndNeighbors(change.Coord, s => s.Road, (view, t) => view.Refresh(t));
            else if (change.Affects(TileLayers.Relief))
                slot.Road.Refresh(tile);

            if (change.Affects(TileLayers.River))
                ForSelfAndNeighbors(change.Coord, s => s.River, (view, t) => view.Refresh(t));
        }

        private void ForSelfAndNeighbors<TView>(HexCoord coord, Func<Slot, TView> pick, Action<TView, Tile> refresh)
        {
            refresh(pick(_slots[coord]), _map.Grid.Get(coord));
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                HexCoord neighbor = coord.Neighbor(direction);
                if (_slots.TryGetValue(neighbor, out Slot slot))
                    refresh(pick(slot), _map.Grid.Get(neighbor));
            }
        }

        private TerrainDefinition TerrainOf(Tile tile)
        {
            _terrainById.TryGetValue(tile.Terrain, out TerrainDefinition terrain);
            return terrain;
        }

        private ResourceNodeDefinition ResourceOf(Tile tile)
        {
            if (tile.Resource == null) return null;
            _resourceById.TryGetValue(tile.Resource.Id, out ResourceNodeDefinition resource);
            return resource;
        }

        private BuildingDefinition BuildingOf(Tile tile)
        {
            if (tile.Building == null) return null;
            _buildingById.TryGetValue(tile.Building.DefinitionId, out BuildingDefinition building);
            return building;
        }

        private void Index<T>(T[] items, Func<T, string> idOf, Dictionary<string, T> byId, string label) where T : UnityEngine.Object
        {
            byId.Clear();
            foreach (T item in items)
            {
                if (item == null) continue;
                string id = idOf(item);
                if (byId.ContainsKey(id))
                    Debug.LogWarning($"MapView: el {label} '{id}' está repetido; se usa el primero.", this);
                else
                    byId.Add(id, item);
            }
        }

        private void Clear()
        {
            _subscription?.Dispose();
            _subscription = null;
            _slots.Clear();
            if (_tilesRoot == null) return;
            _tilesRoot.SetParent(null);
            Destroy(_tilesRoot.gameObject);
            _tilesRoot = null;
        }
    }
}
