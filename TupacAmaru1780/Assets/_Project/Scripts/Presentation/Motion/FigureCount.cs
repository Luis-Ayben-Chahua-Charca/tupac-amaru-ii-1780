using System;

namespace TupacAmaru.Presentation.Motion
{
    /// <summary>
    /// Cuántas figuras muestra una unidad como grupo (#179, G9): figuras = ⌈PV / PV máx × N⌉, con al menos 1 si la unidad tiene PV.
    /// Con N = 5: PV completos → 5; 40 % o menos → 2; 1 PV → 1 (TC-3D-22). Es solo vista: los PV siguen siendo de la unidad. C# puro.
    /// </summary>
    public static class FigureCount
    {
        /// <param name="hp">PV actuales de la unidad.</param>
        /// <param name="maxHp">PV máximos (mayor que cero).</param>
        /// <param name="figuresPerUnit">N de la categoría (<c>FlockSettings</c>), al menos 1.</param>
        public static int Visible(int hp, int maxHp, int figuresPerUnit)
        {
            if (maxHp <= 0) throw new ArgumentOutOfRangeException(nameof(maxHp), "Los PV máximos deben ser mayores que cero.");
            if (figuresPerUnit < 1)
                throw new ArgumentOutOfRangeException(nameof(figuresPerUnit), "Una unidad muestra al menos una figura.");
            if (hp <= 0) return 0;
            if (hp >= maxHp) return figuresPerUnit;

            long ceil = ((long)hp * figuresPerUnit + maxHp - 1) / maxHp; // entero: sin errores de redondeo en el 40 % exacto
            return (int)Math.Max(1L, Math.Min(ceil, figuresPerUnit));
        }
    }
}
