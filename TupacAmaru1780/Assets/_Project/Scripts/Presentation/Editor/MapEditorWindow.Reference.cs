using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Layout;
using UnityEditor;
using UnityEngine;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// Imagen de referencia de fondo y cartel «Mapa a escala libre» (US-12 c, 11_TDD §6.21). La imagen y su colocación
    /// viven en <see cref="MapEditorSettings"/> (solo editor): así no entran al build ni cambian el asset del mapa.
    /// </summary>
    public sealed partial class MapEditorWindow
    {
        // Mientras hay imagen de referencia, las casillas se dibujan translúcidas para poder calcar sobre ella.
        private const float TracingFillAlpha = 0.4f;

        private readonly ReferenceImageDrawer _referenceDrawer = new ReferenceImageDrawer();

        private float FillAlpha() => _settings != null && _settings.ReferenceImage != null ? TracingFillAlpha : 1f;

        private static void DrawScaleNotice()
        {
            EditorGUILayout.HelpBox("Mapa a escala libre", MessageType.None);
        }

        private void DrawReferenceSettings()
        {
            EditorGUILayout.LabelField("Imagen de referencia (solo editor)", EditorStyles.boldLabel);
            var serialized = new SerializedObject(_settings);
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(serialized.FindProperty("_referenceImage"), new GUIContent("Imagen"));
            using (new EditorGUI.DisabledScope(_settings.ReferenceImage == null))
            {
                EditorGUILayout.PropertyField(serialized.FindProperty("_referenceOpacity"), new GUIContent("Opacidad"));
                EditorGUILayout.PropertyField(serialized.FindProperty("_referenceWidth"), new GUIContent("Ancho (0 = el del mapa)"));
                EditorGUILayout.PropertyField(serialized.FindProperty("_referenceOffset"), new GUIContent("Desplazamiento (x, z)"));
            }
            if (EditorGUI.EndChangeCheck())
            {
                serialized.ApplyModifiedProperties();
                SceneView.RepaintAll();
            }
        }

        private void DrawReferenceImage(HexLayout layout, SceneView view)
        {
            Texture2D image = _settings.ReferenceImage;
            if (image == null) return;

            Vector3 center = MapCenter(layout) + new Vector3(_settings.ReferenceOffset.x, 0f, _settings.ReferenceOffset.y);
            float width = _settings.ReferenceWidth > 0f ? _settings.ReferenceWidth : MapWorldSize(layout).x;
            _referenceDrawer.Draw(view, image, center, width, _settings.ReferenceOpacity);
        }

        // Centro del mapa en el plano, entre la casilla (0, 0) y la última.
        private Vector3 MapCenter(HexLayout layout)
        {
            PlanePoint first = layout.ToWorld(new OffsetCoord(0, 0).ToHex());
            PlanePoint last = layout.ToWorld(new OffsetCoord(_spec.Width - 1, _spec.Height - 1).ToHex());
            return new Vector3((first.X + last.X) / 2f, 0f, (first.Z + last.Z) / 2f);
        }

        // Ancho y alto del mapa en unidades del mundo, con medio hexágono de margen por lado.
        private Vector2 MapWorldSize(HexLayout layout)
        {
            PlanePoint first = layout.ToWorld(new OffsetCoord(0, 0).ToHex());
            PlanePoint last = layout.ToWorld(new OffsetCoord(_spec.Width - 1, _spec.Height - 1).ToHex());
            return new Vector2(Mathf.Abs(last.X - first.X) + layout.Radius * 2f, Mathf.Abs(last.Z - first.Z) + layout.Radius * 2f);
        }
    }
}
