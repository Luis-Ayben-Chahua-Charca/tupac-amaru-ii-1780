using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Core.Hud
{
    /// <summary>
    /// Cálculo de la barra de ración de Z4 (13_Wireframes §4, decisión 22-10): turnos de víveres = carga ÷ consumo Desplegado, redondeado
    /// hacia abajo, y su franja de color con los umbrales de presentación. C# puro.
    /// </summary>
    public static class RationGauge
    {
        /// <summary>Turnos que alcanza la carga comiendo <paramref name="consumption"/> por turno (03 §7.1: 1).</summary>
        public static int TurnsLeft(Fixed4 rations, Fixed4 consumption)
        {
            if (consumption <= Fixed4.Zero)
                throw new ArgumentOutOfRangeException(nameof(consumption), "El consumo por turno tiene que ser mayor que cero.");
            if (rations <= Fixed4.Zero) return 0;
            return rations.Quarters / consumption.Quarters;
        }

        /// <summary>
        /// Franja según los turnos: 0 → vacía; más de <paramref name="goodAbove"/> → buena; desde <paramref name="watchFrom"/> → atención;
        /// si no, baja. Con carga mayor que 0 pero menos de un turno, también es baja (13 §4: rojo = faltan 1 o 2 turnos).
        /// </summary>
        public static RationBand Band(Fixed4 rations, int turnsLeft, int goodAbove, int watchFrom)
        {
            if (watchFrom < 1 || goodAbove < watchFrom)
                throw new ArgumentException("Los umbrales de la barra de ración no son válidos (watchFrom ≥ 1 y goodAbove ≥ watchFrom).");
            if (rations <= Fixed4.Zero) return RationBand.Empty;
            if (turnsLeft > goodAbove) return RationBand.Good;
            if (turnsLeft >= watchFrom) return RationBand.Watch;
            return RationBand.Low;
        }
    }
}
