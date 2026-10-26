using System;
using System.Collections.Generic;
using TupacAmaru.Core.Events;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Crea una <see cref="UnitView"/> por cada unidad del <see cref="UnitRoster"/> y la hace caminar cuando el Dominio publica
    /// <see cref="UnitMoved"/>. Solo lee el estado y escucha eventos: nunca modifica la partida. Entrega los límites de las
    /// unidades al picking (<see cref="IUnitBoundsSource"/>). Si falta el prefab del bando, usa una cápsula greybox para que la
    /// unidad se vea y se pueda seleccionar. Ver 11_TDD §6.20.
    /// </summary>
    public sealed class UnitViews : MonoBehaviour, IUnitBoundsSource
    {
        private readonly Dictionary<UnitId, UnitView> _views = new Dictionary<UnitId, UnitView>();
        private readonly List<UnitBounds> _bounds = new List<UnitBounds>();
        private MapView _map;
        private UnitVisualSettings _settings;
        private IDisposable _subscription;

        /// <summary>Límites actuales de todas las unidades, también mientras caminan.</summary>
        public IReadOnlyList<UnitBounds> Bounds
        {
            get
            {
                _bounds.Clear();
                foreach (UnitView view in _views.Values) _bounds.Add(view.Bounds);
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
            foreach (Unit unit in roster.Units) CreateView(unit);
            _subscription = bus.Subscribe<UnitMoved>(OnUnitMoved);
        }

        private void CreateView(Unit unit)
        {
            GameObject prefab = _settings.PrefabFor(unit.Side);
            GameObject instance = prefab != null ? Instantiate(prefab, transform) : CreateGreyboxCapsule();
            instance.transform.SetParent(transform, false);

            UnitView view = instance.GetComponent<UnitView>();
            if (view == null) view = instance.AddComponent<UnitView>();
            view.Initialize(unit.Id, unit.Position, _map, _settings);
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
            if (_views.TryGetValue(moved.Unit, out UnitView view)) view.WalkAlong(moved.Path);
        }

        private void OnDestroy() => _subscription?.Dispose();

        private void Clear()
        {
            _subscription?.Dispose();
            _subscription = null;
            foreach (UnitView view in _views.Values)
                if (view != null) Destroy(view.gameObject);
            _views.Clear();
        }
    }
}
