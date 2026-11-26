using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Qué capas admite una casilla según su terreno, guiado por datos (decisión 22-10): un terreno con
    /// <c>IsWater</c> solo admite la capa de terreno (relieve plano; sin camino, recurso, cobertura, edificio u obra,
    /// pueblo o zona, Plaza de Armas, fortificación, posición inicial ni río en sus aristas). Un terreno con
    /// <c>RejectsResource</c> (Ciudad/pueblo, decisión 26-11) no admite la capa de recurso. La usan los pinceles del editor y
    /// <see cref="MapValidator"/>. Ver 11_TDD §5.2.
    /// </summary>
    public sealed class TerrainLayerRules
    {
        public const string Water = "layer.water";

        /// <summary>El terreno no admite recurso (<c>rejectsResource</c>, decisión 26-11; texto en 04 §12.3).</summary>
        public const string NoResource = "layer.noResource";

        private readonly Dictionary<string, TerrainRules> _terrains = new Dictionary<string, TerrainRules>();

        public TerrainLayerRules(IEnumerable<TerrainRules> terrains)
        {
            foreach (TerrainRules rules in terrains ?? throw new ArgumentNullException(nameof(terrains)))
                _terrains[rules.Id] = rules;
        }

        public bool IsWater(string terrainId) => Get(terrainId).IsWater;

        /// <summary>El terreno no admite la capa de recurso (Ciudad/pueblo, decisión 26-11).</summary>
        public bool RejectsResource(string terrainId) => Get(terrainId).RejectsResource;

        /// <summary>
        /// Si una casilla de ese terreno admite la capa; si no, la razón (<see cref="Water"/> o, para el recurso,
        /// <see cref="NoResource"/>).
        /// </summary>
        public ValidationResult CanHold(string terrainId, MapLayer layer)
        {
            TerrainRules rules = Get(terrainId);
            if (rules.IsWater) return ValidationResult.Fail(Water);
            if (layer == MapLayer.Resource && rules.RejectsResource) return ValidationResult.Fail(NoResource);
            return ValidationResult.Ok;
        }

        private TerrainRules Get(string terrainId)
        {
            if (!_terrains.TryGetValue(terrainId ?? string.Empty, out TerrainRules rules))
                throw new ArgumentException($"No hay reglas para el terreno '{terrainId}'.");
            return rules;
        }

        /// <summary>Nombre de la capa en español, para los mensajes del editor.</summary>
        public static string Describe(MapLayer layer)
        {
            switch (layer)
            {
                case MapLayer.Relief: return "relieve";
                case MapLayer.Road: return "camino";
                case MapLayer.Resource: return "recurso";
                case MapLayer.Cover: return "cobertura";
                case MapLayer.Building: return "edificio u obra";
                case MapLayer.Settlement: return "pueblo o zona";
                case MapLayer.Plaza: return "Plaza de Armas";
                case MapLayer.Defense: return "fortificación";
                case MapLayer.Spawn: return "posición inicial";
                default: throw new ArgumentOutOfRangeException(nameof(layer), layer, "Capa desconocida.");
            }
        }
    }
}
