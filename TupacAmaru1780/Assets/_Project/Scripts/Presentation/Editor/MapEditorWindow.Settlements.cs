using System;
using System.Linq;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Map.Authoring;
using UnityEditor;
using UnityEngine;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// Pinceles de la entrega (c) de US-12: fortificación, pueblo y zona, edificio inicial y posiciones iniciales. Como
    /// el resto de la ventana, solo llama a las funciones puras de <c>Domain/Map/Authoring</c> y escribe el resultado en
    /// el asset con <c>SerializedObject</c> (un trazo o un clic = un paso de Undo). Ver 11_TDD §6.21.
    /// </summary>
    public sealed partial class MapEditorWindow
    {
        [SerializeField] private int _defense;
        [SerializeField] private int _settlementIndex;
        [SerializeField] private bool _cityZone;
        [SerializeField] private bool _eraseZone;
        [SerializeField] private string _newSettlementId = string.Empty;
        [SerializeField] private int _buildingIndex;
        [SerializeField] private bool _eraseBuilding;
        [SerializeField] private SpawnSide _spawnSide;
        [SerializeField] private int _unitIndex;
        [SerializeField] private bool _eraseSpawn;

        private SettlementSpec[] _settlements = new SettlementSpec[0];
        private SpawnSpec[] _spawns = new SpawnSpec[0];
        private string _garrisonId;
        private int _garrisonCount;
        private bool _garrisonDirty = true;

        // ---------- paneles ----------

        private void DrawFortificationTool()
        {
            _defense = Mathf.Max(0, EditorGUILayout.IntField("Fortificación (0 borra)", _defense));
            EditorGUILayout.HelpBox(
                "Bonus de defensa de la casilla (Cusco +2, Sacsayhuamán +3, 03_Balance §9). El pincel pinta el valor que pongas, " +
                "no pone ninguno por su cuenta. Una casilla de agua no admite fortificación.",
                MessageType.None);
        }

        private void DrawSettlementTool()
        {
            string[] ids = _settlements.Select(s => s.Id).ToArray();
            using (new EditorGUI.DisabledScope(ids.Length == 0))
            {
                _settlementIndex = Mathf.Clamp(EditorGUILayout.Popup("Pueblo", _settlementIndex, ids), 0, Mathf.Max(0, ids.Length - 1));
                _cityZone = EditorGUILayout.Toggle("Zona de ciudad (Tinta, Cusco)", _cityZone);
                _eraseZone = EditorGUILayout.Toggle("Borrar zona", _eraseZone);
            }
            if (ids.Length == 0) EditorGUILayout.HelpBox("Todavía no hay pueblos: crea el primero abajo.", MessageType.Info);

            EditorGUILayout.BeginHorizontal();
            _newSettlementId = EditorGUILayout.TextField("Nuevo pueblo (id)", _newSettlementId);
            if (GUILayout.Button("Agregar", GUILayout.Width(70f))) AddSettlement();
            EditorGUILayout.EndHorizontal();

            if (ids.Length > 0) DrawSettlementFields(ids[_settlementIndex]);
        }

        private void DrawSettlementFields(string id)
        {
            var serialized = new SerializedObject(_map);
            SerializedProperty element = serialized.FindProperty("_settlements").GetArrayElementAtIndex(_settlementIndex);

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(element.FindPropertyRelative("NeutralQuota"), new GUIContent("Cupo neutral"));
            EditorGUILayout.PropertyField(element.FindPropertyRelative("InitialControl"), new GUIContent("Control inicial"));
            EditorGUILayout.PropertyField(element.FindPropertyRelative("IsIndestructible"), new GUIContent("No se destruye (Cusco)"));
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(element.FindPropertyRelative("NameKey"), new GUIContent("Clave del nombre"));
            if (EditorGUI.EndChangeCheck())
            {
                SerializedProperty quota = element.FindPropertyRelative("NeutralQuota");
                quota.intValue = Mathf.Max(0, quota.intValue);
                serialized.ApplyModifiedProperties();
                _settlements = (SettlementSpec[])_map.Settlements.Clone();
            }

            EditorGUILayout.LabelField("Guarnición (se deriva de las posiciones realistas en su zona)", GarrisonCount(id) + " unidad(es)");
            if (GUILayout.Button("Quitar pueblo y su zona")) RemoveSettlement(id);
        }

        private void DrawBuildingTool()
        {
            string[] ids = _settings.Buildings.Where(b => b != null).Select(b => b.Id).ToArray();
            using (new EditorGUI.DisabledScope(ids.Length == 0))
            {
                _buildingIndex = Mathf.Clamp(EditorGUILayout.Popup("Edificio", _buildingIndex, ids), 0, Mathf.Max(0, ids.Length - 1));
                _eraseBuilding = EditorGUILayout.Toggle("Borrar edificio", _eraseBuilding);
            }
            EditorGUILayout.HelpBox(
                "Un clic coloca el edificio si el terreno, el relieve y el recurso de la casilla lo permiten (03_Balance §7.8); " +
                "si no, dice por qué. Para reemplazar uno, bórralo antes.",
                MessageType.None);
        }

        private void DrawSpawnTool()
        {
            _spawnSide = (SpawnSide)EditorGUILayout.EnumPopup("Bando", _spawnSide);
            string[] ids = SpawnUnitIds();
            using (new EditorGUI.DisabledScope(ids.Length == 0))
                _unitIndex = Mathf.Clamp(EditorGUILayout.Popup("Unidad, líder o marcador", _unitIndex, ids), 0, Mathf.Max(0, ids.Length - 1));
            _eraseSpawn = EditorGUILayout.Toggle("Borrar posiciones de la casilla", _eraseSpawn);
            EditorGUILayout.HelpBox(
                $"{_spawns.Length} posición(es) inicial(es). Una unidad por casilla; el caballo y el animal de carga pueden " +
                "compartirla. El agua no admite posiciones. Cada bando ve solo sus ids (tabla provisional en MapEditorSettings). " +
                "La guarnición de un pueblo se deriva de las realistas en su zona.",
                MessageType.None);
        }

        // ---------- pueblos ----------

        private void AddSettlement()
        {
            string id = _newSettlementId.Trim();
            ValidationResult result = SettlementEditing.TryAdd(_settlements, id, out SettlementSpec[] list);
            if (!result.IsValid)
            {
                SetStatus(Describe(result.ReasonKey), MessageType.Warning);
                return;
            }

            var serialized = new SerializedObject(_map);
            SerializedListWriter.WriteSettlements(serialized, list);
            serialized.ApplyModifiedProperties();
            _settlements = list;
            _settlementIndex = list.Length - 1;
            _newSettlementId = string.Empty;
            GUI.FocusControl(null);
            SetStatus($"Pueblo '{id}' agregado (clave del nombre place.{id}). Elige su zona con el pincel.", MessageType.Info);
        }

        private void RemoveSettlement(string id)
        {
            if (!EditorUtility.DisplayDialog("Quitar pueblo", $"¿Quitar '{id}' y borrar su zona del mapa?", "Quitar", "Cancelar")) return;

            TileSpec[] before = (TileSpec[])_tiles.Clone();
            SettlementEditing.TryRemove(_tiles, _settlements, id, out SettlementSpec[] list, out int cleared);
            WriteChanges(before, _plaza, serialized => SerializedListWriter.WriteSettlements(serialized, list));
            _settlements = list;
            _settlementIndex = Mathf.Clamp(_settlementIndex, 0, Mathf.Max(0, list.Length - 1));
            SetStatus($"Pueblo '{id}' quitado; se borró su zona ({cleared} casilla(s)).", MessageType.Info);
        }

        private int GarrisonCount(string id)
        {
            if (!_garrisonDirty && id == _garrisonId) return _garrisonCount;
            _garrisonId = id;
            _garrisonDirty = false;
            _garrisonCount = 0;
            if (!EnsureContext()) return 0;
            try
            {
                MapData data = MapLoader.Load(CurrentSpec(), _context.ResourceRules);
                _garrisonCount = data.GetSettlement(new SettlementId(id)).Garrison.Count;
            }
            catch (ArgumentException)
            {
                // Mapa incompleto (p. ej. un recurso sin reglas): el validador lo informa, aquí no hay nada que contar.
            }
            return _garrisonCount;
        }

        // ---------- pintado ----------

        private bool PaintZone(OffsetCoord offset)
        {
            if (_settlements.Length == 0)
            {
                SetStatus("Crea un pueblo antes de pintar su zona.", MessageType.Warning);
                return false;
            }
            if (!EnsureContext()) return false;

            MapSpecEditing.BrushIndices(_spec.Width, _spec.Height, offset, _radius, _brush);
            if (_eraseZone)
            {
                SettlementEditing.EraseZone(_tiles, _brush);
                return true;
            }

            BrushResult result = SettlementEditing.PaintZone(
                _tiles, _settlements, _brush, _settlements[_settlementIndex].Id, _cityZone ? ZoneKind.City : ZoneKind.Town, _context.Layers);
            if (result.Rejected > 0)
                SetStatus($"{result.Rejected} casilla(s) rechazadas: {Describe(result.RejectedReason)}", MessageType.Warning);
            return true;
        }

        private bool PaintBuilding(OffsetCoord offset)
        {
            if (!EnsureContext()) return false;
            int index = offset.Row * _spec.Width + offset.Col;

            if (_eraseBuilding) return BuildingEditing.Remove(_tiles, new[] { index }) > 0;

            string[] ids = _settings.Buildings.Where(b => b != null).Select(b => b.Id).ToArray();
            if (ids.Length == 0)
            {
                SetStatus("MapEditorSettings no tiene edificios.", MessageType.Warning);
                return false;
            }
            ValidationResult result = BuildingEditing.TryPlace(
                _tiles, index, ids[_buildingIndex], _context.Buildings, _context.Placement, _context.ResourceRules, _context.Layers);
            if (!result.IsValid) SetStatus($"No se puede colocar '{ids[_buildingIndex]}': {Describe(result.ReasonKey)}", MessageType.Warning);
            return result.IsValid;
        }

        // Ids que el bando elegido puede colocar, según la tabla provisional de MapEditorSettings.
        private string[] SpawnUnitIds() =>
            EnsureContext() ? _context.SpawnSides.AllowedIds(_spawnSide).ToArray() : new string[0];

        private void PaintSpawn(OffsetCoord offset)
        {
            if (!EnsureContext()) return;

            SpawnSpec[] list;
            if (_eraseSpawn)
            {
                if (SpawnEditing.RemoveAt(_spawns, offset, out list) > 0) WriteSpawns(list);
                return;
            }

            string[] ids = SpawnUnitIds();
            if (ids.Length == 0)
            {
                SetStatus("Ese bando no tiene ids que colocar: revisa la tabla de MapEditorSettings.", MessageType.Warning);
                return;
            }
            var spawn = new SpawnSpec(_spawnSide, ids[Mathf.Clamp(_unitIndex, 0, ids.Length - 1)], offset.Col, offset.Row);
            ValidationResult result = SpawnEditing.TryPlace(
                _spawns, _tiles, _spec.Width, _spec.Height, spawn, _context.Layers, _context.SpawnSides, out list);
            if (result.IsValid) WriteSpawns(list);
            else SetStatus($"No se puede colocar '{spawn.UnitId}': {Describe(result.ReasonKey)}", MessageType.Warning);
        }

        private void WriteSpawns(SpawnSpec[] list)
        {
            var serialized = new SerializedObject(_map);
            SerializedListWriter.WriteSpawns(serialized, list);
            serialized.ApplyModifiedProperties();
            _spawns = list;
            _garrisonDirty = true;
            SceneView.RepaintAll();
        }
    }
}
