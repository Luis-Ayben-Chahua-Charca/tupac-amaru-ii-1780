using System;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Text;
using TupacAmaru.Presentation.Config;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Ruta previsualizada (US-05): una línea que sigue la superficie de cada casilla de la ruta y una etiqueta con el costo en
    /// el destino, o en rojo la razón del rechazo. Muestra exactamente el <see cref="MovePlan"/> que luego se ejecuta
    /// (TC-MOV-09): no calcula nada. Solo lee datos. La etiqueta es IMGUI provisional hasta la UI de 13_Wireframes §5 y usa
    /// los textos de 13 §6: el chip <c>Costo &lt;n&gt; / Mov &lt;n&gt;</c> y el mensaje «Elige el objetivo · Esc cancela». Los
    /// textos de rechazo (<c>move.*</c>) salen del catálogo (#138; 04_Guion §12.5); sin catálogo, o si falta la clave, se ve <c>⟦clave⟧</c>.
    /// </summary>
    public sealed class PathPreviewView : MonoBehaviour
    {
        private MapView _map;
        private UnitVisualSettings _settings;
        private Camera _camera;
        private ITextProvider _texts;
        private LineRenderer _line;
        private GUIStyle _style;
        private Vector3 _labelAnchor;
        private string _label;
        private string _message;
        private bool _rejected;

        public bool IsShowing { get; private set; }

        /// <param name="texts">Catálogo de textos de las razones de rechazo; <c>null</c> = se ve <c>⟦clave⟧</c>.</param>
        public void Configure(MapView map, UnitVisualSettings settings, Camera camera, ITextProvider texts = null)
        {
            _map = map != null ? map : throw new ArgumentNullException(nameof(map));
            _settings = settings != null ? settings : throw new ArgumentNullException(nameof(settings));
            _camera = camera != null ? camera : throw new ArgumentNullException(nameof(camera));
            _texts = texts;
            EnsureLine();
            Hide();
        }

        /// <summary>Dibuja la ruta del plan y su costo; si el plan es inválido, la razón en rojo sobre <paramref name="target"/>.</summary>
        public void Show(MovePlan plan, HexCoord target)
        {
            if (plan == null) throw new ArgumentNullException(nameof(plan));
            if (!plan.IsValid)
            {
                ShowRejected(plan.ReasonKey, target);
                return;
            }

            _line.positionCount = plan.Path.Count;
            for (int i = 0; i < plan.Path.Count; i++)
                _line.SetPosition(i, _map.GetSurfacePoint(plan.Path[i]) + Vector3.up * _settings.LineLift);
            Paint(_settings.PathColor);

            _labelAnchor = _map.GetSurfacePoint(plan.Destination);
            _label = $"Costo {plan.Spent} / Mov {plan.Spent + plan.MovementAfter}"; // 13 §6: chip junto al cursor
            _rejected = false;
            _line.enabled = true;
            IsShowing = true;
        }

        public void ShowRejected(string reasonKey, HexCoord target)
        {
            _line.enabled = false;
            _labelAnchor = _map.GetSurfacePoint(target);
            _label = _texts != null ? _texts.Resolve(reasonKey) : TextTemplate.Missing(reasonKey);
            _rejected = true;
            IsShowing = true;
        }

        /// <summary>Mensaje fijo arriba de la pantalla mientras hay una orden pendiente (13 §6: «Elige el objetivo · Esc cancela»).</summary>
        public void ShowMessage(string text) => _message = text;

        public void Hide()
        {
            if (_line != null) _line.enabled = false;
            IsShowing = false;
            _message = null;
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            if (_style == null)
                _style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 13, fontStyle = FontStyle.Bold };

            if (!string.IsNullOrEmpty(_message))
                GUI.Label(new Rect(Screen.width * 0.5f - 200f, 12f, 400f, 26f), _message, _style);
            if (!IsShowing) return;

            Vector3 screen = _camera.WorldToScreenPoint(_labelAnchor);
            if (screen.z <= 0f) return;

            Color previous = GUI.color;
            GUI.color = _rejected ? _settings.PathRejectedColor : _settings.PathColor;
            GUI.Label(new Rect(screen.x - 90f, Screen.height - screen.y - 36f, 180f, 24f), _label, _style);
            GUI.color = previous;
        }

        private void EnsureLine()
        {
            if (_line != null) return;

            _line = gameObject.AddComponent<LineRenderer>();
            _line.useWorldSpace = true;
            _line.widthMultiplier = _settings.LineWidth;
            _line.numCapVertices = 4;
            _line.numCornerVertices = 4;
            _line.sharedMaterial = _settings.LineMaterial != null ? _settings.LineMaterial : new Material(Shader.Find("Sprites/Default"));
        }

        private void Paint(Color color) => _line.startColor = _line.endColor = color;
    }
}
