using System.Collections.Generic;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Ríos de una casilla: una instancia de <c>riv_segmento_01</c> por cada arista E, NE o NW con río (las
    /// otras tres aristas las dibuja la vecina), en el punto medio de la arista y a la altura del borde
    /// común. Sin uniones: los extremos redondos forman codos y confluencias. La posición y el giro salen de
    /// <see cref="RiverLayout"/>. Con niebla (US-06, decisión 29-10) cada arista recibe el factor de su estado y se sube 1 mm
    /// según su orientación para no hacer z-fighting con las que comparte vértice. Solo lee datos. Ver 07 §5.4 y §6.1.8 y 11_TDD §6.20 (TC-3D-14).
    /// </summary>
    public sealed class RiverView : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private struct Piece
        {
            public Renderer Target;
            public int Slot;
            public Color Base;
        }

        private readonly List<RiverSegment> _segments = new List<RiverSegment>();
        private readonly List<Piece>[] _pieces =
            { new List<Piece>(), new List<Piece>(), new List<Piece>() };
        private readonly Color[] _edgeFactor = { Color.white, Color.white, Color.white };
        private readonly List<Material> _materials = new List<Material>();
        private MaterialPropertyBlock _block;
        private bool _hasFog;

        private HexLayout _layout;
        private ReliefHeights _heights;
        private GridVisualSettings _settings;

        public void Initialize(HexLayout layout, ReliefHeights heights, GridVisualSettings settings)
        {
            _layout = layout;
            _heights = heights;
            _settings = settings;
        }

        public void Refresh(Tile tile)
        {
            Clear();
            if (_settings.RiverSegmentPrefab == null) return;

            _segments.Clear();
            RiverLayout.Segments(tile.Coord, tile.RiverMask, _layout, _segments);
            PlanePoint center = _layout.ToWorld(tile.Coord);
            foreach (RiverSegment segment in _segments)
            {
                // Posición local a la casilla: el punto medio de la arista respecto de su centro.
                var position = new Vector3(
                    segment.Midpoint.X - center.X, _heights.Edge + RiverLayout.HeightOffset(segment.Direction), segment.Midpoint.Z - center.Z);
                GameObject instance = Instantiate(_settings.RiverSegmentPrefab, transform);
                instance.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(0f, segment.YawDegrees, 0f));
                Register(segment.Direction, instance);
            }

            for (int direction = 0; direction < RiverLayout.OwnedDirections; direction++) ApplyEdge(direction);
        }

        /// <summary>Factor de niebla de la arista propia (E, NE o NW): el estado más conocido de sus dos casillas, ya convertido en color.</summary>
        public void SetEdgeFog(int direction, Color factor)
        {
            if (!RiverLayout.IsOwned(direction))
                throw new System.ArgumentOutOfRangeException(nameof(direction), "Solo las direcciones E, NE y NW (0..2) dibujan el río.");

            _edgeFactor[direction] = factor;
            _hasFog = true;
            ApplyEdge(direction);
        }

        // Guarda los renderers de la arista con el color base de su material: el río no es blanco, así que el factor se multiplica.
        private void Register(int direction, GameObject instance)
        {
            foreach (Renderer target in instance.GetComponentsInChildren<Renderer>())
            {
                target.GetSharedMaterials(_materials);
                for (int slot = 0; slot < _materials.Count; slot++)
                {
                    Material material = _materials[slot];
                    Color baseColor = material != null && material.HasProperty(BaseColorId) ? material.GetColor(BaseColorId) : Color.white;
                    _pieces[direction].Add(new Piece { Target = target, Slot = slot, Base = baseColor });
                }
            }
        }

        private void ApplyEdge(int direction)
        {
            if (!_hasFog) return;
            if (_block == null) _block = new MaterialPropertyBlock();

            foreach (Piece piece in _pieces[direction])
            {
                if (piece.Target == null) continue;
                piece.Target.GetPropertyBlock(_block, piece.Slot);
                _block.SetColor(BaseColorId, piece.Base * _edgeFactor[direction]);
                piece.Target.SetPropertyBlock(_block, piece.Slot);
            }
        }

        private void Clear()
        {
            foreach (List<Piece> pieces in _pieces) pieces.Clear();
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                // Destroy actúa al final del cuadro: se desprende ya para que no cuente como hijo.
                Transform child = transform.GetChild(i);
                child.SetParent(null);
                Destroy(child.gameObject);
            }
        }
    }
}
