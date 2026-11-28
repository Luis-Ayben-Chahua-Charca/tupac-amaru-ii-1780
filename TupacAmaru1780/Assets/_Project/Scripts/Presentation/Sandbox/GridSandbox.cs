using System.Collections.Generic;
using TupacAmaru.Core.Events;
using TupacAmaru.Data.Map;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.State;
using TupacAmaru.Presentation.CameraRig;
using TupacAmaru.Presentation.Controllers;
using TupacAmaru.Presentation.Layout;
using TupacAmaru.Presentation.Views;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TupacAmaru.Presentation.Sandbox
{
    /// <summary>
    /// Solo Sandbox_Grid: carga el mapa de prueba (<see cref="SandboxMapFactory"/>) en el <see cref="MapView"/>
    /// y ofrece acciones de menú contextual que cambian una casilla y publican <see cref="TileChanged"/>, para
    /// comprobar que las vistas se redibujan (TC-3D-08, TC-3D-13, TC-3D-14). Hace de editor de mapa mientras
    /// no existe US-12; no forma parte del juego. Se retira con el mapa de D-04.
    /// Teclas (solo sandbox): T muestra u oculta los botones, Y muestra u oculta los números de casilla
    /// (columna, fila) y G, la rejilla (<see cref="GridOverlayView"/>). Hay que tener el foco en la ventana Game.
    /// </summary>
    public sealed class GridSandbox : MonoBehaviour
    {
        [SerializeField] private MapView _mapView;
        [SerializeField] private GridOverlayView _overlay;

        [Header("Mapa del escenario (D-04); opcional: vacío = mapa de prueba en código")]
        [Tooltip("Si se asigna, se carga este mapa en lugar de SandboxMapFactory (escena Sandbox_Escenario).")]
        [SerializeField] private MapDefinition _mapDefinition;
        [Tooltip("Recursos que usan las casillas del mapa; vacío mientras el mapa no tenga recursos pintados.")]
        [SerializeField] private ResourceNodeDefinition[] _resources = new ResourceNodeDefinition[0];

        [Header("Casilla de prueba (columna y fila del mapa)")]
        [SerializeField] private int _col = 2;
        [SerializeField] private int _row = 4;

        [Tooltip("Arista del río: 0 = E, 1 = NE, 2 = NW, 3 = W, 4 = SW, 5 = SE.")]
        [SerializeField, Range(0, 5)] private int _direction;

        // Botones de prueba en la esquina de la ventana Game: empiezan ocultos y se alternan con F10. Estado de ejecución, no serializado,
        // para que el valor viejo guardado en la escena no los muestre. F1–F3 son de las habilidades de líder y F9 del panel de SelectionSandbox.
        private bool _showButtons;

        [Tooltip("Número (columna, fila) sobre cada casilla. Se alterna con la tecla Y.")]
        [SerializeField] private bool _showCoordinates;

        [Tooltip("Cámara con la que se ubican los números; vacía = la de la etiqueta MainCamera.")]
        [SerializeField] private Camera _camera;

        [Header("Cámara RTS y picking (T-01); opcionales")]
        [SerializeField] private RtsCameraController _cameraController;
        [SerializeField] private HexPointerInput _pointerInput;

        private const string Cause = "prueba del sandbox";

        private EventBus _bus;
        private MapData _map;
        private string[] _coordinateTexts;
        private GUIStyle _labelStyle;

        private HexCoord Target => new OffsetCoord(_col, _row).ToHex();

        private void Start()
        {
            _bus = new EventBus();
            _map = _mapDefinition != null ? _mapDefinition.ToMapData(BuildResourceRules()) : SandboxMapFactory.Create();
            _mapView.Build(_map, _bus);
            if (_overlay != null) _overlay.Rebuild();
            BuildCoordinateTexts();
            ConfigureCamera();
        }

        private List<ResourceRules> BuildResourceRules()
        {
            var rules = new List<ResourceRules>();
            foreach (ResourceNodeDefinition resource in _resources)
                if (resource != null) rules.Add(resource.ToRules());
            return rules;
        }

        private void OnDestroy()
        {
            if (_pointerInput != null) _pointerInput.HexClicked -= OnHexClicked;
        }

        // T-01: da a la cámara los límites del mapa y al picking el mapa, la rejilla y las alturas de relieve.
        private void ConfigureCamera()
        {
            if (_cameraController != null)
            {
                PlaneBounds bounds = PlaneBounds.FromMap(_mapView.Layout, _map.Grid);
                var center = new PlanePoint((bounds.MinX + bounds.MaxX) / 2f, (bounds.MinZ + bounds.MaxZ) / 2f);
                _cameraController.Configure(bounds, center);
            }

            Camera view = _camera != null ? _camera : Camera.main;
            if (_pointerInput == null || view == null) return;

            _pointerInput.Configure(_map.Grid, _mapView.Layout, _mapView.Heights, view);
            _pointerInput.HexClicked += OnHexClicked;
        }

        // Solo para comprobar el picking (TC-3D-01): la columna y la fila coinciden con los números de la tecla Y.
        private void OnHexClicked(HexCoord coord, PointerButton button)
        {
            OffsetCoord offset = OffsetCoord.FromHex(coord);
            Debug.Log($"Clic {button} sobre la casilla {offset.Col},{offset.Row} ({_map.Grid.Get(coord).Relief})", this);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.f10Key.wasPressedThisFrame) _showButtons = !_showButtons;
            if (keyboard.yKey.wasPressedThisFrame) _showCoordinates = !_showCoordinates;
        }

        // Texto "columna,fila" de cada casilla, armado una vez para no asignar memoria por cuadro.
        private void BuildCoordinateTexts()
        {
            _coordinateTexts = new string[_map.Grid.Count];
            for (int i = 0; i < _coordinateTexts.Length; i++)
            {
                OffsetCoord offset = OffsetCoord.FromHex(_map.Grid.Tiles[i].Coord);
                _coordinateTexts[i] = $"{offset.Col},{offset.Row}";
            }
        }

        // Mismos atajos que el menú contextual, pero visibles en la ventana Game sin abrir menús.
        private void OnGUI()
        {
            if (_map == null) return;

            if (_showCoordinates && Event.current.type == EventType.Repaint) DrawCoordinates();

            GUI.Label(new Rect(10f, Screen.height - 28f, 520f, 22f), "F10 botones · Y números de casilla · G rejilla");
            if (!_showButtons) return;

            var area = new Rect(10f, 10f, 260f, 330f);
            GuiBlock.Register(area);
            GUILayout.BeginArea(area, GUI.skin.box);
            GUILayout.Label($"Casilla de prueba: col {_col}, fila {_row}, arista {_direction}");
            if (GUILayout.Button("Camino real")) RoyalRoad();
            if (GUILayout.Button("Sendero")) Trail();
            if (GUILayout.Button("Quitar camino")) NoRoad();
            if (GUILayout.Button("Alternar relieve")) CycleRelief();
            if (GUILayout.Button("Alternar bosque")) ToggleForest();
            if (GUILayout.Button("Alternar río (arista Direction)")) ToggleRiver();
            GUILayout.EndArea();
        }

        private void DrawCoordinates()
        {
            Camera view = _camera != null ? _camera : Camera.main;
            if (view == null) return;

            if (_labelStyle == null)
                _labelStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 11 };

            HexCoord target = Target;
            Color previous = GUI.color;
            for (int i = 0; i < _coordinateTexts.Length; i++)
            {
                HexCoord coord = _map.Grid.Tiles[i].Coord;
                Vector3 screen = view.WorldToScreenPoint(_mapView.GetSurfacePoint(coord));
                if (screen.z <= 0f) continue;

                // La casilla de prueba va en amarillo para ubicarla de un vistazo.
                GUI.color = coord == target ? Color.yellow : Color.white;
                GUI.Label(new Rect(screen.x - 24f, Screen.height - screen.y - 10f, 48f, 20f), _coordinateTexts[i], _labelStyle);
            }
            GUI.color = previous;
        }

        [ContextMenu("Camino real en la casilla")]
        private void RoyalRoad() => SetRoad(RoadLevel.RoyalRoad);

        [ContextMenu("Sendero en la casilla")]
        private void Trail() => SetRoad(RoadLevel.Trail);

        [ContextMenu("Quitar camino de la casilla")]
        private void NoRoad() => SetRoad(RoadLevel.None);

        [ContextMenu("Alternar relieve (plano, colina, montaña)")]
        private void CycleRelief()
        {
            Tile tile = _map.Grid.Get(Target);
            tile.Relief = (Relief)(((int)tile.Relief + 1) % 3);
            Publish(TileLayers.Relief);
        }

        [ContextMenu("Alternar bosque")]
        private void ToggleForest()
        {
            Tile tile = _map.Grid.Get(Target);
            tile.Cover = tile.Cover == CoverType.Forest ? CoverType.None : CoverType.Forest;
            Publish(TileLayers.Cover);
        }

        [ContextMenu("Alternar río en la arista (campo Direction)")]
        private void ToggleRiver()
        {
            Tile tile = _map.Grid.Get(Target);
            if (!_map.Grid.Contains(tile.Coord.Neighbor(_direction)))
            {
                Debug.LogWarning($"La arista {_direction} de {tile.Coord} da al borde del mapa: no hay vecina.", this);
                return;
            }
            RiverNetwork.SetEdge(_map.Grid, tile.Coord, _direction, !tile.RiverMask.Has(_direction));
            Publish(TileLayers.River);
        }

        private void SetRoad(RoadLevel level)
        {
            RoadNetwork.SetRoad(_map.Grid, Target, level);
            Publish(TileLayers.Road);
        }

        private void Publish(TileLayers layers) => _bus.Publish(new TileChanged(0, Cause, Target, layers));
    }
}
