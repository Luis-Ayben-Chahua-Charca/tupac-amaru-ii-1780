using System.Collections.Generic;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Map.Authoring;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// Reglas del Dominio ya construidas a partir de las definiciones de Data, listas para el editor de mapa:
    /// el validador, la regla de ríos del pincel de aristas, la regla de capas por terreno (el agua solo admite terreno)
    /// las reglas de recurso que necesita <c>MapLoader</c> y las de edificio con su validador de colocación (pincel de
    /// edificio inicial). Se arma con <see cref="MapEditorSettings.BuildContext"/>.
    /// </summary>
    public sealed class MapEditorContext
    {
        public MapValidator Validator { get; }
        public RiverRules Rivers { get; }
        public TerrainLayerRules Layers { get; }
        public IReadOnlyList<ResourceRules> ResourceRules { get; }
        public IReadOnlyList<BuildingRules> Buildings { get; }
        public PlacementValidator Placement { get; }
        public SpawnSideRules SpawnSides { get; }

        /// <summary>Protege los edificios al pintar recursos (#149): no deja un edificio sin el recurso que pide.</summary>
        public ResourceBrushRules ResourceBrush { get; }

        public MapEditorContext(
            MapValidator validator, RiverRules rivers, TerrainLayerRules layers, IReadOnlyList<ResourceRules> resourceRules,
            IReadOnlyList<BuildingRules> buildings, PlacementValidator placement, SpawnSideRules spawnSides)
        {
            Validator = validator;
            Rivers = rivers;
            Layers = layers;
            ResourceRules = resourceRules;
            Buildings = buildings;
            Placement = placement;
            SpawnSides = spawnSides;
            ResourceBrush = new ResourceBrushRules(buildings, resourceRules);
        }
    }
}
