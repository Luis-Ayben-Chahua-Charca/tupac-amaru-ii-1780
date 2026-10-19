using System.Collections.Generic;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Layout;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Rejilla superpuesta: las tapas no tienen bisel, así que las líneas del hexágono no son geometría de
    /// la casilla sino un único <see cref="Mesh"/> de líneas a la altura del borde común. Se alterna con la
    /// tecla G y con <see cref="SetVisible"/>; mostrarla al previsualizar el movimiento o con una unidad
    /// seleccionada llega con US-05. Solo lee datos. Ver 07 §6.1.2 y 11_TDD §6.20 (TC-3D-12).
    /// </summary>
    public sealed class GridOverlayView : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private MapView _mapView;
        [SerializeField] private bool _visibleOnStart;

        private Mesh _mesh;
        private GameObject _lines;
        private MeshRenderer _renderer;
        private bool _visible;

        public bool IsVisible => _visible;

        /// <summary>Muestra u oculta la rejilla.</summary>
        public void SetVisible(bool visible)
        {
            _visible = visible;
            if (_lines != null) _lines.SetActive(visible);
        }

        public void Toggle() => SetVisible(!_visible);

        /// <summary>Reconstruye las líneas desde el mapa del <see cref="MapView"/> (llamar después de <c>Build</c>).</summary>
        public void Rebuild()
        {
            if (_mapView == null || _mapView.Map == null)
            {
                Debug.LogWarning("GridOverlayView: el MapView aún no tiene mapa; llama a Rebuild después de Build.", this);
                return;
            }

            EnsureObjects();
            BuildMesh(_mapView.Map.Grid, _mapView.Layout, _mapView.Heights.Edge + _mapView.Settings.GridLineLift);
            ApplyLook();
            SetVisible(_visibleOnStart);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.gKey.wasPressedThisFrame) Toggle();
        }

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
            if (_lines != null) Destroy(_lines);
        }

        private void EnsureObjects()
        {
            if (_lines != null) return;
            _lines = new GameObject("GridLines");
            // Cuelga del MapView: las líneas comparten su espacio y no dependen de dónde esté este objeto.
            _lines.transform.SetParent(_mapView.transform, false);
            _mesh = new Mesh { name = "GridLines" };
            _lines.AddComponent<MeshFilter>().sharedMesh = _mesh;
            _renderer = _lines.AddComponent<MeshRenderer>();
            _renderer.shadowCastingMode = ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
        }

        // Cada casilla dibuja sus aristas E, NE y NW; las otras tres solo si no hay vecina que las dibuje.
        private void BuildMesh(MapGrid grid, HexLayout layout, float height)
        {
            var vertices = new List<Vector3>();
            var indices = new List<int>();
            foreach (Tile tile in grid.Tiles)
            {
                for (int direction = 0; direction < HexDirections.Count; direction++)
                {
                    if (direction >= RiverLayout.OwnedDirections && grid.Contains(tile.Coord.Neighbor(direction))) continue;
                    PlanePoint a = layout.Corner(tile.Coord, (direction + HexDirections.Count - 1) % HexDirections.Count);
                    PlanePoint b = layout.Corner(tile.Coord, direction);
                    indices.Add(vertices.Count);
                    vertices.Add(new Vector3(a.X, height, a.Z));
                    indices.Add(vertices.Count);
                    vertices.Add(new Vector3(b.X, height, b.Z));
                }
            }

            _mesh.Clear();
            _mesh.indexFormat = vertices.Count > ushort.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16;
            _mesh.SetVertices(vertices);
            _mesh.SetIndices(indices, MeshTopology.Lines, 0);
            _mesh.RecalculateBounds();
        }

        private void ApplyLook()
        {
            Material material = _mapView.Settings.GridLineMaterial;
            if (material == null)
            {
                Debug.LogWarning("GridOverlayView: GridVisualSettings no tiene material de rejilla; se usa URP/Unlit.", this);
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            }
            _renderer.sharedMaterial = material;

            var block = new MaterialPropertyBlock();
            block.SetColor(BaseColorId, _mapView.Settings.GridLineColor);
            _renderer.SetPropertyBlock(block);
        }
    }
}
