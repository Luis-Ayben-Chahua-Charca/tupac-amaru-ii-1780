using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>Datos comunes de las pruebas de economía (US-10).</summary>
    internal static class EconomyFixture
    {
        /// <summary>Topes de 03_Balance §7.4: Comida 100; Madera, Metal, Pólvora y Textiles 50.</summary>
        public static List<ResourceCapRules> Caps() => new List<ResourceCapRules>
        {
            new ResourceCapRules(ResourceType.Food, Fixed4.FromUnits(100)),
            new ResourceCapRules(ResourceType.Wood, Fixed4.FromUnits(50)),
            new ResourceCapRules(ResourceType.Metal, Fixed4.FromUnits(50)),
            new ResourceCapRules(ResourceType.Powder, Fixed4.FromUnits(50)),
            new ResourceCapRules(ResourceType.Textiles, Fixed4.FromUnits(50))
        };

        /// <summary>Reserva inicial de Tinta (03_Balance §7.4): 40 / 10 / 6 / 12 / 6.</summary>
        public static ResourceCost InitialReserve() => ResourceCost.None
            .With(ResourceType.Food, Fixed4.FromUnits(40))
            .With(ResourceType.Wood, Fixed4.FromUnits(10))
            .With(ResourceType.Metal, Fixed4.FromUnits(6))
            .With(ResourceType.Powder, Fixed4.FromUnits(12))
            .With(ResourceType.Textiles, Fixed4.FromUnits(6));

        public static ResourcePool InitialPool()
        {
            var pool = new ResourcePool(Caps());
            pool.AddAll(InitialReserve());
            return pool;
        }
    }
}
