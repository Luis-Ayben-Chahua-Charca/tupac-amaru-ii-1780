using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Dónde va cada instancia de <c>riv_segmento_01</c>. Cada casilla dibuja solo las aristas E, NE y NW
    /// de su <see cref="RiverMask"/> (las otras tres las dibuja la vecina), así cada arista con río tiene
    /// una sola instancia. La pieza se coloca en el punto medio de la arista con giro Y de 90°, 30° y −30°
    /// (eje largo en X). Sin uniones ni lógica de vértices: los extremos redondos forman codos y
    /// confluencias. Ver 07 §6.1.8 y 11_TDD §6.20 (TC-3D-14).
    /// </summary>
    public static class RiverLayout
    {
        /// <summary>Direcciones que dibuja la propia casilla: E (0), NE (1) y NW (2).</summary>
        public const int OwnedDirections = 3;

        public static bool IsOwned(int direction) => direction >= 0 && direction < OwnedDirections;

        /// <summary>Separación de altura entre las tres orientaciones de arista: 1 mm (decisión 29-10).</summary>
        public const float HeightStep = 0.001f;

        /// <summary>
        /// Cuánto se sube la pieza de una arista propia para que dos segmentos solapados no compartan altura (z-fighting con la niebla,
        /// 07 §5.4). En cada vértice de la rejilla se juntan tres aristas y las tres tienen orientación distinta (E, NE, NW): darle a cada
        /// orientación su propio múltiplo de <see cref="HeightStep"/> basta para que nunca coincidan dos que se tocan.
        /// </summary>
        public static float HeightOffset(int direction)
        {
            if (!IsOwned(direction))
                throw new ArgumentOutOfRangeException(nameof(direction), "Solo las direcciones E, NE y NW (0..2) dibujan el río.");
            return HeightStep * direction;
        }

        /// <summary>Giro Y de la pieza para una arista propia: 90° (E), 30° (NE) y −30° (NW).</summary>
        public static float YawDegrees(int direction)
        {
            if (!IsOwned(direction))
                throw new ArgumentOutOfRangeException(nameof(direction), "Solo las direcciones E, NE y NW (0..2) dibujan el río.");
            return 90f - 60f * direction;
        }

        /// <summary>Agrega a <paramref name="output"/> una instancia por cada arista propia con río.</summary>
        public static void Segments(HexCoord coord, RiverMask mask, HexLayout layout, List<RiverSegment> output)
        {
            for (int direction = 0; direction < OwnedDirections; direction++)
            {
                if (!mask.Has(direction)) continue;
                output.Add(new RiverSegment(coord, direction, layout.EdgeMidpoint(coord, direction), YawDegrees(direction)));
            }
        }

        /// <summary>
        /// Los dos vértices de la arista, que son los centros de los extremos redondos de la pieza.
        /// Sirven para comprobar que codos y confluencias empalman sin huecos.
        /// </summary>
        public static void Endpoints(RiverSegment segment, HexLayout layout, out PlanePoint first, out PlanePoint second)
        {
            first = layout.Corner(segment.Coord, (segment.Direction + HexDirections.Count - 1) % HexDirections.Count);
            second = layout.Corner(segment.Coord, segment.Direction);
        }
    }
}
