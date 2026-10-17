using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de colocación de un edificio, tomadas de <c>BuildingDefinition</c>
    /// (<c>allowedTerrains</c>, <c>allowedReliefs</c>, <c>requiredWorkKind</c>). Ver 03_Balance §7.8.
    /// </summary>
    public sealed class BuildingRules
    {
        private readonly HashSet<string> _allowedTerrains;
        private readonly HashSet<Relief> _allowedReliefs;

        public string Id { get; }

        /// <summary>Clase de trabajo que debe tener el recurso de la casilla (Chacra = Cosecha, Corral = Rebaño).</summary>
        public WorkKind? RequiredWorkKind { get; }

        public bool RequiresResource => RequiredWorkKind.HasValue;

        public BuildingRules(
            string id,
            IEnumerable<string> allowedTerrains,
            IEnumerable<Relief> allowedReliefs,
            WorkKind? requiredWorkKind = null)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("El edificio necesita un id.", nameof(id));
            Id = id;
            _allowedTerrains = new HashSet<string>(allowedTerrains ?? throw new ArgumentNullException(nameof(allowedTerrains)));
            _allowedReliefs = new HashSet<Relief>(allowedReliefs ?? throw new ArgumentNullException(nameof(allowedReliefs)));
            RequiredWorkKind = requiredWorkKind;
        }

        public bool AllowsTerrain(string terrainId) => _allowedTerrains.Contains(terrainId);

        public bool AllowsRelief(Relief relief) => _allowedReliefs.Contains(relief);

        /// <summary>Verdadero si no pide recurso, o si el recurso de la casilla tiene la clase de trabajo pedida.</summary>
        public bool IsResourceSatisfied(ResourceNode resource) =>
            !RequiresResource || (resource != null && resource.WorkKind == RequiredWorkKind.Value);
    }
}
