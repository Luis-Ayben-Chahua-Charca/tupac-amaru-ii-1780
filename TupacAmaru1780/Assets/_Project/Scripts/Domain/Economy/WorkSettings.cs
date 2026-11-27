using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Valores de <c>GameBalanceConfig</c> que usa el trabajo en bucle (#9): reducción logística de Micaela
    /// (<c>logisticsCraftTurnReduction = 1</c>, 03_Balance §5), Comida que suma Micaela de la recolección (+1, 03_Balance §5) y tope de la
    /// carga de la unidad (<c>rationCapacity = 8</c>, 03_Balance §7.1). Valor inmutable.
    /// </summary>
    public sealed class WorkSettings
    {
        public WorkSettings(int logisticsTurnReduction, Fixed4 harvestAuraFood, Fixed4 rationCapacity)
        {
            if (logisticsTurnReduction < 0)
                throw new ArgumentOutOfRangeException(nameof(logisticsTurnReduction), "La reducción logística no puede ser negativa.");
            if (harvestAuraFood.IsNegative)
                throw new ArgumentException("El bono de la recolección no puede ser negativo.", nameof(harvestAuraFood));
            if (!(rationCapacity > Fixed4.Zero))
                throw new ArgumentException("La carga de la unidad debe ser mayor que cero.", nameof(rationCapacity));
            LogisticsTurnReduction = logisticsTurnReduction;
            HarvestAuraFood = harvestAuraFood;
            RationCapacity = rationCapacity;
        }

        public int LogisticsTurnReduction { get; }

        public Fixed4 HarvestAuraFood { get; }

        public Fixed4 RationCapacity { get; }
    }
}
