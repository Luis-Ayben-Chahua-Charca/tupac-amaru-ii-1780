using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Logistics
{
    /// <summary>
    /// Valores de raciones, abandono, forrajeo y marcha forzada (03_Balance §6.2 y §7.1–§7.3; 11_TDD §6.4), tomados de
    /// <c>GameBalanceConfig</c>. Los porcentajes van como enteros (50 = ×0,5), como en el resto del balance.
    /// </summary>
    public sealed class LogisticsSettings
    {
        public LogisticsSettings(
            Fixed4 suppliedConsumption, Fixed4 deployedConsumption, Fixed4 rationCapacity, int desertionPerTurn, int desertionLimit,
            int retiredQuotaLoss, Fixed4 forcedMarchCost, int forcedMarchBonusPercent, int resupplyRange, int armedForagePercent)
        {
            if (suppliedConsumption.IsNegative || deployedConsumption.IsNegative)
                throw new ArgumentException("El consumo de raciones no puede ser negativo.");
            if (rationCapacity <= Fixed4.Zero)
                throw new ArgumentOutOfRangeException(nameof(rationCapacity), "La carga máxima tiene que ser mayor que cero.");
            if (desertionPerTurn < 0 || retiredQuotaLoss < 0)
                throw new ArgumentException("El abandono por turno y el cupo perdido no pueden ser negativos.");
            if (desertionLimit <= 0)
                throw new ArgumentOutOfRangeException(nameof(desertionLimit), "El límite de abandono tiene que ser mayor que cero.");
            if (forcedMarchCost.IsNegative || forcedMarchBonusPercent < 0)
                throw new ArgumentException("El costo y el bono de la marcha forzada no pueden ser negativos.");
            if (resupplyRange < 0)
                throw new ArgumentOutOfRangeException(nameof(resupplyRange), "El rango de abastecimiento no puede ser negativo.");
            if (armedForagePercent < 0)
                throw new ArgumentOutOfRangeException(nameof(armedForagePercent), "El factor de forrajeo armado no puede ser negativo.");

            SuppliedConsumption = suppliedConsumption;
            DeployedConsumption = deployedConsumption;
            RationCapacity = rationCapacity;
            DesertionPerTurn = desertionPerTurn;
            DesertionLimit = desertionLimit;
            RetiredQuotaLoss = retiredQuotaLoss;
            ForcedMarchCost = forcedMarchCost;
            ForcedMarchBonusPercent = forcedMarchBonusPercent;
            ResupplyRange = resupplyRange;
            ArmedForagePercent = armedForagePercent;
        }

        /// <summary>Consumo Abastecido, de la reserva (<c>suppliedConsumption</c>, 0,5).</summary>
        public Fixed4 SuppliedConsumption { get; }

        /// <summary>Consumo Desplegado, de su carga (<c>deployedConsumption</c>, 1).</summary>
        public Fixed4 DeployedConsumption { get; }

        /// <summary>Carga máxima (<c>rationCapacity</c>, 8).</summary>
        public Fixed4 RationCapacity { get; }

        /// <summary>Abandono por turno terminado Sin víveres o forrajeando (<c>desertionPerTurn</c>, 1).</summary>
        public int DesertionPerTurn { get; }

        /// <summary>Con este abandono la unidad se retira (<c>desertionLimit</c>, 4).</summary>
        public int DesertionLimit { get; }

        /// <summary>Cupo que pierde el pueblo de origen (<c>retiredQuotaLoss</c>, 1).</summary>
        public int RetiredQuotaLoss { get; }

        /// <summary>Raciones de la carga que cuesta la marcha forzada (<c>forcedMarchCost</c>, 2).</summary>
        public Fixed4 ForcedMarchCost { get; }

        /// <summary>Movimiento extra de la marcha forzada, en porcentaje del total (<c>forcedMarchBonus</c> 0,5 → 50).</summary>
        public int ForcedMarchBonusPercent { get; }

        /// <summary>Distancia máxima a un Depósito propio para Abastecerse (<c>resupplyRange</c>, 1).</summary>
        public int ResupplyRange { get; }

        /// <summary>Forrajeo de una unidad armada respecto del trabajador (<c>armedForageFactor</c> 0,5 → 50).</summary>
        public int ArmedForagePercent { get; }
    }
}
