using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Geometría del camino: una pieza centro más un rayo por bit de <see cref="RoadMask"/>. El rayo va del
    /// centro al punto medio de la arista (largo = apotema); cada casilla dibuja el suyo y la vecina el
    /// opuesto, así el camino es continuo. Las piezas de rayo se modelan <b>desde el centro hacia +X</b>
    /// (como el segmento del río) y se giran con <see cref="RayYawDegrees"/>. Ver 11_TDD §6.20 (TC-3D-08).
    /// </summary>
    public static class RoadLayout
    {
        /// <summary>
        /// Giro Y (sentido de Unity) para que una pieza con su eje en +X apunte a la dirección d. Un giro de
        /// +θ lleva +X a (cos θ, −sen θ) en (X, Z); la dirección d está a 60°·d de +X hacia +Z, de ahí −60°·d.
        /// </summary>
        public static float RayYawDegrees(int direction)
        {
            if (direction < 0 || direction >= HexDirections.Count)
                throw new ArgumentOutOfRangeException(nameof(direction), "La dirección debe estar entre 0 y 5.");
            return -60f * direction;
        }

        /// <summary>Cantidad de rayos de la casilla (bits encendidos de la máscara).</summary>
        public static int RayCount(RoadMask mask)
        {
            int count = 0;
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                if (mask.Has(direction)) count++;
            }
            return count;
        }
    }
}
