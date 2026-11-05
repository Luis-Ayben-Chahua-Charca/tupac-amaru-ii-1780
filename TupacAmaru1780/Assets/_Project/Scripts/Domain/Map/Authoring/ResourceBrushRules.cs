using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;

namespace TupacAmaru.Domain.Map.Authoring
{
    /// <summary>
    /// Protege los edificios al pintar recursos (#149; TC-MAP-23): un edificio que pide un recurso (<c>requiredWorkKind</c>, 03_Balance §7.8:
    /// Chacra = Cosecha, Corral = Rebaño) no puede quedarse sin él. Cambiar o borrar el recurso de una casilla con ese edificio solo se
    /// permite si el recurso nuevo tiene la misma clase de trabajo; si no, se rechaza con <see cref="PlacementValidator.MissingResource"/>.
    /// Es el sentido inverso de <see cref="BuildingEditing.TryPlace"/>, que impide colocar el edificio sin su recurso. Una casilla sin
    /// edificio, o con uno que no pide recurso (Tambo), no tiene restricciones.
    /// </summary>
    public sealed class ResourceBrushRules
    {
        private readonly Dictionary<string, BuildingRules> _buildings = new Dictionary<string, BuildingRules>();
        private readonly Dictionary<string, ResourceRules> _resources = new Dictionary<string, ResourceRules>();

        public ResourceBrushRules(IEnumerable<BuildingRules> buildings, IEnumerable<ResourceRules> resources)
        {
            foreach (BuildingRules rules in buildings ?? throw new ArgumentNullException(nameof(buildings)))
                _buildings[rules.Id] = rules;
            foreach (ResourceRules rules in resources ?? throw new ArgumentNullException(nameof(resources)))
                _resources[rules.Id] = rules;
        }

        /// <summary>
        /// Si se puede dejar <paramref name="resourceId"/> en la casilla (<c>null</c> o vacío = borrar el recurso). Si no, la razón
        /// (<see cref="PlacementValidator.MissingResource"/>).
        /// </summary>
        public ValidationResult CanSetResource(TileSpec tile, string resourceId)
        {
            if (string.IsNullOrEmpty(tile.BuildingId)) return ValidationResult.Ok;

            // Un edificio sin definición lo informa MapValidator (BuildingWithoutDefinition): aquí no se decide nada.
            if (!_buildings.TryGetValue(tile.BuildingId, out BuildingRules building) || !building.RequiresResource)
                return ValidationResult.Ok;

            if (string.IsNullOrEmpty(resourceId)) return ValidationResult.Fail(PlacementValidator.MissingResource);

            // Un recurso que no se conoce no se puede comprobar: se rechaza en vez de arriesgar el edificio.
            if (!_resources.TryGetValue(resourceId, out ResourceRules resource) || resource.WorkKind != building.RequiredWorkKind.Value)
                return ValidationResult.Fail(PlacementValidator.MissingResource);
            return ValidationResult.Ok;
        }
    }
}
