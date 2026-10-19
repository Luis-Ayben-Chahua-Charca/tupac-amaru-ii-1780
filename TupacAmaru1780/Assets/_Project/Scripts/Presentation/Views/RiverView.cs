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
    /// <see cref="RiverLayout"/>. Solo lee datos. Ver 07 §6.1.8 y 11_TDD §6.20 (TC-3D-14).
    /// </summary>
    public sealed class RiverView : MonoBehaviour
    {
        private readonly List<RiverSegment> _segments = new List<RiverSegment>();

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
                var position = new Vector3(segment.Midpoint.X - center.X, _heights.Edge, segment.Midpoint.Z - center.Z);
                GameObject instance = Instantiate(_settings.RiverSegmentPrefab, transform);
                instance.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(0f, segment.YawDegrees, 0f));
            }
        }

        private void Clear()
        {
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
