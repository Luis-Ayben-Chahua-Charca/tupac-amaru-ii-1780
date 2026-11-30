using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using TupacAmaru.Presentation.Motion;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Una unidad vista como grupo de figuras (#179, G9): va en la raíz de la unidad, junto a <see cref="UnitView"/>, que sigue siendo la
    /// unidad (casilla, ruta, selección, picking y niebla). Las figuras siguen a la raíz en formación con un <see cref="Flock"/> a paso fijo
    /// hacia sus puestos (<see cref="FormationSlots"/>) y se reagrupan al llegar. Cuántas se ven lo dice <see cref="SetCount"/>
    /// (<see cref="FigureCount"/>); las que sobran se retiran caminando hacia el borde de la casilla y se encogen (provisional hasta el
    /// fundido de #58; nunca caen ni mueren, AGENTS §7). En reposo hacen <c>idle</c> con un desfase por figura; trabajando, el bool
    /// <c>Work</c> si el Animator lo tiene (#46). Cada figura lleva el prop de la mano (#37) y el color de la prenda (#39) con un solo
    /// <see cref="MaterialPropertyBlock"/>. Oculta por la niebla, no se ve ni se anima: las figuras quedan en sus puestos. Solo vista.
    /// </summary>
    public sealed class UnitGroupView : MonoBehaviour
    {
        private const string VisualName = "Visual";
        private const float MovingSpeed = 0.05f;
        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int IdleVariantId = Animator.StringToHash("IdleVariant");
        private static readonly int WorkId = Animator.StringToHash("Work");
        private static readonly int IdleStateId = Animator.StringToHash("idle");

        private sealed class Figure
        {
            public int Index;
            public GameObject Root;
            public Transform Visual;
            public Animator Animator;
            public bool HasWork;
            public Renderer[] Renderers;
            public GameObject HandProp;
            public MaterialPropertyBlock Block;
            public bool BoneWarned;

            // Retirada (#179, Q5): camina hacia afuera y se encoge.
            public float RetreatTime;
            public Vector3 RetreatDirection;
        }

        private readonly List<Figure> _figures = new List<Figure>();
        private readonly List<Figure> _retiring = new List<Figure>();
        private UnitVisualSettings _visual;
        private FlockSettings _settings;
        private Flock _flock;
        private Faction _side;
        private int _unitId;
        private bool _hidden;
        private bool _working;
        private GameObject _handPropSource;
        private string _handBone;
        private Color? _garment;

        /// <summary>Figuras que se ven ahora (sin contar las que se retiran).</summary>
        public int Count => _figures.Count;

        /// <summary>Figuras que todavía se retiran.</summary>
        public int RetiringCount => _retiring.Count;

        /// <summary>Radio que ocupa el grupo (m): el anillo de puestos más el de una figura; para el picking.</summary>
        public float FootprintRadius => _settings != null && _visual != null ? _settings.SlotRadius + _visual.FallbackPickRadius : 0f;

        public void Initialize(int unitId, Faction side, UnitVisualSettings visual, FlockSettings settings, int count)
        {
            _visual = visual != null ? visual : throw new ArgumentNullException(nameof(visual));
            _settings = settings != null ? settings : throw new ArgumentNullException(nameof(settings));
            _unitId = unitId;
            _side = side;
            int capacity = Math.Max(settings.FiguresPerUnit, settings.MountedFiguresPerUnit);
            _flock = new Flock(capacity, settings.ToParameters());
            SetCount(count, true);
        }

        /// <summary>
        /// Cambia cuántas figuras se ven. Con <paramref name="instant"/> (montar, desmontar, crear) aparecen o desaparecen al momento;
        /// si no (PV), las que sobran se retiran caminando. Las nuevas aparecen en su puesto.
        /// </summary>
        public void SetCount(int count, bool instant)
        {
            count = Mathf.Clamp(count, 0, _flock.Capacity);
            while (_figures.Count > count)
            {
                Figure last = _figures[_figures.Count - 1];
                _figures.RemoveAt(_figures.Count - 1);
                _flock.RemoveLast();
                if (instant || _settings.RetreatWalkSeconds + _settings.RetreatShrinkSeconds <= 0f) Destroy(last.Root);
                else StartRetreat(last);
            }
            while (_figures.Count < count) AddFigure(_figures.Count, count);
            SnapIfHidden();
        }

        /// <summary>La unidad trabaja una casilla (#9): las figuras quietas usan el bool <c>Work</c> si el Animator lo tiene (#46).</summary>
        public void SetWorking(bool working) => _working = working;

        public void SetHidden(bool hidden)
        {
            _hidden = hidden;
            foreach (Figure figure in _figures) ApplyHidden(figure);
            foreach (Figure figure in _retiring) ApplyHidden(figure);
            SnapIfHidden();
        }

        /// <summary>Prop de la mano en cada figura (#37, #38); <c>null</c> lo quita. Ver <see cref="UnitView.SetHandProp"/>.</summary>
        public void SetHandProp(GameObject prefab, string boneName)
        {
            _handPropSource = prefab;
            _handBone = HandProp.BoneNameFor(boneName, _visual.HandBoneName);
            foreach (Figure figure in _figures) ApplyHandProp(figure);
        }

        /// <summary>Color de la prenda (ranura 2, #39) en cada figura; <c>null</c> no pinta.</summary>
        public void SetGarmentColor(Color? color)
        {
            _garment = color;
            foreach (Figure figure in _figures) ApplyGarment(figure);
        }

        private void AddFigure(int index, int count)
        {
            GameObject prefab = _visual.FigurePrefabFor(_side, _unitId, index);
            GameObject root = prefab != null ? Instantiate(prefab, transform, false) : CreateGreyboxFigure();
            root.transform.SetParent(transform, false);
            root.name = $"Figure_{index:00}";
            // Una figura no es una unidad: sin UnitView propio ni collider (la selección va por la raíz).
            foreach (UnitView stray in root.GetComponentsInChildren<UnitView>(true)) Destroy(stray);
            foreach (Collider collider in root.GetComponentsInChildren<Collider>(true)) Destroy(collider);

            var figure = new Figure
            {
                Index = index,
                Root = root,
                Visual = root.transform.Find(VisualName),
                Animator = root.GetComponentInChildren<Animator>(),
                Block = new MaterialPropertyBlock(),
            };
            if (figure.Visual != null) figure.Visual.localScale = Vector3.one * FigureScale;
            if (figure.Animator != null) figure.Animator.applyRootMotion = false; // la posición la pone la bandada
            figure.HasWork = HasParameter(figure.Animator, WorkId);
            figure.Renderers = root.GetComponentsInChildren<Renderer>(true);

            FormationSlots.Local(index, Math.Max(1, count), _settings.SlotRadius, _settings.SlotJitter, _unitId, out float lx, out float lz);
            Vector3 origin = transform.position;
            Vector3 forward = Forward();
            FormationSlots.ToWorld(lx, lz, origin.x, origin.z, forward.x, forward.z, out float wx, out float wz);
            _flock.Add(wx, wz, forward.x, forward.z);
            root.transform.SetPositionAndRotation(new Vector3(wx, origin.y, wz), Quaternion.LookRotation(forward, Vector3.up));

            StartIdle(figure);
            _figures.Add(figure);
            ApplyHandProp(figure);
            ApplyGarment(figure);
            ApplyHidden(figure);
        }

        // Desfase del idle por figura (hash del id de la unidad y del índice): el grupo no respira al unísono.
        private void StartIdle(Figure figure)
        {
            if (figure.Animator == null) return;
            figure.Animator.SetFloat(SpeedId, 0f);
            figure.Animator.SetInteger(IdleVariantId, 0);
            float offset = _settings.IdleOffsetMax * TileVisualHash.Unit01(_unitId, figure.Index, TileVisualHash.StreamFigureIdle);
            if (offset <= 0f || !figure.Animator.isActiveAndEnabled) return;
            if (figure.Animator.HasState(0, IdleStateId)) figure.Animator.Play(IdleStateId, 0, 0f);
            figure.Animator.Update(offset);
        }

        private void LateUpdate()
        {
            if (_flock == null) return;
            float dt = Time.deltaTime;
            UpdateRetiring(dt);
            if (_hidden) return; // fuera de la vista no se anima: SnapIfHidden ya las dejó en sus puestos

            UpdateTargets();
            _flock.Advance(dt);

            float y = transform.position.y;
            Vector3 unitForward = Forward();
            for (int i = 0; i < _figures.Count; i++)
            {
                Figure figure = _figures[i];
                float speed = _flock.Speed(i);
                Transform t = figure.Root.transform;
                t.position = new Vector3(_flock.X(i), y, _flock.Z(i));
                Vector3 facing = speed > MovingSpeed ? new Vector3(_flock.HeadingX(i), 0f, _flock.HeadingZ(i)) : unitForward;
                Turn(t, facing, dt);
                Animate(figure, speed);
            }
        }

        // Puesto de cada figura alrededor de la raíz, en el marco de la unidad (mira a donde camina).
        private void UpdateTargets()
        {
            Vector3 origin = transform.position;
            Vector3 forward = Forward();
            int count = _figures.Count;
            for (int i = 0; i < count; i++)
            {
                FormationSlots.Local(i, count, _settings.SlotRadius, _settings.SlotJitter, _unitId, out float lx, out float lz);
                FormationSlots.ToWorld(lx, lz, origin.x, origin.z, forward.x, forward.z, out float wx, out float wz);
                _flock.SetTarget(i, wx, wz);
            }
        }

        private void SnapIfHidden()
        {
            if (!_hidden || _flock == null) return;
            UpdateTargets();
            float y = transform.position.y;
            for (int i = 0; i < _figures.Count; i++)
            {
                _flock.Teleport(i, _flock.TargetX(i), _flock.TargetZ(i));
                _figures[i].Root.transform.position = new Vector3(_flock.X(i), y, _flock.Z(i));
            }
        }

        private void Animate(Figure figure, float speed)
        {
            Animator animator = figure.Animator;
            if (animator == null) return;
            bool moving = speed > MovingSpeed;
            animator.SetFloat(SpeedId, moving ? speed : 0f);
            if (figure.HasWork) animator.SetBool(WorkId, _working && !moving);
            animator.speed = UnitMotion.AnimatorSpeed(moving ? speed : 0f, _settings.ClipWalkSpeed, FigureScale,
                _visual.MaxAnimatorSpeed);
        }

        private void Turn(Transform t, Vector3 facing, float dt)
        {
            if (facing.sqrMagnitude < 1e-6f) return;
            Quaternion target = Quaternion.LookRotation(facing, Vector3.up);
            float step = _visual.TurnSpeed * dt;
            t.rotation = step > 0f ? Quaternion.RotateTowards(t.rotation, target, step) : target;
        }

        // Q5 (provisional, [D]): camina hacia el borde de la casilla y se encoge hasta desaparecer. No es una muerte: la figura se va.
        private void StartRetreat(Figure figure)
        {
            Vector3 away = figure.Root.transform.position - transform.position;
            away.y = 0f;
            if (away.sqrMagnitude < 1e-4f) away = -Forward(); // la del centro sale hacia atrás
            figure.RetreatDirection = away.normalized;
            figure.RetreatTime = 0f;
            _retiring.Add(figure);
        }

        private void UpdateRetiring(float dt)
        {
            float walk = _settings.RetreatWalkSeconds;
            float shrink = _settings.RetreatShrinkSeconds;
            for (int i = _retiring.Count - 1; i >= 0; i--)
            {
                Figure figure = _retiring[i];
                figure.RetreatTime += dt;
                Transform t = figure.Root.transform;
                if (figure.RetreatTime <= walk)
                {
                    t.position += figure.RetreatDirection * (_settings.MaxSpeed * 0.6f * dt);
                    Turn(t, figure.RetreatDirection, dt);
                    Animate(figure, _settings.MaxSpeed * 0.6f);
                    continue;
                }

                float k = shrink > 0f ? 1f - Mathf.Clamp01((figure.RetreatTime - walk) / shrink) : 0f;
                if (figure.Visual != null) figure.Visual.localScale = Vector3.one * (FigureScale * k);
                Animate(figure, 0f);
                if (k > 0f) continue;
                _retiring.RemoveAt(i);
                Destroy(figure.Root);
            }
        }

        private void ApplyHidden(Figure figure)
        {
            foreach (Renderer r in figure.Renderers)
                if (r != null) r.enabled = !_hidden;
            if (figure.Animator != null) figure.Animator.enabled = !_hidden;
        }

        private void ApplyHandProp(Figure figure)
        {
            HandProp.Remove(figure.HandProp);
            figure.HandProp = null;
            if (_handPropSource != null)
            {
                Transform bone = HandProp.FindBone(figure.Root.transform, _handBone);
                if (bone != null)
                    figure.HandProp = HandProp.Attach(bone, _handPropSource, figure.Visual != null ? figure.Visual : figure.Root.transform);
                else if (!figure.BoneWarned)
                {
                    figure.BoneWarned = true;
                    Debug.LogWarning($"{name}/{figure.Root.name}: no tiene el hueso '{_handBone}'; el prop '{_handPropSource.name}' no se muestra.", this);
                }
            }
            figure.Renderers = figure.Root.GetComponentsInChildren<Renderer>(true);
            ApplyHidden(figure);
            ApplyGarment(figure);
        }

        // Un solo bloque por figura para sus ranuras (prenda hoy; el destello de #58 se suma aquí, sin otro escritor).
        private void ApplyGarment(Figure figure)
        {
            if (_garment == null) return;
            GarmentTint.Paint(figure.Renderers, _garment.Value, figure.Block);
        }

        // Escala del Visual de cada figura: la de todas las unidades (unitVisualScale, un solo dato; #37, decisión del humano, 28-11).
        private float FigureScale => _visual.UnitVisualScale;

        private Vector3 Forward()
        {
            Vector3 forward = transform.forward;
            forward.y = 0f;
            return forward.sqrMagnitude > 1e-6f ? forward.normalized : Vector3.forward;
        }

        private static bool HasParameter(Animator animator, int id)
        {
            if (animator == null || animator.runtimeAnimatorController == null) return false;
            foreach (AnimatorControllerParameter parameter in animator.parameters)
                if (parameter.nameHash == id && parameter.type == AnimatorControllerParameterType.Bool) return true;
            return false;
        }

        // Respaldo sin prefab: una cápsula pequeña con el pivote en los pies.
        private GameObject CreateGreyboxFigure()
        {
            float height = _visual.FallbackPickHeight;
            float diameter = _visual.FallbackPickRadius;
            var root = new GameObject("Figure_Greybox");
            var visual = new GameObject(VisualName);
            visual.transform.SetParent(root.transform, false);
            GameObject capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.transform.SetParent(visual.transform, false);
            // El Visual lleva unitVisualScale: se divide por ella para que la cápsula mida en el mundo la altura de picking (la base mide 2 m).
            float scale = Mathf.Max(0.01f, FigureScale);
            capsule.transform.localPosition = new Vector3(0f, height * 0.5f / scale, 0f);
            capsule.transform.localScale = new Vector3(diameter, height * 0.5f, diameter) / scale;
            return root;
        }

        private void OnDestroy()
        {
            foreach (Figure figure in _retiring)
                if (figure.Root != null) Destroy(figure.Root);
            _retiring.Clear();
        }
    }
}
