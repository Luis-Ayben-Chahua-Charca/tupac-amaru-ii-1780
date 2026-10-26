using System;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Common;
using TupacAmaru.Presentation.Config;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Anillo de selección (US-05; 07 ART-U10): un círculo bajo los pies de la unidad seleccionada, del tamaño de la casilla y
    /// no de la unidad. Sigue a la unidad mientras camina. Escucha <see cref="SelectionState.Changed"/> (estado de interfaz) y
    /// solo lee las vistas: no cambia la partida. Es un <c>LineRenderer</c> con el material del asset (o Sprites/Default).
    /// </summary>
    public sealed class SelectionRingView : MonoBehaviour
    {
        private const int Segments = 48;

        private SelectionState _selection;
        private UnitViews _units;
        private UnitVisualSettings _settings;
        private LineRenderer _ring;
        private UnitView _target;

        public void Configure(SelectionState selection, UnitViews units, UnitVisualSettings settings)
        {
            Unsubscribe();
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _units = units != null ? units : throw new ArgumentNullException(nameof(units));
            _settings = settings != null ? settings : throw new ArgumentNullException(nameof(settings));

            EnsureRing();
            _selection.Changed += OnSelectionChanged;
            OnSelectionChanged(_selection.Selected);
        }

        private void LateUpdate()
        {
            if (_target == null) return;
            transform.position = _target.transform.position + Vector3.up * _settings.LineLift;
        }

        private void OnDestroy() => Unsubscribe();

        private void Unsubscribe()
        {
            if (_selection != null) _selection.Changed -= OnSelectionChanged;
        }

        private void OnSelectionChanged(UnitId? id)
        {
            _target = id.HasValue && _units.TryGetView(id.Value, out UnitView view) ? view : null;
            _ring.enabled = _target != null;
            LateUpdate();
        }

        private void EnsureRing()
        {
            if (_ring != null) return;

            _ring = gameObject.AddComponent<LineRenderer>();
            _ring.loop = true;
            _ring.useWorldSpace = false;
            _ring.positionCount = Segments;
            _ring.widthMultiplier = _settings.LineWidth;
            _ring.startColor = _ring.endColor = _settings.SelectionRingColor;
            _ring.sharedMaterial = _settings.LineMaterial != null ? _settings.LineMaterial : new Material(Shader.Find("Sprites/Default"));
            _ring.alignment = LineAlignment.TransformZ;
            transform.rotation = Quaternion.Euler(90f, 0f, 0f); // el círculo se dibuja en el plano XY local: se tiende sobre el suelo

            float radius = _settings.SelectionRingRadius;
            for (int i = 0; i < Segments; i++)
            {
                float angle = i * Mathf.PI * 2f / Segments;
                _ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f));
            }
        }
    }
}
