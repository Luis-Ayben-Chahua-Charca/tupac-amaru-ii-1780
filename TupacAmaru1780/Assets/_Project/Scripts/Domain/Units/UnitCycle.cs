using System.Collections.Generic;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Units
{
    /// <summary>
    /// Orden de <c>Tab</c> (TC-UNIT-04): recorre, en orden de creación, las unidades de un bando que todavía no tienen
    /// órdenes este turno, y da la vuelta al llegar al final. Ver 01_GDD §18.1 y 13_Wireframes §7.
    /// </summary>
    public static class UnitCycle
    {
        /// <summary>
        /// Cuántas unidades de <paramref name="side"/> aún no tienen órdenes este turno: el mismo criterio de <c>Tab</c>. Es lo que avisa
        /// «Terminar turno» (TC-TURN-03).
        /// </summary>
        public static int CountWithoutOrders(IReadOnlyList<Unit> units, Faction side)
        {
            int count = 0;
            for (int i = 0; i < units.Count; i++)
                if (units[i].Side == side && !units[i].HasOrders) count++;
            return count;
        }

        /// <summary>
        /// La siguiente unidad de <paramref name="side"/> sin órdenes después de <paramref name="current"/> (o desde el
        /// principio si es <c>null</c> o ya no está). Si solo queda la propia unidad actual, la devuelve; si no queda
        /// ninguna, <c>null</c>.
        /// </summary>
        public static Unit NextWithoutOrders(IReadOnlyList<Unit> units, UnitId? current, Faction side)
        {
            int count = units.Count;
            if (count == 0) return null;

            int start = -1;
            if (current.HasValue)
            {
                for (int i = 0; i < count; i++)
                {
                    if (units[i].Id == current.Value)
                    {
                        start = i;
                        break;
                    }
                }
            }

            for (int step = 1; step <= count; step++)
            {
                Unit candidate = units[(start + step + count) % count];
                if (candidate.Side == side && !candidate.HasOrders) return candidate;
            }
            return null;
        }
    }
}
