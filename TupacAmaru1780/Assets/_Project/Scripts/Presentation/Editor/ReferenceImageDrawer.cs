using System;
using UnityEditor;
using UnityEngine;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// Dibuja la imagen de referencia del mapa (un mapa histórico, un boceto) como un cuadrilátero tendido sobre el plano
    /// del mapa, bajo las casillas, para calcar el corredor al pintar. Es solo de editor: la imagen no se guarda en
    /// <c>MapDefinition</c> sino en <c>MapEditorSettings</c>, que no entra al build (decisión 23-10). Usa un malla y un
    /// material propios (no un <c>Handles</c>) para que siga la cámara de la Scene view en cualquier ángulo.
    /// </summary>
    internal sealed class ReferenceImageDrawer : IDisposable
    {
        private const float BelowTiles = 0.05f;

        private Mesh _mesh;
        private Material _material;

        /// <param name="center">Centro de la imagen en el plano del mapa (x, 0, z).</param>
        /// <param name="width">Ancho de la imagen en unidades del mundo; el alto sale de su proporción.</param>
        public void Draw(SceneView view, Texture2D texture, Vector3 center, float width, float opacity)
        {
            if (texture == null || width <= 0f || Event.current.type != EventType.Repaint) return;

            EnsureResources();
            _material.mainTexture = texture;
            _material.color = new Color(1f, 1f, 1f, Mathf.Clamp01(opacity));
            float height = width * texture.height / texture.width;
            Matrix4x4 matrix = Matrix4x4.TRS(center + Vector3.down * BelowTiles, Quaternion.identity, new Vector3(width, 1f, height));
            Graphics.DrawMesh(_mesh, matrix, _material, 0, view.camera);
        }

        public void Dispose()
        {
            if (_mesh != null) UnityEngine.Object.DestroyImmediate(_mesh);
            if (_material != null) UnityEngine.Object.DestroyImmediate(_material);
            _mesh = null;
            _material = null;
        }

        private void EnsureResources()
        {
            if (_mesh == null)
            {
                _mesh = new Mesh { hideFlags = HideFlags.HideAndDontSave, name = "ReferenceImageQuad" };
                _mesh.vertices = new[]
                {
                    new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f)
                };
                _mesh.uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) };
                _mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            }
            if (_material == null)
            {
                // Sprites/Default tiñe con _Color (la opacidad) y no descarta caras, así se ve desde cualquier lado.
                _material = new Material(Shader.Find("Sprites/Default")) { hideFlags = HideFlags.HideAndDontSave };
            }
        }
    }
}
