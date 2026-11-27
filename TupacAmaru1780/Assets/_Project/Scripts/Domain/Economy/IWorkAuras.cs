using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Auras de Micaela que cambian el trabajo en bucle (03_Balance §5; 11_TDD §6.7): Maestra de la recolección (+1 Comida por ciclo en
    /// chacras y corrales) y Maestra logística (−1 turno al ciclo del Obraje y de la Casa del corregidor). Se consultan al empezar cada
    /// ciclo. En S3 el aura se simula (<see cref="SimulatedWorkAuras"/>); la integración real con los líderes llega con #62.
    /// </summary>
    public interface IWorkAuras
    {
        /// <summary>El aura de la recolección de <paramref name="faction"/> alcanza la casilla.</summary>
        bool HasHarvestAura(Faction faction, HexCoord at);

        /// <summary>El aura logística de <paramref name="faction"/> alcanza la casilla.</summary>
        bool HasLogisticsAura(Faction faction, HexCoord at);
    }
}
