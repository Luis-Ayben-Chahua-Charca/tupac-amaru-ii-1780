using System;
using System.Collections.Generic;
using TupacAmaru.Core.Events;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Horses;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Vision;
using TupacAmaru.Presentation.Config;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Muestra los caballos sueltos del <see cref="HorseRegistry"/> (#34; 11 §6.9): uno por caballo <see cref="HorseLocation.Loose"/>, en su
    /// casilla, con el prefab de su pelaje (<see cref="UnitVisualSettings.LooseHorsePrefabFor"/>). Los guardados en el Establo y los
    /// montados no se ven aparte. Se actualiza con <see cref="HorsesChanged"/>; con niebla, los caballos de otro bando solo se ven en
    /// casillas que el jugador ve. Sin prefab usa una cápsula greybox tumbada. Encima lleva el marcador de herradura (07 §6.3.3, ART-U14):
    /// del color del dueño, en ámbar si corre riesgo de captura (<see cref="HorseCaptureRule.IsAtRisk"/>; se recalcula cuando una unidad se
    /// mueve o se retira). El marcador mira siempre a la cámara. Solo lee el estado: nunca modifica la partida.
    /// </summary>
    public sealed class LooseHorseViews : MonoBehaviour
    {
        private const string VisualChild = "Visual";
        private const string MarkerChild = "HorseMarker";

        private readonly Dictionary<HorseId, GameObject> _views = new Dictionary<HorseId, GameObject>();
        private readonly List<HorseId> _stale = new List<HorseId>();
        private readonly Dictionary<HorseId, SpriteRenderer> _markers = new Dictionary<HorseId, SpriteRenderer>();
        private HorseRegistry _horses;
        private HorseCaptureRule _capture;
        private Camera _camera;
        private IDisposable _movedSubscription;
        private IDisposable _retiredSubscription;
        private MapView _map;
        private UnitVisualSettings _settings;
        private IVisibilityQuery _visibility;
        private Faction _player;
        private IDisposable _horsesSubscription;
        private IDisposable _fogSubscription;

        /// <summary>Arma las vistas y escucha los cambios. <paramref name="visibility"/> puede ser <c>null</c> (sin niebla, todo se ve).</summary>
        public void Configure(
            HorseRegistry horses, HorseCaptureRule capture, MapView map, EventBus bus, UnitVisualSettings settings, IVisibilityQuery visibility,
            Faction player)
        {
            if (bus == null) throw new ArgumentNullException(nameof(bus));
            _horses = horses ?? throw new ArgumentNullException(nameof(horses));
            _capture = capture ?? throw new ArgumentNullException(nameof(capture));
            _map = map != null ? map : throw new ArgumentNullException(nameof(map));
            _settings = settings != null ? settings : throw new ArgumentNullException(nameof(settings));
            _visibility = visibility;
            _player = player;

            DisposeSubscriptions();
            _horsesSubscription = bus.Subscribe<HorsesChanged>(_ => Sync());
            _movedSubscription = bus.Subscribe<UnitMoved>(_ => RefreshMarkers());       // una unidad propia llega o se va: cambia el riesgo
            _retiredSubscription = bus.Subscribe<UnitRetired>(_ => RefreshMarkers());
            _fogSubscription = bus.Subscribe<VisibilityChanged>(changed =>
            {
                if (changed.Faction == _player) RefreshFog();
            });
            Sync();
        }

        private void Sync()
        {
            if (_horses == null) return;

            _stale.Clear();
            foreach (KeyValuePair<HorseId, GameObject> entry in _views)
                if (!_horses.TryGet(entry.Key, out Horse horse) || horse.Location != HorseLocation.Loose) _stale.Add(entry.Key);
            foreach (HorseId id in _stale)
            {
                if (_views[id] != null) Destroy(_views[id]);
                _views.Remove(id);
                _markers.Remove(id);
            }

            foreach (Horse horse in _horses.Horses)
            {
                if (horse.Location != HorseLocation.Loose || !horse.Tile.HasValue) continue;
                if (!_views.TryGetValue(horse.Id, out GameObject view) || view == null)
                {
                    view = CreateView(horse);
                    _views[horse.Id] = view;
                    SpriteRenderer marker = CreateMarker(view.transform);
                    if (marker != null) _markers[horse.Id] = marker;
                }
                view.transform.position = _map.GetSurfacePoint(horse.Tile.Value);
            }
            RefreshMarkers();
            RefreshFog();
        }

        // Herradura sobre el lomo, a escala del mundo (no hereda la escala de Visual). Sin sprite en los datos no hay marcador.
        private SpriteRenderer CreateMarker(Transform parent)
        {
            Sprite sprite = _settings.HorseMarkerSprite;
            if (sprite == null) return null;

            var marker = new GameObject(MarkerChild);
            marker.transform.SetParent(parent, false);
            marker.transform.localPosition = new Vector3(0f, _settings.HorseMarkerHeight, 0f);
            float size = _settings.HorseMarkerSize;
            Vector2 native = sprite.bounds.size;
            float scale = native.x > 0f ? size / native.x : 1f;
            marker.transform.localScale = new Vector3(scale, scale, scale);
            var renderer = marker.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            return renderer;
        }

        private void RefreshMarkers()
        {
            if (_horses == null) return;
            foreach (KeyValuePair<HorseId, SpriteRenderer> entry in _markers)
            {
                if (entry.Value == null || !_horses.TryGet(entry.Key, out Horse horse)) continue;
                entry.Value.color = _settings.HorseMarkerColor(horse.Side, _capture.IsAtRisk(horse));
            }
        }

        // El marcador mira a la cámara (billboard), como una etiqueta.
        private void LateUpdate()
        {
            if (_markers.Count == 0) return;
            if (_camera == null) _camera = Camera.main;
            if (_camera == null) return;
            Quaternion facing = _camera.transform.rotation;
            foreach (SpriteRenderer marker in _markers.Values)
                if (marker != null) marker.transform.rotation = facing;
        }

        private GameObject CreateView(Horse horse)
        {
            GameObject prefab = _settings.LooseHorsePrefabFor(horse.Id.Value);
            GameObject instance = prefab != null ? Instantiate(prefab, transform) : CreateGreyboxCapsule();
            instance.transform.SetParent(transform, false);
            instance.name = "Horse_" + horse.Id;

            // Contrato del Design Master (#65): raíz y Visual a escala 1; la escala de la categoría la pone la vista sobre Visual.
            Transform visual = instance.transform.Find(VisualChild);
            float scale = _settings.UnitVisualScale;
            (visual != null ? visual : instance.transform).localScale = new Vector3(scale, scale, scale);
            return instance;
        }

        private void RefreshFog()
        {
            if (_horses == null) return;
            foreach (KeyValuePair<HorseId, GameObject> entry in _views)
            {
                if (entry.Value == null || !_horses.TryGet(entry.Key, out Horse horse) || !horse.Tile.HasValue) continue;
                bool visible = _visibility == null || horse.Side == _player || _visibility.IsVisibleTo(_player, horse.Tile.Value);
                entry.Value.SetActive(visible);
            }
        }

        // Respaldo sin prefab: una cápsula tumbada (el lomo del caballo) con el pivote en el suelo, a escala 1 antes de unitVisualScale.
        private static GameObject CreateGreyboxCapsule()
        {
            var root = new GameObject("Horse_Greybox");
            var visual = new GameObject(VisualChild);
            visual.transform.SetParent(root.transform, false);

            GameObject capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.transform.SetParent(visual.transform, false);
            capsule.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            capsule.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); // eje largo hacia +Z, el frente
            capsule.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);
            var collider = capsule.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            return root;
        }

        private void OnDestroy() => DisposeSubscriptions();

        private void DisposeSubscriptions()
        {
            _horsesSubscription?.Dispose();
            _fogSubscription?.Dispose();
            _movedSubscription?.Dispose();
            _retiredSubscription?.Dispose();
        }
    }
}
