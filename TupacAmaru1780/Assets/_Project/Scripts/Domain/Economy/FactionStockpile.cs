using System;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>Lo que posee un bando: su reserva general y su Depósito (11_TDD §4.4 y §6.5).</summary>
    public sealed class FactionStockpile
    {
        public ResourcePool Resources { get; }

        public Depot Depot { get; }

        public FactionStockpile(ResourcePool resources, Depot depot)
        {
            Resources = resources ?? throw new ArgumentNullException(nameof(resources));
            Depot = depot ?? throw new ArgumentNullException(nameof(depot));
        }
    }
}
