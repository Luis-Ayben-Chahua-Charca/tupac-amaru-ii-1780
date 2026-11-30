using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Logistics;

namespace TupacAmaru.Core.Hud
{
    /// <summary>
    /// Ración, abandono y estados de la unidad propia seleccionada para Z4 (13_Wireframes §4; #30). Solo existe para unidades que consumen
    /// raciones; una enemiga o un líder no lo tienen (13 §4: «sin ración, abandono ni estados internos»). Una foto en el momento del cambio.
    /// </summary>
    public sealed class SupplyInfo
    {
        public SupplyInfo(
            Fixed4 rations, Fixed4 capacity, Fixed4 deployedConsumption, int abandonment, int desertionLimit, SupplyState state,
            bool isForaging, bool isBusy, bool isMounted = false)
        {
            Rations = rations;
            Capacity = capacity;
            Abandonment = abandonment;
            DesertionLimit = desertionLimit;
            State = state;
            IsForaging = isForaging;
            IsBusy = isBusy;
            IsMounted = isMounted;
            TurnsLeft = RationGauge.TurnsLeft(rations, deployedConsumption);
        }

        /// <summary>Carga actual.</summary>
        public Fixed4 Rations { get; }

        /// <summary>Carga máxima (<c>rationCapacity</c>).</summary>
        public Fixed4 Capacity { get; }

        /// <summary>Turnos de víveres = carga ÷ consumo Desplegado (13 §4).</summary>
        public int TurnsLeft { get; }

        public int Abandonment { get; }

        /// <summary>Límite de abandono (<c>desertionLimit</c>): cuántas marcas se dibujan.</summary>
        public int DesertionLimit { get; }

        /// <summary>Un turno antes del límite: Z4 dibuja ⚑ (13 §4).</summary>
        public bool AbandonmentWarning => Abandonment > 0 && Abandonment == DesertionLimit - 1;

        public SupplyState State { get; }

        public bool IsForaging { get; }

        /// <summary>Ocupada: trabaja o fabrica.</summary>
        public bool IsBusy { get; }

        /// <summary>Va a caballo (#34): Z4 muestra «A caballo» (<c>status.mounted</c>).</summary>
        public bool IsMounted { get; }
    }
}
