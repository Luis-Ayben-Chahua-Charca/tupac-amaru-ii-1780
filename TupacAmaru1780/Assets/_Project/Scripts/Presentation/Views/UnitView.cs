using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using TupacAmaru.Presentation.Motion;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Vista de una unidad (US-05): se apoya en la superficie de su casilla, camina por la ruta ejecutada a la velocidad visual
    /// del asset y mueve el <c>Animator</c> (<c>Speed</c>, <c>IdleVariant</c>, <c>Animator.speed</c>) con la regla de 07 §5.3.
    /// Solo lee el estado de juego: la lógica ya terminó cuando camina. No escribe el color (el escritor único de
    /// <c>MaterialPropertyBlock</c> es de otra historia). Busca el <c>Animator</c> con <c>GetComponentInChildren</c> y
    /// funciona sin él (placeholder). La escala es <c>unitVisualScale</c> de los ajustes, aplicada al hijo <c>Visual</c> (#37); el picking, del
    /// <c>CapsuleCollider</c> de la raíz o, si no hay, del asset (decisión 25-10). Ver 11_TDD §6.20.
    /// </summary>
    public sealed class UnitView : MonoBehaviour
    {
        private const string VisualName = "Visual";
        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int IdleVariantId = Animator.StringToHash("IdleVariant");

        private MapView _map;
        private UnitVisualSettings _settings;
        private Animator _animator;
        private PathWalker _walker;
        private float _visualScale;
        private float _pickRadius;
        private float _pickHeight;
        private readonly List<WorldPoint> _points = new List<WorldPoint>();
        private Renderer[] _renderers;
        private Transform _visualRoot;
        private GameObject _handProp;
        private GameObject _handPropSource;
        private string _handPropBone;
        private bool _handBoneWarned;
        private Color? _garmentColor;
        private MaterialPropertyBlock _garmentBlock;
        private UnitGroupView _group;

        public UnitId Id { get; private set; }

        /// <summary>Prop que la unidad lleva en la mano ahora; <c>null</c> si no lleva (#37).</summary>
        public GameObject HandPropInstance => _handProp;

        public Faction Side { get; private set; }

        /// <summary>Oculta por la niebla (US-06): no se dibuja ni se puede elegir.</summary>
        public bool IsHidden { get; private set; }

        /// <summary>Casilla lógica de la unidad (su destino mientras camina).</summary>
        public HexCoord Coord { get; private set; }

        public bool IsWalking => _walker != null;

        /// <param name="visualScale">Escala del Visual; <c>null</c> = <c>unitVisualScale</c> (los líderes usan <c>leaderVisualScale</c>, 30-11).</param>
        public void Initialize(UnitId id, Faction side, HexCoord coord, MapView map, UnitVisualSettings settings, float? visualScale = null)
        {
            Id = id;
            Side = side;
            Coord = coord;
            _map = map != null ? map : throw new ArgumentNullException(nameof(map));
            _settings = settings != null ? settings : throw new ArgumentNullException(nameof(settings));
            gameObject.name = "Unit_" + id;

            // Como grupo (#179), las figuras son de UnitGroupView: la raíz no tiene Animator, renderers ni Visual propios.
            _group = GetComponent<UnitGroupView>();
            if (_group != null)
            {
                _animator = null;
                _renderers = new Renderer[0];
                _pickRadius = Mathf.Max(settings.FallbackPickRadius, _group.FootprintRadius);
                _pickHeight = settings.FallbackPickHeight;
                transform.position = _map.GetSurfacePoint(coord);
                return;
            }

            _animator = GetComponentInChildren<Animator>();
            _renderers = GetComponentsInChildren<Renderer>(true);
            // La escala de las unidades es un solo dato (unitVisualScale); el prefab queda a 1 (#37, decisión del humano, 28-11).
            _visualRoot = transform.Find(VisualName);
            _visualScale = visualScale ?? settings.UnitVisualScale;
            if (_visualRoot != null) _visualRoot.localScale = Vector3.one * _visualScale;
            ReadPickDimensions();
            transform.position = _map.GetSurfacePoint(coord);
            SetIdle();
        }

        /// <summary>Límites de picking en la posición actual (cilindro vertical con el pivote en los pies).</summary>
        public UnitBounds Bounds
        {
            get
            {
                Vector3 feet = transform.position;
                return new UnitBounds(Coord, feet.x, feet.y, feet.z, _pickRadius, _pickHeight);
            }
        }

        /// <summary>Muestra u oculta la unidad según la niebla (TC-3D-04). Solo apaga los renderers: la unidad sigue existiendo.</summary>
        public void SetHidden(bool hidden)
        {
            IsHidden = hidden;
            if (_group != null) _group.SetHidden(hidden);
            foreach (Renderer unitRenderer in _renderers)
                if (unitRenderer != null) unitRenderer.enabled = !hidden;
        }

        /// <summary>
        /// Pone el prop del equipamiento (<c>EquipmentDefinition._handProp</c>, #37) o lo quita con <c>null</c>. Va al hueso
        /// <paramref name="boneName"/> si está informado (<c>_handBone</c>, #38) y si no al de <see cref="UnitVisualSettings.HandBoneName"/>.
        /// Sin prop no se muestra nada y no es un error. Si el prefab no tiene ese hueso (la cápsula greybox), avisa una vez y sigue sin
        /// prop. Respeta la niebla: un prop nuevo en una unidad oculta también queda oculto.
        /// </summary>
        public void SetHandProp(GameObject prefab, string boneName = null)
        {
            if (_group != null)
            {
                _group.SetHandProp(prefab, boneName);
                return;
            }
            string bone = HandProp.BoneNameFor(boneName, _settings != null ? _settings.HandBoneName : null);
            if (prefab == _handPropSource && bone == _handPropBone && (_handProp != null || prefab == null)) return;

            HandProp.Remove(_handProp);
            _handProp = null;
            _handPropSource = null;
            _handPropBone = null;
            if (prefab != null)
            {
                Transform found = HandProp.FindBone(transform, bone);
                if (found != null)
                {
                    _handProp = HandProp.Attach(found, prefab, _visualRoot != null ? _visualRoot : transform);
                    _handPropSource = prefab;
                    _handPropBone = bone;
                }
                else if (!_handBoneWarned)
                {
                    _handBoneWarned = true;
                    Debug.LogWarning($"{name}: no tiene el hueso '{bone}'; el prop '{prefab.name}' no se muestra.", this);
                }
            }

            _renderers = GetComponentsInChildren<Renderer>(true);
            SetHidden(IsHidden);
            SetGarmentColor(_garmentColor); // un prop nuevo no tiene ranura 2, pero se repinta por si el cuerpo se reconstruyó
        }

        /// <summary>
        /// Color de la prenda de cabeza (ranura 2 del cuerpo, #39): el de la profesión o el neutro. <c>null</c> no pinta nada. Escribe
        /// solo la ranura 2 (<see cref="GarmentTint"/>), así no pisa el tinte de bando de la ranura 1.
        /// </summary>
        public void SetGarmentColor(Color? color)
        {
            _garmentColor = color;
            if (_group != null)
            {
                _group.SetGarmentColor(color);
                return;
            }
            if (color == null || _renderers == null) return;
            if (_garmentBlock == null) _garmentBlock = new MaterialPropertyBlock();
            GarmentTint.Paint(_renderers, color.Value, _garmentBlock);
        }

        /// <summary>Camina por la ruta (casillas del origen al destino) a la velocidad visual del asset.</summary>
        public void WalkAlong(IReadOnlyList<HexCoord> path)
        {
            if (path == null || path.Count < 2) throw new ArgumentException("La ruta necesita al menos dos casillas.", nameof(path));

            _points.Clear();
            // Arranca donde la unidad está ahora (por si aún camina) y sigue las superficies de la ruta.
            Vector3 start = transform.position;
            _points.Add(new WorldPoint(start.x, start.y, start.z));
            for (int i = 1; i < path.Count; i++)
            {
                Vector3 surface = _map.GetSurfacePoint(path[i]);
                _points.Add(new WorldPoint(surface.x, surface.y, surface.z));
            }

            Coord = path[path.Count - 1];
            _walker = new PathWalker(_points, _settings.UnitMoveSpeed);
            ApplyWalkAnimation();
        }

        private void Update()
        {
            if (_walker == null) return;

            _walker.Advance(Time.deltaTime);
            transform.position = new Vector3(_walker.Position.X, _walker.Position.Y, _walker.Position.Z);
            TurnTowards(_walker.HeadingX, _walker.HeadingZ);
            if (!_walker.IsFinished) return;

            _walker = null;
            transform.position = _map.GetSurfacePoint(Coord);
            SetIdle();
        }

        private void TurnTowards(float headingX, float headingZ)
        {
            if (Mathf.Abs(headingX) + Mathf.Abs(headingZ) < 1e-4f) return;

            Quaternion target = Quaternion.LookRotation(new Vector3(headingX, 0f, headingZ), Vector3.up);
            float step = _settings.TurnSpeed * Time.deltaTime;
            transform.rotation = step > 0f ? Quaternion.RotateTowards(transform.rotation, target, step) : target;
        }

        private void ApplyWalkAnimation()
        {
            if (_animator == null) return;
            float speed = _settings.UnitMoveSpeed;
            _animator.SetFloat(SpeedId, speed);
            _animator.SetInteger(IdleVariantId, 0);
            _animator.speed = UnitMotion.AnimatorSpeed(speed, _settings.HumanWalkSpeed, _visualScale, _settings.MaxAnimatorSpeed);
        }

        // Parado: Speed = 0 y Animator.speed = 1 (07 §5.3).
        private void SetIdle()
        {
            if (_animator == null) return;
            _animator.SetFloat(SpeedId, 0f);
            _animator.SetInteger(IdleVariantId, 0);
            _animator.speed = UnitMotion.AnimatorSpeed(0f, _settings.HumanWalkSpeed, _visualScale, _settings.MaxAnimatorSpeed);
        }

        // Radio y altura del CapsuleCollider de la raíz (medidos desde los pies); si no hay, los del asset. La física no se usa.
        private void ReadPickDimensions()
        {
            var capsule = GetComponent<CapsuleCollider>();
            if (capsule == null)
            {
                _pickRadius = _settings.FallbackPickRadius;
                _pickHeight = _settings.FallbackPickHeight;
                return;
            }

            _pickRadius = Mathf.Max(0.01f, capsule.radius);
            _pickHeight = Mathf.Max(0.01f, capsule.center.y + capsule.height * 0.5f);
        }
    }
}
