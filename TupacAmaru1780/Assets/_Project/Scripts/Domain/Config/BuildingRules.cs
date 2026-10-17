using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de colocación de un edificio, tomadas de <c>BuildingDefinition</c>
    /// (<c>allowedTerrains</c>, <c>allowedReliefs</c>, <c>requiredResource</c>). Ver 03_Balance §7.8.
    /// </summary>
    public sealed class BuildingRules
    {
        private readonly HashSet<string> _allowedTerrains;
        private readonly HashSet<Relief> _allowedReliefs;
        private readonly HashSet<string> _requiredResources;

        public string Id { get; }

        /// <summary>Si es <c>true</c>, la casilla debe tener alguno de los recursos requeridos.</summary>
        public bool RequiresResource => _requiredResources.Count > 0;

        /// <param name="requiredResourceIds">Ids de recurso aceptados (basta uno); <c>null</c> si no pide ninguno.</param>
        public BuildingRules(
            string id,
            IEnumerable<string> allowedTerrains,
            IEnumerable<Relief> allowedReliefs,
            IEnumerable<string> requiredResourceIds = null)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("El edificio necesita un id.", nameof(id));
            Id = id;
            _allowedTerrains = new HashSet<string>(allowedTerrains ?? throw new ArgumentNullException(nameof(allowedTerrains)));
            _allowedReliefs = new HashSet<Relief>(allowedReliefs ?? throw new ArgumentNullException(nameof(allowedReliefs)));
            _requiredResources = new HashSet<string>(requiredResourceIds ?? new string[0]);
        }

        public bool AllowsTerrain(string terrainId) => _allowedTerrains.Contains(terrainId);

        public bool AllowsRelief(Relief relief) => _allowedReliefs.Contains(relief);

        /// <summary>Verdadero si no pide recurso, o si <paramref name="resource"/> es uno de los aceptados.</summary>
        public bool IsResourceSatisfied(ResourceNode resource) =>
            !RequiresResource || (resource != null && _requiredResources.Contains(resource.Id));
    }
}
