using System;
using System.Collections.Generic;
using TupacAmaru.Core.Events;
using TupacAmaru.Data.Items;
using TupacAmaru.Data.Units;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Crea una <see cref="UnitView"/> por cada unidad del <see cref="UnitRoster"/> y la hace caminar cuando el Dominio publica
    /// <see cref="UnitMoved"/>. Solo lee el estado y escucha eventos: nunca modifica la partida. Entrega los límites de las
    /// unidades al picking (<see cref="IUnitBoundsSource"/>). Si falta el prefab del bando, usa una cápsula greybox para que la
    /// unidad se vea y se pueda seleccionar. Con la niebla configurada (US-06), oculta las unidades del otro bando que están en
    /// casillas que el jugador no ve (TC-3D-04) y las saca del picking. Ver 11_TDD §6.20.
    /// </summary>
    public sealed class UnitViews : MonoBehaviour, IUnitBoundsSource
    {
        [Header("Prop en la mano (#37)")]
        [Tooltip("Los EquipmentDefinition que pueden ir en la mano (lanza, huaraca, mosquete…). Uno sin _handProp no muestra nada.")]
        [SerializeField] private EquipmentDefinition[] _equipment = new EquipmentDefinition[0];

        [Header("Distintivo de profesión (#39)")]
        [Tooltip("Las ProfessionDefinition con el color de su prenda de cabeza (07 §6.3.2). Sin profesión, el neutro de UnitVisualSettings.")]
        [SerializeField] private ProfessionDefinition[] _professions = new ProfessionDefinition[0];

        private readonly Dictionary<UnitId, UnitView> _views = new Dictionary<UnitId, UnitView>();
        private readonly Dictionary<string, GameObject> _handProps = new Dictionary<string, GameObject>();
        private readonly Dictionary<string, string> _handBones = new Dictionary<string, string>();
        private readonly Dictionary<string, Color> _garmentColors = new Dictionary<string, Color>();
        private readonly List<UnitBounds> _bounds = new List<UnitBounds>();
        private MapView _map;
        private UnitVisualSettings _settings;
        private UnitRoster _roster;
        private IDisposable _subscription;
        private IDisposable _loadoutSubscription;
        private IDisposable _retiredSubscription;
        private IDisposable _fogSubscription;
        private IVisibilityQuery _visibility;
        private Faction _player;

        /// <summary>Límites actuales de todas las unidades, también mientras caminan.</summary>
        public IReadOnlyList<UnitBounds> Bounds
        {
            get
            {
                _bounds.Clear();
                foreach (UnitView view in _views.Values)
                    if (!view.IsHidden) _bounds.Add(view.Bounds);
                return _bounds;
            }
        }

        public bool TryGetView(UnitId id, out UnitView view) => _views.TryGetValue(id, out view);

        /// <summary>Crea la vista de todas las unidades y se suscribe a los movimientos.</summary>
        public void Build(UnitRoster roster, MapView map, EventBus bus, UnitVisualSettings settings)
        {
            if (roster == null) throw new ArgumentNullException(nameof(roster));
            if (bus == null) throw new ArgumentNullException(nameof(bus));
            _map = map != null ? map : throw new ArgumentNullException(nameof(map));
            _settings = settings != null ? settings : throw new ArgumentNullException(nameof(settings));

            Clear();
            _roster = roster;
            IndexHandProps();
            IndexGarments();
            foreach (Unit unit in roster.Units) CreateView(unit);
            _subscription = bus.Subscribe<UnitMoved>(OnUnitMoved);
            _loadoutSubscription = bus.Subscribe<UnitLoadoutChanged>(OnUnitLoadoutChanged);
            _retiredSubscription = bus.Subscribe<UnitRetired>(OnUnitRetired);
        }

        // Se retiró a su pueblo (#30): sale del mapa sin animación de muerte (05 §9, AGENTS §7).
        private void OnUnitRetired(UnitRetired retired)
        {
            if (!_views.TryGetValue(retired.Unit, out UnitView view)) return;
            _views.Remove(retired.Unit);
            if (view != null) Destroy(view.gameObject);
        }

        // Id del objeto → prefab de la mano, de los datos (sin ids en el código). Los que no tienen _handProp no entran.
        private void IndexHandProps()
        {
            _handProps.Clear();
            _handBones.Clear();
            foreach (EquipmentDefinition item in _equipment)
            {
                if (item == null || item.HandProp == null || string.IsNullOrEmpty(item.Id)) continue;
                _handProps[item.Id] = item.HandProp;
                if (item.HandBone != null) _handBones[item.Id] = item.HandBone; // hueso propio (#38); sin él, la mano
            }
        }

        // Id de la profesión → color de su prenda, de los datos (sin ids en el código).
        private void IndexGarments()
        {
            _garmentColors.Clear();
            foreach (ProfessionDefinition profession in _professions)
                if (profession != null && !string.IsNullOrEmpty(profession.Id)) _garmentColors[profession.Id] = profession.GarmentColor;
        }

        private Color? GarmentOf(Unit unit) =>
            GarmentTint.ColorFor(unit.Loadout.ProfessionId, _garmentColors, _settings.NeutralGarmentColor);

        private GameObject HandPropOf(Unit unit) =>
            unit.Loadout.EquipmentId != null && _handProps.TryGetValue(unit.Loadout.EquipmentId, out GameObject prop) ? prop : null;

        private string HandBoneOf(Unit unit) =>
            unit.Loadout.EquipmentId != null && _handBones.TryGetValue(unit.Loadout.EquipmentId, out string bone) ? bone : null;

        // Equipar o desequipar (#32) cambia el prop de la mano (#37).
        private void OnUnitLoadoutChanged(UnitLoadoutChanged changed)
        {
            if (_views.TryGetValue(changed.Unit, out UnitView view) && _roster.TryGet(changed.Unit, out Unit unit))
            {
                view.SetHandProp(HandPropOf(unit), HandBoneOf(unit));
                view.SetGarmentColor(GarmentOf(unit)); // cambiar de profesión también cambia el color (TC-3D-20)
            }
        }

        /// <summary>
        /// Activa la niebla: oculta las unidades del otro bando en casillas que <paramref name="playerFaction"/> no ve y se
        /// actualiza con <see cref="VisibilityChanged"/>. Hay que llamarlo después de <see cref="Build"/>.
        /// </summary>
        public void ConfigureFog(IVisibilityQuery visibility, Faction playerFaction, EventBus bus)
        {
            if (bus == null) throw new ArgumentNullException(nameof(bus));
            _visibility = visibility ?? throw new ArgumentNullException(nameof(visibility));
            _player = playerFaction;

            _fogSubscription?.Dispose();
            _fogSubscription = bus.Subscribe<VisibilityChanged>(changed =>
            {
                if (changed.Faction == _player) RefreshFog();
            });
            RefreshFog();
        }

        private void RefreshFog()
        {
            if (_visibility == null) return;
            foreach (UnitView view in _views.Values)
                view.SetHidden(view.Side != _player && !_visibility.IsVisibleTo(_player, view.Coord));
        }

        private void CreateView(Unit unit)
        {
            GameObject prefab = _settings.PrefabFor(unit.Side);
            GameObject instance = prefab != null ? Instantiate(prefab, transform) : CreateGreyboxCapsule();
            instance.transform.SetParent(transform, false);

            UnitView view = instance.GetComponent<UnitView>();
            if (view == null) view = instance.AddComponent<UnitView>();
            view.Initialize(unit.Id, unit.Side, unit.Position, _map, _settings);
            view.SetHandProp(HandPropOf(unit), HandBoneOf(unit));
            view.SetGarmentColor(GarmentOf(unit));
            _views.Add(unit.Id, view);
        }

        // Respaldo si no hay prefab asignado: una cápsula con el pivote en los pies y la altura de picking, para no perder la unidad.
        private GameObject CreateGreyboxCapsule()
        {
            float height = _settings.FallbackPickHeight;
            float diameter = _settings.FallbackPickRadius * 2f;
            var root = new GameObject("Unit_Greybox");

            GameObject capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.transform.SetParent(root.transform, false);
            capsule.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            capsule.transform.localScale = new Vector3(diameter, height * 0.5f, diameter); // la cápsula base mide 2 m de alto
            var collider = capsule.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            return root;
        }

        private void OnUnitMoved(UnitMoved moved)
        {
            if (!_views.TryGetValue(moved.Unit, out UnitView view)) return;

            // Una emboscada en la primera casilla deja la ruta en solo el origen: no hay nada que caminar.
            if (moved.Path.Count >= 2) view.WalkAlong(moved.Path);
            RefreshFog();
        }

        private void OnDestroy()
        {
            _subscription?.Dispose();
            _fogSubscription?.Dispose();
            _loadoutSubscription?.Dispose();
            _retiredSubscription?.Dispose();
        }

        private void Clear()
        {
            _subscription?.Dispose();
            _subscription = null;
            _loadoutSubscription?.Dispose();
            _loadoutSubscription = null;
            _retiredSubscription?.Dispose();
            _retiredSubscription = null;
            _fogSubscription?.Dispose();
            _fogSubscription = null;
            foreach (UnitView view in _views.Values)
                if (view != null) Destroy(view.gameObject);
            _views.Clear();
        }
    }
}
