using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Línea entre dos casillas (11_TDD §5.7): las casillas que cruza el segmento, incluidos ambos extremos. Interpola en
    /// coordenadas cúbicas y redondea; los empates en aristas se rompen con un desplazamiento fijo ε. Todo el cálculo es
    /// entero (racionales con denominador común), así que Unity y <c>dotnet</c> dan siempre la misma línea: no hay
    /// <c>float</c> ni redondeo de la plataforma. La línea no es simétrica (a→b puede diferir de b→a en los empates) y no
    /// tiene por qué serlo: la visión siempre la traza desde el observador.
    /// </summary>
    public static class HexLine
    {
        // ε en millonésimas de casilla, con suma cero para seguir en el plano cúbico: (q, r, s) = (+1, +1, -2).
        private const long EpsilonScale = 1_000_000;
        private const long EpsilonQ = 1;
        private const long EpsilonR = 1;
        private const long EpsilonS = -2;

        /// <summary>Las casillas de la línea de <paramref name="from"/> a <paramref name="to"/>, ambas incluidas.</summary>
        public static IReadOnlyList<HexCoord> Between(HexCoord from, HexCoord to)
        {
            var line = new List<HexCoord>(from.DistanceTo(to) + 1);
            Fill(from, to, line);
            return line;
        }

        /// <summary>Igual que <see cref="Between"/>, pero reutiliza la lista dada (se vacía primero): sin asignaciones por consulta.</summary>
        public static void Fill(HexCoord from, HexCoord to, List<HexCoord> buffer)
        {
            if (buffer == null) throw new ArgumentNullException(nameof(buffer));

            buffer.Clear();
            int steps = from.DistanceTo(to);
            if (steps == 0)
            {
                buffer.Add(from);
                return;
            }

            long den = steps * EpsilonScale;
            for (int i = 0; i <= steps; i++)
            {
                // valor_i = (a + (b - a) · i / N) + ε, todo sobre el denominador N · escala.
                long q = (from.Q * (long)steps + (to.Q - from.Q) * (long)i) * EpsilonScale + EpsilonQ * steps;
                long r = (from.R * (long)steps + (to.R - from.R) * (long)i) * EpsilonScale + EpsilonR * steps;
                long s = (from.S * (long)steps + (to.S - from.S) * (long)i) * EpsilonScale + EpsilonS * steps;
                buffer.Add(RoundCube(q, r, s, den));
            }
        }

        // Redondeo cúbico: cada eje al entero más cercano y, para que q + r + s = 0, se corrige el eje con mayor error.
        private static HexCoord RoundCube(long q, long r, long s, long den)
        {
            long rq = RoundDiv(q, den);
            long rr = RoundDiv(r, den);
            long rs = RoundDiv(s, den);

            long dq = Math.Abs(rq * den - q);
            long dr = Math.Abs(rr * den - r);
            long ds = Math.Abs(rs * den - s);

            if (dq > dr && dq > ds) rq = -rr - rs;
            else if (dr > ds) rr = -rq - rs;
            return new HexCoord((int)rq, (int)rr);
        }

        // Entero más cercano a num / den (den > 0); el medio se redondea hacia arriba. División entera con piso.
        private static long RoundDiv(long num, long den)
        {
            long twice = 2 * num + den;
            long quotient = twice / (2 * den);
            if (twice % (2 * den) < 0) quotient--;
            return quotient;
        }
    }
}
