using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Regla de dónde puede ir un río, guiada por datos (07_Biblia_de_Arte §6.1.8): una arista admite río solo si
    /// ninguna de sus dos casillas es agua y el relieve de ambas tiene <c>allowsRiver</c>. La usan el pincel de aristas
    /// del editor y <see cref="MapValidator"/>, así el pincel no permite lo que el validador rechazaría.
    /// </summary>
    public sealed class RiverRules
    {
        public const string Water = "river.water";
        public const string ReliefNotAllowed = "river.reliefNotAllowed";
        public const string OutsideMap = "river.outsideMap";

        private readonly Dictionary<string, TerrainRules> _terrains = new Dictionary<string, TerrainRules>();
        private readonly Dictionary<Relief, ReliefRules> _reliefs = new Dictionary<Relief, ReliefRules>();

        public RiverRules(IEnumerable<TerrainRules> terrains, IEnumerable<ReliefRules> reliefs)
        {
            foreach (TerrainRules rules in terrains ?? throw new ArgumentNullException(nameof(terrains)))
                _terrains[rules.Id] = rules;
            foreach (ReliefRules rules in reliefs ?? throw new ArgumentNullException(nameof(reliefs)))
                _reliefs[rules.Relief] = rules;
        }

        /// <summary>Si la arista entre dos casillas con ese terreno y relieve puede tener río; si no, la razón.</summary>
        public ValidationResult CanHaveRiver(string terrainA, Relief reliefA, string terrainB, Relief reliefB)
        {
            if (IsWater(terrainA) || IsWater(terrainB)) return ValidationResult.Fail(Water);
            if (!AllowsRiver(reliefA) || !AllowsRiver(reliefB)) return ValidationResult.Fail(ReliefNotAllowed);
            return ValidationResult.Ok;
        }

        private bool IsWater(string terrain)
        {
            if (!_terrains.TryGetValue(terrain, out TerrainRules rules))
                throw new ArgumentException($"No hay reglas para el terreno '{terrain}'.");
            return rules.IsWater;
        }

        private bool AllowsRiver(Relief relief)
        {
            if (!_reliefs.TryGetValue(relief, out ReliefRules rules))
                throw new ArgumentException($"No hay reglas para el relieve '{relief}'.");
            return rules.AllowsRiver;
        }
    }
}
