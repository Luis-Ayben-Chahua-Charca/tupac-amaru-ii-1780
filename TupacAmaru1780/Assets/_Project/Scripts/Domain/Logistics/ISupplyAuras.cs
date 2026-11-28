using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Logistics
{
    /// <summary>
    /// Consulta del aura <i>Maestra de suministros</i> de Micaela (03_Balance §5): en su rango, la unidad come 0,5 de la reserva y su
    /// abandono no sube y vuelve a 0 cada turno que empieza en el aura (decisión 28-11). En S3 la da <c>SimulatedWorkAuras</c>; la real
    /// llega con #62 (TC-RAT-08).
    /// </summary>
    public interface ISupplyAuras
    {
        bool HasSuppliesAura(Faction faction, HexCoord at);
    }
}
