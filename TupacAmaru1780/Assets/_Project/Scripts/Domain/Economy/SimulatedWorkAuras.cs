using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Aura de Micaela simulada para S3 (sprint-03: TC-WORK-02 con aura simulada; la integración real llega con #62): dos interruptores
    /// que valen para todo el mapa y para el bando rebelde. Sin interruptores encendidos no hay aura.
    /// </summary>
    public sealed class SimulatedWorkAuras : IWorkAuras, TupacAmaru.Domain.Logistics.ISupplyAuras
    {
        /// <summary>Maestra de suministros simulada (#30, TC-RAT-08): en todo el mapa, solo para el bando rebelde.</summary>
        public bool Supplies { get; set; }

        public bool HasSuppliesAura(Faction faction, HexCoord at) => Supplies && faction == Faction.Rebel;

        /// <summary>Maestra de la recolección activa (+1 Comida por ciclo en chacras y corrales).</summary>
        public bool Harvest { get; set; }

        /// <summary>Maestra logística activa (−1 turno al ciclo del Obraje y de la Casa del corregidor).</summary>
        public bool Logistics { get; set; }

        public bool HasHarvestAura(Faction faction, HexCoord at) => Harvest && faction == Faction.Rebel;

        public bool HasLogisticsAura(Faction faction, HexCoord at) => Logistics && faction == Faction.Rebel;
    }
}
