using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Reserva y Depósito de cada bando: <see cref="Get"/> devuelve el de la facción pedida (decisión 05-11, #10; base de
    /// DA-62). Hasta que exista <c>GameState</c>, esta clase hace de contenedor y <c>GameState</c> la absorberá. En el MVP solo
    /// la facción rebelde recibe datos iniciales: la realista existe con la reserva vacía y los mismos topes, no es un error.
    /// </summary>
    public sealed class FactionStockpiles
    {
        private readonly Dictionary<Faction, FactionStockpile> _byFaction = new Dictionary<Faction, FactionStockpile>();

        /// <param name="caps">Un tope por recurso; cada bando recibe su propia reserva con estos topes.</param>
        public FactionStockpiles(IEnumerable<ResourceCapRules> caps)
        {
            if (caps == null) throw new ArgumentNullException(nameof(caps));

            var capList = new List<ResourceCapRules>(caps);
            foreach (Faction faction in (Faction[])Enum.GetValues(typeof(Faction)))
                _byFaction.Add(faction, new FactionStockpile(new ResourcePool(capList), new Depot()));
        }

        public FactionStockpile Get(Faction faction)
        {
            if (!_byFaction.TryGetValue(faction, out FactionStockpile stockpile))
                throw new ArgumentOutOfRangeException(nameof(faction), $"No hay reserva para el bando {(int)faction}.");
            return stockpile;
        }

        /// <summary>Todos los bandos en orden de la enumeración (para recorrer de forma determinista).</summary>
        public IEnumerable<KeyValuePair<Faction, FactionStockpile>> All()
        {
            foreach (Faction faction in (Faction[])Enum.GetValues(typeof(Faction)))
                yield return new KeyValuePair<Faction, FactionStockpile>(faction, _byFaction[faction]);
        }
    }
}
