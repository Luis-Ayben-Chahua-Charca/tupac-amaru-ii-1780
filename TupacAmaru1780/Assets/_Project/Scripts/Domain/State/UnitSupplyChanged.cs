using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Cambió la carga, el abandono o el estado de suministro de una unidad (#30): consumo (1e), abandono (1f), forrajeo (3),
    /// Abastecerse o marcha forzada. El HUD lo escucha para volver a leer Z4; no lleva los valores: quien lo recibe los lee de la unidad.
    /// </summary>
    public sealed class UnitSupplyChanged : DomainEvent
    {
        public UnitSupplyChanged(int turn, TurnStep step, string cause, UnitId unit) : base(turn, step, cause)
        {
            Unit = unit;
        }

        public UnitId Unit { get; }
    }
}
