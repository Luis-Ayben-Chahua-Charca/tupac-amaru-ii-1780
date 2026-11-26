using System;
using System.Collections.Generic;
using System.Linq;
using TupacAmaru.Data.Map;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Map.Authoring;
using TupacAmaru.Presentation.Layout;
using UnityEditor;
using UnityEngine;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// Ventana del editor de mapa (US-12): pinta un <see cref="MapDefinition"/> capa por capa con pinceles (terreno,
    /// relieve, cobertura, recurso, camino, ríos, Plaza de Armas, fortificación, pueblo y zona, edificio inicial y
    /// posiciones iniciales), con <c>Undo</c> y un botón Validar. Toda la lógica de pintado está en <c>Domain/Map/Authoring</c> (pura y probada);
    /// esta ventana solo lee el ratón, llama a esas funciones y escribe en el asset con <c>SerializedObject</c>.
    /// La prueba de recorrido (US-05) mide los turnos de marcha con el mismo costo de movimiento del juego. Ver 11_TDD §6.21.
    /// </summary>
    public sealed partial class MapEditorWindow : EditorWindow
    {
        private enum BrushTool { Terreno, Relieve, Cobertura, Recurso, Camino, Rio, Plaza, Fortificacion, Pueblo, Edificio, Posicion }

        private const int MaxRadius = 2;

        [SerializeField] private MapDefinition _map;
        [SerializeField] private MapEditorSettings _settings;
        [SerializeField] private BrushTool _tool;
        [SerializeField] private int _terrainIndex;
        [SerializeField] private Relief _relief;
        [SerializeField] private CoverType _cover;
        [SerializeField] private float _woodStock;
        [SerializeField] private int _resourceIndex;
        [SerializeField] private RoadLevel _road;
        [SerializeField] private bool _eraseRiver;
        [SerializeField] private int _radius;
        [SerializeField] private int _newWidth;
        [SerializeField] private int _newHeight;
        [SerializeField] private int _fillTerrainIndex;

        private MapSpec _spec;
        private TileSpec[] _tiles;
        private bool _consistent;
        private OffsetCoord? _plaza;
        private MapEditorContext _context;
        private readonly Dictionary<string, Color> _palette = new Dictionary<string, Color>();
        private readonly List<int> _brush = new List<int>();
        private readonly List<int> _hover = new List<int>();
        private List<MapIssue> _issues = new List<MapIssue>();
        private string _status;
        private MessageType _statusType = MessageType.Info;
        private Vector2 _scroll;
        private int _undoGroup;
        private bool _stroking;

        [MenuItem("Tupac Amaru/Editor de mapa")]
        public static void Open() => GetWindow<MapEditorWindow>("Editor de mapa");

        private void OnEnable()
        {
            SceneView.duringSceneGui += OnSceneGui;
            Undo.undoRedoPerformed += Reload;
            Reload();
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGui;
            Undo.undoRedoPerformed -= Reload;
            _referenceDrawer.Dispose();
        }

        // ---------- carga ----------

        private void Reload()
        {
            _context = null;
            _issues.Clear();
            _probeLines.Clear();
            if (_map == null)
            {
                _spec = null;
                _tiles = null;
                return;
            }

            _spec = _map.ToSpec();
            _tiles = (TileSpec[])_spec.Tiles.Clone();
            _consistent = _tiles.Length == _spec.Width * _spec.Height;
            _plaza = _spec.PlazaDeArmas;
            _settlements = (SettlementSpec[])_spec.Settlements.Clone();
            _spawns = (SpawnSpec[])_spec.Spawns.Clone();
            _garrisonDirty = true;
            _newWidth = _spec.Width;
            _newHeight = _spec.Height;
            BuildPalette();
            Repaint();
            SceneView.RepaintAll();
        }

        private void BuildPalette()
        {
            _palette.Clear();
            if (_settings == null) return;
            foreach (TerrainDefinition terrain in _settings.Terrains)
                if (terrain != null) _palette[terrain.Id] = terrain.PaletteColor;
        }

        private MapSpec CurrentSpec() => new MapSpec(_spec.Width, _spec.Height, _tiles, _plaza, _settlements, _spawns);

        private string[] TerrainIds() => _settings.Terrains.Where(t => t != null).Select(t => t.Id).ToArray();

        private string[] ResourceIds() =>
            new[] { "(ninguno)" }.Concat(_settings.Resources.Where(r => r != null).Select(r => r.Id)).ToArray();

        // ---------- ventana ----------

        private void OnGUI()
        {
            DrawAssets();
            if (_map == null || _settings == null)
            {
                EditorGUILayout.HelpBox("Asigna un MapDefinition y un MapEditorSettings.", MessageType.Info);
                return;
            }
            if (_settings.GridSettings == null || _settings.Terrains.Length == 0)
            {
                EditorGUILayout.HelpBox("MapEditorSettings necesita GridVisualSettings y al menos un terreno.", MessageType.Warning);
                return;
            }

            DrawScaleNotice();
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            DrawSize();
            if (!_consistent)
            {
                EditorGUILayout.EndScrollView();
                return;
            }
            EditorGUILayout.Space();
            DrawReferenceSettings();
            EditorGUILayout.Space();
            DrawTools();
            EditorGUILayout.Space();
            DrawValidation();
            EditorGUILayout.EndScrollView();

            if (!string.IsNullOrEmpty(_status)) EditorGUILayout.HelpBox(_status, _statusType);
        }

        private void DrawAssets()
        {
            EditorGUI.BeginChangeCheck();
            _map = (MapDefinition)EditorGUILayout.ObjectField("Mapa", _map, typeof(MapDefinition), false);
            _settings = (MapEditorSettings)EditorGUILayout.ObjectField("Ajustes", _settings, typeof(MapEditorSettings), false);
            if (EditorGUI.EndChangeCheck()) Reload();
        }

        private void DrawSize()
        {
            EditorGUILayout.LabelField("Tamaño", EditorStyles.boldLabel);
            if (_spec.Width == 0 || _spec.Height == 0)
                EditorGUILayout.HelpBox("El mapa está vacío (0 × 0). Elige un tamaño y un terreno de relleno.", MessageType.Info);

            if (!_consistent)
            {
                EditorGUILayout.HelpBox(
                    $"El mapa guardado dice {_spec.Width} × {_spec.Height} pero tiene {_tiles.Length} casillas: el tamaño se editó " +
                    "a mano en el asset. Elige el tamaño aquí y pulsa 'Aplicar tamaño' para crear las casillas.",
                    MessageType.Warning);
            }

            string[] terrains = TerrainIds();
            _newWidth = Mathf.Max(0, EditorGUILayout.IntField("Ancho", _newWidth));
            _newHeight = Mathf.Max(0, EditorGUILayout.IntField("Alto", _newHeight));
            _fillTerrainIndex = Mathf.Clamp(EditorGUILayout.Popup("Relleno", _fillTerrainIndex, terrains), 0, terrains.Length - 1);

            using (new EditorGUI.DisabledScope(_newWidth <= 0 || _newHeight <= 0))
            {
                if (GUILayout.Button("Aplicar tamaño (conserva lo pintado)")) ResizeMap(terrains[_fillTerrainIndex]);
            }
            if (_consistent && _spec.Width > 0 && GUILayout.Button("Centrar la vista en el mapa")) FrameMap();
        }

        private void DrawTools()
        {
            EditorGUILayout.LabelField("Pincel", EditorStyles.boldLabel);
            _tool = (BrushTool)GUILayout.SelectionGrid((int)_tool, Enum.GetNames(typeof(BrushTool)), 4);

            switch (_tool)
            {
                case BrushTool.Terreno:
                    string[] terrains = TerrainIds();
                    _terrainIndex = Mathf.Clamp(EditorGUILayout.Popup("Terreno", _terrainIndex, terrains), 0, terrains.Length - 1);
                    break;
                case BrushTool.Relieve:
                    _relief = (Relief)EditorGUILayout.EnumPopup("Relieve", _relief);
                    break;
                case BrushTool.Cobertura:
                    _cover = (CoverType)EditorGUILayout.EnumPopup("Cobertura", _cover);
                    using (new EditorGUI.DisabledScope(_cover == CoverType.None))
                        _woodStock = Mathf.Max(0f, EditorGUILayout.FloatField("Stock de madera", _woodStock));
                    break;
                case BrushTool.Recurso:
                    string[] resources = ResourceIds();
                    _resourceIndex = Mathf.Clamp(EditorGUILayout.Popup("Recurso", _resourceIndex, resources), 0, resources.Length - 1);
                    break;
                case BrushTool.Camino:
                    _road = (RoadLevel)EditorGUILayout.EnumPopup("Camino (Ninguno borra)", _road);
                    break;
                case BrushTool.Rio:
                    _eraseRiver = EditorGUILayout.Toggle("Borrar río", _eraseRiver);
                    EditorGUILayout.HelpBox("Se pinta sobre la arista más cercana al cursor y se escribe en las dos casillas.", MessageType.None);
                    break;
                case BrushTool.Plaza:
                    EditorGUILayout.HelpBox("El clic mueve la Plaza de Armas: solo hay una.", MessageType.None);
                    if (GUILayout.Button("Quitar la plaza")) SetPlaza(null);
                    break;
                case BrushTool.Fortificacion: DrawFortificationTool(); break;
                case BrushTool.Pueblo: DrawSettlementTool(); break;
                case BrushTool.Edificio: DrawBuildingTool(); break;
                case BrushTool.Posicion: DrawSpawnTool(); break;
            }

            bool usesRadius = !IsSingleTileTool();
            using (new EditorGUI.DisabledScope(!usesRadius))
                _radius = EditorGUILayout.IntSlider("Radio del pincel", _radius, 0, MaxRadius);
        }

        private void DrawValidation()
        {
            EditorGUILayout.LabelField("Validación", EditorStyles.boldLabel);
            if (GUILayout.Button("Validar")) Validate();

            DrawRouteProbe();

            foreach (MapIssue issue in _issues)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(issue.Message, EditorStyles.wordWrappedLabel);
                if (issue.Coord.HasValue && GUILayout.Button("Ir", GUILayout.Width(30f))) FrameTile(issue.Coord.Value);
                EditorGUILayout.EndHorizontal();
            }
        }

        // ---------- acciones ----------

        private void Validate()
        {
            try
            {
                MapEditorContext context = _settings.BuildContext();
                MapData data = MapLoader.Load(CurrentSpec(), context.ResourceRules);
                IReadOnlyList<MapIssue> found = context.Validator.Validate(
                    data,
                    new SettlementId(_settings.ProbeFrom),
                    new SettlementId(_settings.ProbeTo),
                    new SettlementId(_settings.PlazaSettlement));
                _issues = new List<MapIssue>(found);
                SetStatus(found.Count == 0 ? "El mapa no tiene errores." : found.Count + " error(es) en el mapa.",
                    found.Count == 0 ? MessageType.Info : MessageType.Warning);
            }
            catch (Exception exception) when (exception is ArgumentException || exception is InvalidOperationException)
            {
                _issues.Clear();
                SetStatus("No se pudo validar: " + exception.Message, MessageType.Error);
            }
        }

        private void ResizeMap(string fillTerrain)
        {
            // Un mapa inconsistente se trata como vacío: se crean todas las casillas con el relleno.
            MapSpec source = _consistent ? CurrentSpec() : new MapSpec(0, 0, new TileSpec[0], null, _settlements, _spawns);
            MapSpec resized = MapSpecEditing.Resize(source, _newWidth, _newHeight, fillTerrain);

            var serialized = new SerializedObject(_map);
            serialized.FindProperty("_width").intValue = resized.Width;
            serialized.FindProperty("_height").intValue = resized.Height;
            SerializedProperty tiles = serialized.FindProperty("_tiles");
            tiles.arraySize = resized.Tiles.Length;
            for (int i = 0; i < resized.Tiles.Length; i++)
                SerializedTileWriter.Write(tiles.GetArrayElementAtIndex(i), resized.Tiles[i]);
            WritePlaza(serialized, resized.PlazaDeArmas);
            SerializedListWriter.WriteSpawns(serialized, resized.Spawns);
            serialized.ApplyModifiedProperties();
            Reload();
            SetStatus($"Mapa de {resized.Width} × {resized.Height} casillas.", MessageType.Info);
        }

        private void SetPlaza(OffsetCoord? plaza)
        {
            var serialized = new SerializedObject(_map);
            WritePlaza(serialized, plaza);
            serialized.ApplyModifiedProperties();
            _plaza = plaza;
            SceneView.RepaintAll();
        }

        private static void WritePlaza(SerializedObject serialized, OffsetCoord? plaza)
        {
            serialized.FindProperty("_hasPlaza").boolValue = plaza.HasValue;
            serialized.FindProperty("_plazaCol").intValue = plaza.HasValue ? plaza.Value.Col : 0;
            serialized.FindProperty("_plazaRow").intValue = plaza.HasValue ? plaza.Value.Row : 0;
        }

        private void FrameTile(HexCoord coord)
        {
            SceneView view = SceneView.lastActiveSceneView;
            if (view == null) return;
            PlanePoint point = new HexLayout(_settings.GridSettings.HexRadius).ToWorld(coord);
            view.LookAt(new Vector3(point.X, 0f, point.Z));
        }

        private void SetStatus(string text, MessageType type)
        {
            _status = text;
            _statusType = type;
            Repaint();
        }

        // ---------- Scene view ----------

        private void OnSceneGui(SceneView view)
        {
            string problem = SceneProblem();
            if (problem != null)
            {
                DrawOverlay("Editor de mapa: " + problem);
                return;
            }

            var layout = new HexLayout(_settings.GridSettings.HexRadius);
            HandleInput(layout, view);
            DrawReferenceImage(layout, view);
            MapSceneDrawer.Draw(layout, _tiles, _spawns, _spec.Width, _spec.Height, _plaza, _palette, _hover, FillAlpha());
            DrawOverlay($"Mapa a escala libre · {_spec.Width} × {_spec.Height} casillas · pincel {_tool}");
        }

        // Por qué no se dibuja el mapa; así la Scene view lo dice en vez de quedarse en blanco.
        private string SceneProblem()
        {
            if (_map == null) return "falta asignar el mapa.";
            if (_settings == null) return "falta asignar los ajustes.";
            if (_tiles == null) return "el mapa no se ha cargado.";
            if (!_consistent) return "el mapa guardado no tiene sus casillas: pulsa 'Aplicar tamaño' en la ventana.";
            if (_spec.Width == 0 || _spec.Height == 0) return "el mapa está vacío (0 × 0): elige un tamaño y pulsa 'Aplicar tamaño'.";
            if (_settings.GridSettings == null) return "MapEditorSettings no tiene GridVisualSettings.";
            return null;
        }

        private static void DrawOverlay(string text)
        {
            Handles.BeginGUI();
            GUI.Label(new Rect(10f, 10f, 700f, 22f), text, EditorStyles.boldLabel);
            Handles.EndGUI();
        }

        // Mira el mapa desde arriba y lo encuadra, por si la Scene view está apuntando a otro lado.
        private void FrameMap()
        {
            SceneView view = SceneView.lastActiveSceneView;
            if (view == null || _spec == null || _spec.Width == 0 || _settings == null || _settings.GridSettings == null) return;

            var layout = new HexLayout(_settings.GridSettings.HexRadius);
            Vector2 world = MapWorldSize(layout);
            view.LookAt(MapCenter(layout), Quaternion.Euler(90f, 0f, 0f), Mathf.Max(world.x, world.y));
        }

        private void HandleInput(HexLayout layout, SceneView view)
        {
            Event current = Event.current;
            if (current.type == EventType.Layout) HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
            if (current.alt) return; // Alt + ratón es la navegación de la Scene view

            if (!TryGetPoint(current.mousePosition, out float x, out float z)) return;
            HexCoord hex = layout.FromWorld(x, z);
            OffsetCoord offset = OffsetCoord.FromHex(hex);
            bool inside = offset.Col >= 0 && offset.Col < _spec.Width && offset.Row >= 0 && offset.Row < _spec.Height;

            if (current.type == EventType.MouseMove || current.type == EventType.MouseDrag || current.type == EventType.MouseDown)
            {
                UpdateHover(offset, inside);
                view.Repaint();
            }

            if (current.button != 0 || !inside) return;
            if (current.type == EventType.MouseDown)
            {
                Undo.IncrementCurrentGroup();
                _undoGroup = Undo.GetCurrentGroup();
                Undo.SetCurrentGroupName("Pintar mapa");
                _stroking = true;
            }
            bool paints = current.type == EventType.MouseDown || (current.type == EventType.MouseDrag && !IsClickTool());
            if (paints && _stroking)
            {
                PaintAt(layout, hex, offset, x, z);
                current.Use();
            }
            if (current.type == EventType.MouseUp && _stroking)
            {
                Undo.CollapseUndoOperations(_undoGroup);
                _stroking = false;
            }
        }

        private void UpdateHover(OffsetCoord offset, bool inside)
        {
            _hover.Clear();
            if (!inside) return;
            int radius = IsSingleTileTool() ? 0 : _radius;
            MapSpecEditing.BrushIndices(_spec.Width, _spec.Height, offset, radius, _hover);
        }

        // Río, Plaza, Edificio y Posición actúan sobre una sola casilla (o arista); el resto usa el radio del pincel.
        private bool IsSingleTileTool() =>
            _tool == BrushTool.Rio || _tool == BrushTool.Plaza || _tool == BrushTool.Edificio || _tool == BrushTool.Posicion;

        // Edificio y Posición se aplican con el clic, no al arrastrar: arrastrar repetiría el rechazo por casilla ocupada.
        private bool IsClickTool() => _tool == BrushTool.Edificio || _tool == BrushTool.Posicion;

        private static bool TryGetPoint(Vector2 mousePosition, out float x, out float z)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(mousePosition);
            x = 0f;
            z = 0f;
            if (Mathf.Abs(ray.direction.y) < 1e-5f) return false;

            float t = -ray.origin.y / ray.direction.y;
            if (t < 0f) return false;
            Vector3 point = ray.GetPoint(t);
            x = point.x;
            z = point.z;
            return true;
        }

        private void PaintAt(HexLayout layout, HexCoord hex, OffsetCoord offset, float x, float z)
        {
            TileSpec[] before = (TileSpec[])_tiles.Clone();
            OffsetCoord? plazaBefore = _plaza;
            switch (_tool)
            {
                case BrushTool.Rio:
                    if (!PaintRiver(layout, hex, offset, x, z)) return;
                    break;
                case BrushTool.Plaza:
                    PlacePlaza(offset);
                    return;
                case BrushTool.Posicion:
                    PaintSpawn(offset);
                    return;
                case BrushTool.Pueblo:
                    if (!PaintZone(offset)) return;
                    break;
                case BrushTool.Edificio:
                    if (!PaintBuilding(offset)) return;
                    break;
                default:
                    if (!PaintLayer(offset)) return;
                    break;
            }
            WriteChanges(before, plazaBefore);
        }

        // Una casilla de agua solo admite terreno: las demás capas se rechazan, y pintar agua limpia lo incompatible.
        private bool PaintLayer(OffsetCoord offset)
        {
            if (!EnsureContext()) return false;

            MapSpecEditing.BrushIndices(_spec.Width, _spec.Height, offset, _radius, _brush);
            BrushResult result = MapSpecEditing.Apply(
                _tiles, _spec.Width, _spec.Height, _brush, CurrentBrush(), _context.Layers, ref _plaza, _context.ResourceBrush);
            ReportBrush(result, offset);
            return true;
        }

        private void ReportBrush(BrushResult result, OffsetCoord center)
        {
            if (result.Rejected > 0)
            {
                SetStatus($"{result.Rejected} casilla(s) no se pintaron: {Describe(result.RejectedReason)}", MessageType.Warning);
            }
            else if (result.HasCleanup)
            {
                string terrain = TerrainIds()[_terrainIndex];
                string label = char.ToUpperInvariant(terrain[0]) + terrain.Substring(1);
                string where = _radius == 0
                    ? $"({center.Col}, {center.Row})"
                    : $"{result.Painted} casillas (centro ({center.Col}, {center.Row}))";
                SetStatus($"{label} en {where}: se quitaron {result.DescribeCleanup()}.", MessageType.Info);
            }
        }

        private bool PaintRiver(HexLayout layout, HexCoord hex, OffsetCoord offset, float x, float z)
        {
            if (!EnsureContext()) return false;

            int direction = HexEdgePicker.NearestDirection(layout, hex, x, z);
            ValidationResult result = MapSpecEditing.TrySetRiver(
                _tiles, _spec.Width, _spec.Height, offset, direction, !_eraseRiver, _context.Rivers);
            if (!result.IsValid) SetStatus(Describe(result.ReasonKey), MessageType.Warning);
            return result.IsValid;
        }

        private void PlacePlaza(OffsetCoord offset)
        {
            if (!EnsureContext()) return;
            ValidationResult result = MapSpecEditing.TryPlacePlaza(_tiles, _spec.Width, _spec.Height, offset, _context.Layers);
            if (result.IsValid) SetPlaza(offset);
            else SetStatus(Describe(result.ReasonKey), MessageType.Warning);
        }

        private TileBrush CurrentBrush()
        {
            switch (_tool)
            {
                case BrushTool.Terreno: return TileBrush.ForTerrain(TerrainIds()[_terrainIndex]);
                case BrushTool.Relieve: return TileBrush.ForRelief(_relief);
                case BrushTool.Cobertura: return TileBrush.ForCover(_cover, FixedQuarters(_woodStock));
                case BrushTool.Recurso: return TileBrush.ForResource(_resourceIndex == 0 ? null : ResourceIds()[_resourceIndex]);
                case BrushTool.Camino: return TileBrush.ForRoad(_road);
                case BrushTool.Fortificacion: return TileBrush.ForDefenseBonus(_defense);
                default: throw new InvalidOperationException("Este pincel no pinta una capa.");
            }
        }

        // El stock de madera se escribe en unidades y se guarda en cuartos (Fixed4).
        private static int FixedQuarters(float units) => Mathf.RoundToInt(units * 4f);

        private bool EnsureContext()
        {
            if (_context != null) return true;
            try
            {
                _context = _settings.BuildContext();
                return true;
            }
            catch (Exception exception) when (exception is ArgumentException || exception is InvalidOperationException)
            {
                SetStatus("No se puede pintar: " + exception.Message, MessageType.Error);
                return false;
            }
        }

        // Escribe en el asset solo lo que cambió (casillas y, si pintar agua la quitó, la Plaza de Armas) en un solo
        // ApplyModifiedProperties: SerializedObject registra el Undo y un trazo entero se deshace de una vez.
        private void WriteChanges(TileSpec[] before, OffsetCoord? plazaBefore, Action<SerializedObject> alsoWrite = null)
        {
            var serialized = new SerializedObject(_map);
            SerializedProperty tiles = serialized.FindProperty("_tiles");
            bool changed = false;
            for (int i = 0; i < _tiles.Length; i++)
            {
                if (SerializedTileWriter.Same(before[i], _tiles[i])) continue;
                SerializedTileWriter.Write(tiles.GetArrayElementAtIndex(i), _tiles[i]);
                changed = true;
            }
            if (!Nullable.Equals(plazaBefore, _plaza))
            {
                WritePlaza(serialized, _plaza);
                changed = true;
            }
            if (alsoWrite != null)
            {
                alsoWrite(serialized);
                changed = true;
            }
            if (changed) serialized.ApplyModifiedProperties();
            _garrisonDirty = true;
            SceneView.RepaintAll();
        }

        private static string Describe(string reasonKey)
        {
            switch (reasonKey)
            {
                case RiverRules.Water: return "No se puede pintar un río junto a una laguna.";
                case RiverRules.ReliefNotAllowed: return "El relieve de una de las dos casillas no admite río (allowsRiver).";
                case RiverRules.OutsideMap: return "Esa arista da hacia fuera del mapa.";
                case MapSpecEditing.PlazaOutsideMap: return "La Plaza de Armas debe estar dentro del mapa.";
                case TerrainLayerRules.Water: return "esa casilla es agua y solo admite terreno.";
                case TerrainLayerRules.NoResource: return "No se pueden poner recursos en terreno de ciudad o pueblo."; // 04 §12.3
                case SettlementEditing.IdEmpty: return "el pueblo necesita un id.";
                case SettlementEditing.IdDuplicated: return "ya existe un pueblo con ese id.";
                case SettlementEditing.IdInvalid: return "Id no válido: usa solo minúsculas sin tildes, dígitos y _."; // 04 §12.14
                case SettlementEditing.Unknown: return "ese pueblo no existe.";
                case SettlementEditing.Overlap: return "esa casilla ya es zona de otro pueblo: borra su zona antes.";
                case SpawnEditing.IdEmpty: return "falta elegir la unidad.";
                case SpawnEditing.OutsideMap: return "esa casilla está fuera del mapa.";
                case SpawnSideRules.WrongSide: return "ese id es del otro bando.";
                case SpawnSideRules.NotAllowed: return "ese id no se coloca como posición inicial (llega por evento).";
                case SpawnSideRules.UnknownUnit: return "ese id no está en la tabla de unidades.";
                case SpawnEditing.Occupied: return "ya hay una unidad en esa casilla (solo caben junto a ella el caballo y el animal de carga).";
                case BuildingEditing.Unknown: return "ese edificio no tiene definición.";
                case PlacementValidator.TileOccupied: return "la casilla ya tiene un edificio u obra: bórralo antes.";
                case PlacementValidator.ImpassableTerrain: return "el terreno es intransitable.";
                case PlacementValidator.ReliefForbidsBuilding: return "el relieve no admite edificios.";
                case PlacementValidator.TerrainNotAllowed: return "este edificio no se puede construir en ese terreno.";
                case PlacementValidator.ReliefNotAllowed: return "este edificio no se puede construir en ese relieve.";
                case PlacementValidator.MissingResource: return "el edificio exige en esa casilla un recurso de su clase de trabajo (Chacra = Cosecha, Corral = Rebaño).";
                default: return reasonKey;
            }
        }
    }
}
