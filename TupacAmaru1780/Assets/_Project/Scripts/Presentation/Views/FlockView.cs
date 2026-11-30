using System;
using System.Collections.Generic;
using TupacAmaru.Core.Events;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Horses;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Vision;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using TupacAmaru.Presentation.Motion;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Caballos guardados en cada Establo, caminando por su corral (#179, G10 fase 1): una figura por caballo
    /// <see cref="HorseLocation.InStable"/> de ese Establo, con el prefab de su pelaje (<see cref="UnitVisualSettings.LooseHorsePrefabFor"/>).
    /// Caminan con <c>walk</c> entre los anclajes <c>anchor_flock_NN</c> del prefab del establo y esperan en <c>idle</c>
    /// (<see cref="StableHerd"/>, a paso fijo y por hash: TC-3D-21). Los anclajes solo dan las posiciones: las figuras son hijas de esta
    /// vista, en el mundo, con <c>unitVisualScale</c> en su <c>Visual</c>, como un caballo suelto (decisión del humano, 30-11). La cantidad se actualiza con <see cref="HorsesChanged"/> (montar, guardar, criar). Con
    /// niebla, solo se ven y se animan en casillas que el jugador ve. El Animator del caballo (<c>AC_Caballo</c>) no une <c>walk</c> con
    /// nada: la vista cambia de estado con <c>CrossFade</c> y deja <c>Speed</c> en 0, así no entra en <c>run</c>. Solo lee el estado.
    /// </summary>
    public sealed class FlockView : MonoBehaviour
    {
        private const string AnchorPrefix = "anchor_flock_";
        private const int MaxAnchors = 32;
        private const float CrossFadeSeconds = 0.2f;

        // walk solo si va al menos a esta fracción de su velocidad máxima: arrancando o frenando a pocos cm/s, idle (el walk casi congelado
        // se leía como caminar hacia atrás). Y el clip nunca va a menos de esta fracción de su ritmo.
        private const float WalkSpeedFraction = 0.35f;
        private const float MinWalkAnimatorSpeed = 0.6f;
        private static readonly int SpeedId = Animator.StringToHash("Speed");
        // Ruta completa del estado (capa base): CrossFade la encuentra siempre; si el controlador nombra distinto la capa, se usa el nombre corto.
        private static readonly int WalkStateId = Animator.StringToHash("Base Layer.walk");
        private static readonly int IdleStateId = Animator.StringToHash("Base Layer.idle");
        private static readonly int WalkShortId = Animator.StringToHash("walk");
        private static readonly int IdleShortId = Animator.StringToHash("idle");

        [Tooltip("FlockSettings_Establo (#179). Vacío = los caballos guardados no se ven.")]
        [SerializeField] private FlockSettings _settings;

        [Tooltip("Diagnóstico (#179): escribe en la consola cada cambio walk/idle de los caballos del corral, con su estado real del Animator, " +
                 "su rumbo y su frente. Apagado en uso normal.")]
        [SerializeField] private bool _logStates;

        private sealed class HorseFigure
        {
            public GameObject Root;
            public Animator Animator;
            public Renderer[] Renderers;
            public bool Walking;
            public bool StateWarned;
        }

        private sealed class Corral
        {
            public HexCoord Tile;
            public float GroundY;
            public StableHerd Herd;
            public bool Hidden;
            public readonly Dictionary<int, HorseFigure> Figures = new Dictionary<int, HorseFigure>();
        }

        private readonly Dictionary<HexCoord, Corral> _corrals = new Dictionary<HexCoord, Corral>();
        private readonly Dictionary<HexCoord, List<int>> _stabled = new Dictionary<HexCoord, List<int>>();
        private readonly HashSet<HexCoord> _warned = new HashSet<HexCoord>();
        private readonly List<int> _stale = new List<int>();
        private HorseRegistry _horses;
        private MapView _map;
        private UnitVisualSettings _visual;
        private IVisibilityQuery _visibility;
        private Faction _player;
        private int _capacity;
        private IDisposable _horsesSubscription;
        private IDisposable _fogSubscription;

        /// <summary>
        /// Arma los corrales y escucha los cambios. <paramref name="stableCap"/> es el tope de caballos del Establo (<c>stableHorseCap</c>);
        /// <paramref name="visibility"/> puede ser <c>null</c> (sin niebla, todo se ve).
        /// </summary>
        public void Configure(HorseRegistry horses, MapView map, EventBus bus, UnitVisualSettings visual, int stableCap,
            IVisibilityQuery visibility, Faction player)
        {
            if (bus == null) throw new ArgumentNullException(nameof(bus));
            _horses = horses ?? throw new ArgumentNullException(nameof(horses));
            _map = map != null ? map : throw new ArgumentNullException(nameof(map));
            _visual = visual != null ? visual : throw new ArgumentNullException(nameof(visual));
            _capacity = Math.Max(1, stableCap);
            _visibility = visibility;
            _player = player;
            if (_settings == null)
            {
                Debug.LogWarning("FlockView: falta FlockSettings_Establo; los caballos del Establo no se ven.", this);
                return;
            }

            DisposeSubscriptions();
            _horsesSubscription = bus.Subscribe<HorsesChanged>(_ => Sync());
            _fogSubscription = bus.Subscribe<VisibilityChanged>(changed =>
            {
                if (changed.Faction == _player) RefreshFog();
            });
            Sync();
        }

        /// <summary>Caballos que se ven en el corral de <paramref name="stable"/>; 0 si no hay corral.</summary>
        public int CountAt(HexCoord stable) => _corrals.TryGetValue(stable, out Corral corral) ? corral.Herd.Count : 0;

        private void Sync()
        {
            foreach (List<int> ids in _stabled.Values) ids.Clear();
            foreach (Horse horse in _horses.Horses)
            {
                if (horse.Location != HorseLocation.InStable || !horse.Tile.HasValue) continue;
                if (!_stabled.TryGetValue(horse.Tile.Value, out List<int> ids)) _stabled[horse.Tile.Value] = ids = new List<int>();
                ids.Add(horse.Id.Value);
            }

            foreach (KeyValuePair<HexCoord, List<int>> pair in _stabled)
            {
                if (pair.Value.Count == 0 && !_corrals.ContainsKey(pair.Key)) continue;
                if (!_corrals.TryGetValue(pair.Key, out Corral corral) && !TryCreateCorral(pair.Key, out corral)) continue;
                corral.Herd.SetHorses(pair.Value);
                SyncFigures(corral);
            }
            RefreshFog();
        }

        private bool TryCreateCorral(HexCoord tile, out Corral corral)
        {
            corral = null;
            if (!_map.TryGetTileView(tile, out TileView tileView) || tileView.Building == null) return Warn(tile, "no hay edificio en la casilla");

            var xs = new List<float>();
            var zs = new List<float>();
            float groundY = 0f;
            for (int n = 1; n <= MaxAnchors; n++)
            {
                Transform anchor = tileView.Building.FindAnchor($"{AnchorPrefix}{n:00}");
                if (anchor == null) break;
                xs.Add(anchor.position.x);
                zs.Add(anchor.position.z);
                groundY += anchor.position.y;
            }
            if (xs.Count == 0) return Warn(tile, $"el edificio no tiene anclajes {AnchorPrefix}NN");

            corral = new Corral
            {
                Tile = tile,
                GroundY = groundY / xs.Count,
                Herd = new StableHerd(_capacity, _settings.ToParameters(), xs, zs, _settings.MinWait, _settings.MaxWait),
            };
            _corrals.Add(tile, corral);
            return true;
        }

        private bool Warn(HexCoord tile, string reason)
        {
            if (_warned.Add(tile)) Debug.LogWarning($"FlockView: el Establo de {tile} no muestra sus caballos: {reason}.", this);
            return false;
        }

        // Una figura por caballo del rebaño: crea las nuevas y quita las de los caballos que salieron.
        private void SyncFigures(Corral corral)
        {
            _stale.Clear();
            foreach (int id in corral.Figures.Keys) _stale.Add(id);
            for (int i = 0; i < corral.Herd.Count; i++)
            {
                int id = corral.Herd.HorseId(i);
                _stale.Remove(id);
                if (!corral.Figures.ContainsKey(id)) corral.Figures.Add(id, CreateFigure(corral, id));
            }
            foreach (int id in _stale)
            {
                if (corral.Figures.TryGetValue(id, out HorseFigure figure) && figure.Root != null) Destroy(figure.Root);
                corral.Figures.Remove(id);
            }
            Place(corral, 0f);
        }

        private HorseFigure CreateFigure(Corral corral, int horseId)
        {
            GameObject prefab = _visual.LooseHorsePrefabFor(horseId);
            GameObject root;
            // En el mundo, hijo de FlockView (sin rotación ni escala): así la orientación y la escala no dependen de la jerarquía importada
            // del edificio. Los anclajes solo dan las posiciones.
            if (prefab != null) root = Instantiate(prefab, transform, false);
            else
            {
                root = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                root.transform.SetParent(transform, false);
                root.transform.localScale = new Vector3(0.6f, 0.6f, 1.2f);
            }
            root.name = $"StableHorse_{horseId}";
            foreach (Collider collider in root.GetComponentsInChildren<Collider>(true)) Destroy(collider);
            // Un caballo mide lo mismo en el corral, suelto o montado (decisión del humano, 30-11): unitVisualScale en el Visual, como
            // LooseHorseViews.
            Transform horseVisual = root.transform.Find("Visual");
            if (horseVisual != null) horseVisual.localScale = Vector3.one * _visual.UnitVisualScale;

            var figure = new HorseFigure
            {
                Root = root,
                Animator = root.GetComponentInChildren<Animator>(),
                Renderers = root.GetComponentsInChildren<Renderer>(true),
            };
            // La posición la pone la vista cada cuadro: sin root motion, el Visual no se desplaza solo respecto de la raíz.
            if (figure.Animator != null) figure.Animator.applyRootMotion = false;
            if (figure.Animator != null)
            {
                figure.Animator.SetFloat(SpeedId, 0f);
                float offset = _settings.IdleOffsetMax * TileVisualHash.Unit01(horseId, 0, TileVisualHash.StreamFigureIdle);
                if (offset > 0f && figure.Animator.isActiveAndEnabled) figure.Animator.Update(offset);
            }
            return figure;
        }

        private void Update()
        {
            if (_settings == null) return;
            float dt = Time.deltaTime;
            foreach (Corral corral in _corrals.Values)
            {
                if (corral.Hidden || corral.Herd.Count == 0) continue; // fuera de la vista no se anima
                corral.Herd.Advance(dt);
                Place(corral, dt);
            }
        }

        private void Place(Corral corral, float dt)
        {
            StableHerd herd = corral.Herd;
            for (int i = 0; i < herd.Count; i++)
            {
                if (!corral.Figures.TryGetValue(herd.HorseId(i), out HorseFigure figure) || figure.Root == null) continue;
                Transform t = figure.Root.transform;
                t.position = new Vector3(herd.X(i), corral.GroundY, herd.Z(i));
                var facing = new Vector3(herd.HeadingX(i), 0f, herd.HeadingZ(i));
                if (facing.sqrMagnitude > 1e-6f)
                {
                    Quaternion target = Quaternion.LookRotation(facing, Vector3.up);
                    float step = _visual.TurnSpeed * dt;
                    t.rotation = dt <= 0f ? target : Quaternion.RotateTowards(t.rotation, target, step);
                }
                float speed = herd.Speed(i);
                // walk según la velocidad real: también si lo empuja otro caballo mientras espera (no se desliza en idle).
                bool walking = speed >= _settings.MaxSpeed * WalkSpeedFraction;
                Animate(figure, walking, speed, _visual.UnitVisualScale);
            }
        }

        private void Animate(HorseFigure figure, bool walking, float speed, float scale)
        {
            Animator animator = figure.Animator;
            if (animator == null || !animator.isActiveAndEnabled) return;
            if (walking != figure.Walking)
            {
                figure.Walking = walking;
                int full = walking ? WalkStateId : IdleStateId;
                int state = animator.HasState(0, full) ? full : walking ? WalkShortId : IdleShortId;
                if (animator.HasState(0, state)) animator.CrossFade(state, CrossFadeSeconds, 0);
                else if (!figure.StateWarned)
                {
                    figure.StateWarned = true;
                    Debug.LogWarning($"FlockView: el Animator de {figure.Root.name} no tiene el estado '{(walking ? "walk" : "idle")}'.", this);
                }
                if (_logStates) LogState(figure, walking, speed);
            }
            animator.speed = walking
                ? Mathf.Max(MinWalkAnimatorSpeed,
                    UnitMotion.AnimatorSpeed(Mathf.Max(speed, 0.02f), _settings.ClipWalkSpeed, Mathf.Max(0.01f, scale), _visual.MaxAnimatorSpeed))
                : 1f;
        }

        private void LogState(HorseFigure figure, bool walking, float speed)
        {
            Animator animator = figure.Animator;
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
            string current = info.IsName("walk") ? "walk" : info.IsName("idle") ? "idle" : info.IsName("run") ? "run" : "otro";
            Transform t = figure.Root.transform;
            Transform model = animator.transform;
            Debug.Log($"FlockView: {figure.Root.name} → {(walking ? "walk" : "idle")} (estado actual {current}, Speed {animator.GetFloat(SpeedId):0.00}, " +
                      $"velocidad {speed:0.00} m/s, applyRootMotion {animator.applyRootMotion}); frente raíz {t.forward:F2}, frente modelo {model.forward:F2}", figure.Root);
        }

        private void RefreshFog()
        {
            foreach (Corral corral in _corrals.Values)
            {
                corral.Hidden = _visibility != null && !_visibility.IsVisibleTo(_player, corral.Tile);
                foreach (HorseFigure figure in corral.Figures.Values)
                {
                    if (figure.Root == null) continue;
                    foreach (Renderer r in figure.Renderers)
                        if (r != null) r.enabled = !corral.Hidden;
                    if (figure.Animator != null) figure.Animator.enabled = !corral.Hidden;
                    if (!corral.Hidden) figure.Walking = !figure.Walking; // fuerza el CrossFade al volver a verse
                }
                if (!corral.Hidden) Place(corral, 0f);
            }
        }

        private void DisposeSubscriptions()
        {
            _horsesSubscription?.Dispose();
            _horsesSubscription = null;
            _fogSubscription?.Dispose();
            _fogSubscription = null;
        }

        private void OnDestroy() => DisposeSubscriptions();
    }
}
