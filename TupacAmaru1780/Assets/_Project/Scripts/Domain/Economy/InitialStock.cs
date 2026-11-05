using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Reserva y objetos del Depósito con los que empieza un bando (03_Balance §7.4: 40 / 10 / 6 / 12 / 6 y la lista de objetos
    /// de <c>GameBalanceConfig.initialDepotItems</c>). Es inmutable y se aplica una sola vez a una reserva nueva con
    /// <see cref="ApplyTo"/>. Los ids de objeto llegan por datos; no se comprueba aquí que existan (llegará con <c>ItemDefinition</c>, US-15).
    /// </summary>
    public sealed class InitialStock
    {
        private readonly List<KeyValuePair<string, int>> _depotItems = new List<KeyValuePair<string, int>>();

        public ResourceCost Reserve { get; }

        /// <summary>Objetos iniciales del Depósito, en el orden en que se dieron.</summary>
        public IReadOnlyList<KeyValuePair<string, int>> DepotItems => _depotItems;

        public InitialStock(ResourceCost reserve, IEnumerable<KeyValuePair<string, int>> depotItems)
        {
            if (depotItems == null) throw new ArgumentNullException(nameof(depotItems));

            Reserve = reserve;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, int> item in depotItems)
            {
                if (string.IsNullOrEmpty(item.Key))
                    throw new ArgumentException("Un objeto inicial del Depósito necesita un id.", nameof(depotItems));
                if (item.Value <= 0)
                    throw new ArgumentException($"El objeto inicial '{item.Key}' debe tener una cantidad mayor que cero.", nameof(depotItems));
                if (!seen.Add(item.Key))
                    throw new ArgumentException($"El objeto inicial '{item.Key}' está repetido.", nameof(depotItems));
                _depotItems.Add(item);
            }
        }

        /// <summary>
        /// Carga la reserva y el Depósito de <paramref name="target"/>. Falla si algún recurso inicial supera su tope (en vez de
        /// perder el sobrante sin avisar): sería un error del dato.
        /// </summary>
        public void ApplyTo(FactionStockpile target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));

            for (int i = 0; i < ResourceTypes.Count; i++)
            {
                ResourceType type = ResourceTypes.At(i);
                if (Reserve.Get(type) > target.Resources.CapOf(type))
                    throw new InvalidOperationException($"La reserva inicial de {type} supera su tope.");
            }

            target.Resources.AddAll(Reserve);
            foreach (KeyValuePair<string, int> item in _depotItems)
                target.Depot.Add(item.Key, item.Value);
        }
    }
}
