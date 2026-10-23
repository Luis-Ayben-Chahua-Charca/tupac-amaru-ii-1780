using System.Collections.Generic;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Presentation.Layout;
using UnityEditor;
using UnityEngine;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// Dibuja el mapa en la Scene view con <c>Handles</c> (decisión 22-10): hexágonos planos con el color de su terreno,
    /// un marcador por relieve y cobertura, líneas para caminos y ríos, un anillo en la Plaza de Armas y el contorno de
    /// las casillas bajo el pincel. No usa <c>MapView</c>: es una vista de edición, sin el aspecto final del juego.
    /// </summary>
    internal static class MapSceneDrawer
    {
        private static readonly Color Missing = Color.magenta;
        private static readonly Color OutlineColor = new Color(0f, 0f, 0f, 0.5f);
        private static readonly Color Forest = new Color(0.1f, 0.35f, 0.12f);
        private static readonly Color Resource = new Color(0.95f, 0.8f, 0.2f);
        private static readonly Color Trail = new Color(0.86f, 0.74f, 0.5f);
        private static readonly Color RoyalRoad = new Color(0.45f, 0.3f, 0.15f);
        private static readonly Color River = new Color(0.25f, 0.55f, 0.95f);
        private static readonly Color Hover = new Color(1f, 0.92f, 0.2f);

        private static readonly Vector3[] Corners = new Vector3[6];
        private static readonly Vector3[] Closed = new Vector3[7];

        public static void Draw(
            HexLayout layout,
            TileSpec[] tiles,
            int width,
            int height,
            OffsetCoord? plaza,
            IReadOnlyDictionary<string, Color> palette,
            IReadOnlyList<int> hover)
        {
            for (int i = 0; i < tiles.Length; i++)
                DrawTile(layout, tiles, width, height, i, palette);
            for (int i = 0; i < tiles.Length; i++)
                DrawLines(layout, tiles, width, height, i);

            if (plaza.HasValue) DrawPlaza(layout, plaza.Value);
            for (int i = 0; i < hover.Count; i++) DrawHover(layout, width, hover[i]);
        }

        private static void DrawTile(
            HexLayout layout, TileSpec[] tiles, int width, int height, int index, IReadOnlyDictionary<string, Color> palette)
        {
            TileSpec tile = tiles[index];
            HexCoord coord = CoordOf(width, index);
            Vector3 center = Center(layout, coord);

            Color fill = palette.TryGetValue(tile.Terrain ?? string.Empty, out Color color) ? color : Missing;
            FillHex(layout, coord, center, 1f, fill);
            Outline(layout, coord, 1f, OutlineColor, 1f);

            if (tile.Relief == Relief.Hill) FillHex(layout, coord, center, 0.55f, Color.Lerp(fill, Color.black, 0.3f));
            if (tile.Relief == Relief.Mountain)
            {
                FillHex(layout, coord, center, 0.7f, Color.Lerp(fill, Color.black, 0.5f));
                FillHex(layout, coord, center, 0.3f, Color.white);
            }

            Vector3 up = Vector3.up * 0.01f;
            float dot = layout.Radius * 0.16f;
            if (tile.Cover == CoverType.Forest)
            {
                Handles.color = Forest;
                Handles.DrawSolidDisc(center + up + Vector3.left * layout.Radius * 0.35f, Vector3.up, dot);
            }
            if (!string.IsNullOrEmpty(tile.ResourceId))
            {
                Handles.color = Resource;
                Handles.DrawSolidDisc(center + up + Vector3.right * layout.Radius * 0.35f, Vector3.up, dot);
            }
        }

        // Caminos (centro a centro, una vez por pareja) y ríos (sobre las aristas con el bit encendido).
        private static void DrawLines(HexLayout layout, TileSpec[] tiles, int width, int height, int index)
        {
            TileSpec tile = tiles[index];
            HexCoord coord = CoordOf(width, index);
            Vector3 center = Center(layout, coord) + Vector3.up * 0.02f;

            if (tile.Road != RoadLevel.None)
            {
                Handles.color = tile.Road == RoadLevel.RoyalRoad ? RoyalRoad : Trail;
                Handles.DrawSolidDisc(center, Vector3.up, layout.Radius * 0.1f);
                for (int direction = 0; direction < 3; direction++) // E, NE, NW: cada pareja se dibuja una sola vez
                {
                    if (!TryNeighborIndex(coord, direction, width, height, out int neighbor)) continue;
                    RoadLevel other = tiles[neighbor].Road;
                    if (other == RoadLevel.None) continue;

                    Handles.color = tile.Road == RoadLevel.RoyalRoad || other == RoadLevel.RoyalRoad ? RoyalRoad : Trail;
                    Handles.DrawAAPolyLine(4f, center, Center(layout, CoordOf(width, neighbor)) + Vector3.up * 0.02f);
                }
            }

            if (tile.RiverBits == 0) return;
            Handles.color = River;
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                if ((tile.RiverBits & (1 << direction)) == 0) continue;
                PlanePoint a = layout.Corner(coord, (direction + 5) % 6);
                PlanePoint b = layout.Corner(coord, direction);
                Handles.DrawAAPolyLine(5f, new Vector3(a.X, 0.03f, a.Z), new Vector3(b.X, 0.03f, b.Z));
            }
        }

        private static void DrawPlaza(HexLayout layout, OffsetCoord plaza)
        {
            Vector3 center = Center(layout, plaza.ToHex()) + Vector3.up * 0.04f;
            Handles.color = Color.white;
            Handles.DrawWireDisc(center, Vector3.up, layout.Radius * 0.55f);
            Handles.Label(center, "Plaza");
        }

        private static void DrawHover(HexLayout layout, int width, int index)
        {
            Outline(layout, CoordOf(width, index), 1f, Hover, 3f);
        }

        private static void FillHex(HexLayout layout, HexCoord coord, Vector3 center, float scale, Color color)
        {
            ScaledCorners(layout, coord, center, scale);
            Handles.color = color;
            Handles.DrawAAConvexPolygon(Corners);
        }

        private static void Outline(HexLayout layout, HexCoord coord, float scale, Color color, float lineWidth)
        {
            ScaledCorners(layout, coord, Center(layout, coord), scale);
            for (int i = 0; i < 6; i++) Closed[i] = Corners[i] + Vector3.up * 0.005f;
            Closed[6] = Closed[0];
            Handles.color = color;
            if (lineWidth <= 1f) Handles.DrawPolyLine(Closed);
            else Handles.DrawAAPolyLine(lineWidth, Closed);
        }

        private static void ScaledCorners(HexLayout layout, HexCoord coord, Vector3 center, float scale)
        {
            for (int i = 0; i < 6; i++)
            {
                PlanePoint corner = layout.Corner(coord, i);
                Vector3 point = new Vector3(corner.X, 0f, corner.Z);
                Corners[i] = center + (point - center) * scale;
            }
        }

        private static Vector3 Center(HexLayout layout, HexCoord coord)
        {
            PlanePoint p = layout.ToWorld(coord);
            return new Vector3(p.X, 0f, p.Z);
        }

        private static HexCoord CoordOf(int width, int index) => new OffsetCoord(index % width, index / width).ToHex();

        private static bool TryNeighborIndex(HexCoord coord, int direction, int width, int height, out int index)
        {
            OffsetCoord offset = OffsetCoord.FromHex(coord.Neighbor(direction));
            bool inside = offset.Col >= 0 && offset.Col < width && offset.Row >= 0 && offset.Row < height;
            index = inside ? offset.Row * width + offset.Col : -1;
            return inside;
        }
    }
}
