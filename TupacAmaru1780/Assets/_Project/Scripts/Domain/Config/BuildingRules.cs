using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de un edificio, tomadas de <c>BuildingDefinition</c>: colocación (<c>allowedTerrains</c>,
    /// <c>allowedReliefs</c>, <c>requiredWorkKind</c>; 03_Balance §7.8) y lista de habilidades (11_TDD §6.8, #31).
    /// </summary>
    public sealed class BuildingRules
    {
        private readonly HashSet<string> _allowedTerrains;
        private readonly HashSet<Relief> _allowedReliefs;
        private readonly List<BuildingAbility> _abilities = new List<BuildingAbility>();

        public string Id { get; }

        /// <summary>Clase de trabajo que debe tener el recurso de la casilla (Chacra = Cosecha, Corral = Rebaño).</summary>
        public WorkKind? RequiredWorkKind { get; }

        public bool RequiresResource => RequiredWorkKind.HasValue;

        /// <summary>Habilidades del edificio, en el orden de los datos; vacía para la iglesia y la base de mando.</summary>
        public IReadOnlyList<BuildingAbility> Abilities => _abilities;

        /// <summary>
        /// Comida que da forrajear en el edificio a un trabajador (chacra y corral, 03_Balance §7.3; decisión 28-11); reemplaza al del
        /// terreno. <c>null</c> = el edificio no cambia el forrajeo.
        /// </summary>
        public Fixed4? ForageWorker { get; }

        public BuildingRules(
            string id,
            IEnumerable<string> allowedTerrains,
            IEnumerable<Relief> allowedReliefs,
            WorkKind? requiredWorkKind = null,
            IEnumerable<BuildingAbility> abilities = null,
            Fixed4? forageWorker = null)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("El edificio necesita un id.", nameof(id));
            Id = id;
            _allowedTerrains = new HashSet<string>(allowedTerrains ?? throw new ArgumentNullException(nameof(allowedTerrains)));
            _allowedReliefs = new HashSet<Relief>(allowedReliefs ?? throw new ArgumentNullException(nameof(allowedReliefs)));
            RequiredWorkKind = requiredWorkKind;
            if (forageWorker.HasValue && forageWorker.Value.IsNegative)
                throw new ArgumentException($"El edificio '{id}' no puede tener forrajeo negativo.", nameof(forageWorker));
            ForageWorker = forageWorker;
            if (abilities == null) return;
            foreach (BuildingAbility ability in abilities)
            {
                if (ability == null)
                    throw new ArgumentException($"El edificio '{id}' tiene una habilidad vacía.", nameof(abilities));
                if (Has(ability.Kind))
                    throw new ArgumentException($"El edificio '{id}' repite la habilidad {ability.Kind}.", nameof(abilities));
                _abilities.Add(ability);
            }
        }

        public bool Has(BuildingAbilityKind kind) => TryGet(kind, out _);

        public bool TryGet(BuildingAbilityKind kind, out BuildingAbility ability)
        {
            for (int i = 0; i < _abilities.Count; i++)
            {
                if (_abilities[i].Kind != kind) continue;
                ability = _abilities[i];
                return true;
            }
            ability = null;
            return false;
        }

        public bool AllowsTerrain(string terrainId) => _allowedTerrains.Contains(terrainId);

        public bool AllowsRelief(Relief relief) => _allowedReliefs.Contains(relief);

        /// <summary>Verdadero si no pide recurso, o si el recurso de la casilla tiene la clase de trabajo pedida.</summary>
        public bool IsResourceSatisfied(ResourceNode resource) =>
            !RequiresResource || (resource != null && resource.WorkKind == RequiredWorkKind.Value);
    }
}
