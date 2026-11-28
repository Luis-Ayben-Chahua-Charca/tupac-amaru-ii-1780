using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Logistics
{
    /// <summary>
    /// Único punto del Dominio para «recibir raciones del mando» (03_Balance §7.2; decisión 28-11, Q10): llena la carga hasta el tope y
    /// reinicia el abandono a 0. Lo usan Abastecerse en el Depósito y, desde #35, el <i>Repartir</i> del arriero. Cazar, recolectar y
    /// forrajear no pasan por aquí: no reinician el abandono (TC-RAT-08).
    /// </summary>
    public static class CommandSupply
    {
        /// <summary>
        /// Suma <paramref name="amount"/> a la carga sin pasar de <paramref name="capacity"/>, pone el abandono en 0 y devuelve lo que
        /// entró de verdad.
        /// </summary>
        public static Fixed4 ResupplyFromCommand(Unit unit, Fixed4 amount, Fixed4 capacity)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (amount.IsNegative) throw new ArgumentOutOfRangeException(nameof(amount), "No se pueden dar raciones negativas.");

            Fixed4 room = Fixed4.Max(Fixed4.Zero, capacity - unit.Rations);
            Fixed4 taken = Fixed4.Min(room, amount);
            unit.Rations += taken;
            unit.Abandonment = 0;
            return taken;
        }
    }
}
