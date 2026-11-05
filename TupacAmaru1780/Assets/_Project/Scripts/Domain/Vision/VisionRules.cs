using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Vision
{
    /// <summary>
    /// Lo que cada relieve hace a la visión (03_Balance §6.1 y §6.3): bono de radio, si bloquea la línea y si quien observa
    /// desde él ve por encima. Es una vista de solo lectura de los datos de <see cref="ReliefRules"/>; no tiene valores propios.
    /// </summary>
    public sealed class VisionRules
    {
        private readonly Dictionary<Relief, ReliefRules> _reliefs = new Dictionary<Relief, ReliefRules>();

        public VisionRules(IEnumerable<ReliefRules> reliefs)
        {
            foreach (ReliefRules rules in reliefs ?? throw new ArgumentNullException(nameof(reliefs)))
                _reliefs[rules.Relief] = rules;
        }

        /// <summary>Radio extra de quien observa desde este relieve.</summary>
        public int BonusOf(Relief relief) => Require(relief).VisionBonus;

        /// <summary>Si una casilla de este relieve tapa la línea de visión a quien está más abajo.</summary>
        public bool Blocks(Relief relief) => Require(relief).BlocksLineOfSight;

        /// <summary>Si quien observa desde este relieve ve por encima de lo que bloquea.</summary>
        public bool SeesOver(Relief relief) => Require(relief).SeesOverBlockers;

        private ReliefRules Require(Relief relief)
        {
            if (!_reliefs.TryGetValue(relief, out ReliefRules rules))
                throw new ArgumentException($"No hay reglas de visión para el relieve '{relief}'.", nameof(relief));
            return rules;
        }
    }
}
