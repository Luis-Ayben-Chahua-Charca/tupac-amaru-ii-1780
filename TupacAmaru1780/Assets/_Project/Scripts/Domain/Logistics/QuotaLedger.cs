using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Map;

namespace TupacAmaru.Domain.Logistics
{
    /// <summary>
    /// Cupo actual de cada pueblo (03_Balance §8.1–§8.2): parte de <c>Settlement.NeutralQuota</c> y baja de forma permanente cuando una
    /// unidad de ese origen se retira (I8, TC-ACT-07). Nunca queda negativo. El reclutamiento (S4) leerá de aquí.
    /// </summary>
    public sealed class QuotaLedger
    {
        private readonly Dictionary<SettlementId, int> _quotas = new Dictionary<SettlementId, int>();

        public QuotaLedger(MapData map)
        {
            if (map == null) throw new ArgumentNullException(nameof(map));
            foreach (Settlement settlement in map.Settlements)
                _quotas[settlement.Id] = Math.Max(0, settlement.NeutralQuota);
        }

        /// <summary>Cupo actual; 0 si el pueblo no existe.</summary>
        public int Get(SettlementId settlement) => _quotas.TryGetValue(settlement, out int quota) ? quota : 0;

        /// <summary>Resta <paramref name="amount"/> sin bajar de 0 y devuelve lo que restó de verdad.</summary>
        public int Reduce(SettlementId settlement, int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), "No se puede restar un cupo negativo.");
            if (!_quotas.TryGetValue(settlement, out int quota)) return 0;
            int taken = Math.Min(quota, amount);
            _quotas[settlement] = quota - taken;
            return taken;
        }
    }
}
