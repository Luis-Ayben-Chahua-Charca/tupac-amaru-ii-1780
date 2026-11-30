using System;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Presentation.Motion
{
    /// <summary>
    /// Puestos de las figuras de una unidad dentro de su casilla (#179, G9). En el marco de la unidad (+Z = adelante, +X = derecha): con
    /// 1 figura, el centro; con 2–4, un anillo; con 5 o más, una en el centro y las demás en el anillo. Cada puesto se desvía un poco por
    /// un hash del id de la unidad y del índice de la figura (<see cref="TileVisualHash.StreamFigureSlot"/>), así dos unidades no forman
    /// igual y la misma unidad forma igual siempre (TC-3D-21). C# puro.
    /// </summary>
    public static class FormationSlots
    {
        /// <summary>Desvío máximo del ángulo de un puesto: un cuarto del hueco entre puestos vecinos.</summary>
        private const float AngleJitterFraction = 0.25f;

        /// <param name="index">Figura 0..count−1.</param>
        /// <param name="count">Figuras de la unidad (N), al menos 1.</param>
        /// <param name="radius">Radio del anillo (m).</param>
        /// <param name="jitter">Desvío relativo del radio, 0..1 (0 = anillo perfecto).</param>
        /// <param name="unitId">Id de la unidad (clave del hash).</param>
        public static void Local(int index, int count, float radius, float jitter, int unitId, out float x, out float z)
        {
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count), "Una unidad tiene al menos una figura.");
            if ((uint)index >= (uint)count) throw new ArgumentOutOfRangeException(nameof(index), "No hay una figura con ese índice.");
            if (radius < 0f) throw new ArgumentOutOfRangeException(nameof(radius), "El radio no puede ser negativo.");

            bool center = count == 1 || (count >= 5 && index == 0);
            if (center)
            {
                x = 0f;
                z = 0f;
                return;
            }

            int ringCount = count >= 5 ? count - 1 : count;
            int ringIndex = count >= 5 ? index - 1 : index;
            float gap = 2f * (float)Math.PI / ringCount;
            float angleNoise = (TileVisualHash.Unit01(unitId, index, TileVisualHash.StreamFigureSlot) - 0.5f) * 2f;
            float radiusNoise = (TileVisualHash.Unit01(unitId, -1 - index, TileVisualHash.StreamFigureSlot) - 0.5f) * 2f;
            float angle = ringIndex * gap + angleNoise * gap * AngleJitterFraction;
            float r = radius * (1f + radiusNoise * Clamp01(jitter));
            x = (float)Math.Sin(angle) * r; // ángulo 0 = adelante (+Z)
            z = (float)Math.Cos(angle) * r;
        }

        /// <summary>
        /// Pasa un punto del marco de la unidad al mundo, con la unidad en (<paramref name="originX"/>, <paramref name="originZ"/>)
        /// mirando a (<paramref name="headingX"/>, <paramref name="headingZ"/>) (unitario).
        /// </summary>
        public static void ToWorld(float localX, float localZ, float originX, float originZ, float headingX, float headingZ,
            out float worldX, out float worldZ)
        {
            // derecha = (hz, −hx); adelante = (hx, hz)
            worldX = originX + localX * headingZ + localZ * headingX;
            worldZ = originZ - localX * headingX + localZ * headingZ;
        }

        private static float Clamp01(float value) => value < 0f ? 0f : value > 1f ? 1f : value;
    }
}
