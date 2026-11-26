using System.Collections.Generic;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;

namespace TupacAmaru.Domain.Map.Authoring
{
    /// <summary>
    /// Pincel de edificio inicial del editor de mapa (11_TDD §6.21): coloca un edificio solo si
    /// <see cref="PlacementValidator"/> lo permite sobre la casilla tal como está pintada, y devuelve la razón si no.
    /// Una casilla de agua no admite edificio (decisión 22-10). Para reemplazar un edificio hay que borrarlo antes.
    /// La ventana solo la llama.
    /// </summary>
    public static class BuildingEditing
    {
        /// <summary>El edificio no tiene definición de reglas.</summary>
        public const string Unknown = "building.unknown";

        /// <summary>
        /// Escribe <paramref name="buildingId"/> en la casilla si se puede colocar. La casilla se evalúa cargándola con
        /// <see cref="MapLoader"/> (así el recurso y el relieve cuentan igual que en el juego); si no se puede, no cambia.
        /// </summary>
        public static ValidationResult TryPlace(
            TileSpec[] tiles, int index, string buildingId, IEnumerable<BuildingRules> buildings, PlacementValidator validator,
            IEnumerable<ResourceRules> resources, TerrainLayerRules layers)
        {
            BuildingRules rules = Find(buildings, buildingId);
            if (rules == null) return ValidationResult.Fail(Unknown);

            ValidationResult allowed = layers.CanHold(tiles[index].Terrain, MapLayer.Building);
            if (!allowed.IsValid) return allowed;

            // Se evalúa una copia sin pueblo: el mapa de 1 × 1 no trae los pueblos y MapData rechazaría la casilla de una
            // zona de pueblo. PlacementValidator no mira el pueblo, así que el resultado no cambia.
            TileSpec probe = tiles[index];
            probe.SettlementId = string.Empty;
            var single = new MapSpec(1, 1, new[] { probe }, null, null);
            ValidationResult placement = validator.CanPlace(rules, MapLoader.Load(single, resources).Grid.Tiles[0]);
            if (!placement.IsValid) return placement;

            tiles[index].BuildingId = buildingId;
            return ValidationResult.Ok;
        }

        /// <summary>Quita el edificio de las casillas indicadas; devuelve cuántas lo tenían. Siempre se puede.</summary>
        public static int Remove(TileSpec[] tiles, IReadOnlyList<int> indices)
        {
            int removed = 0;
            for (int i = 0; i < indices.Count; i++)
            {
                if (string.IsNullOrEmpty(tiles[indices[i]].BuildingId)) continue;
                tiles[indices[i]].BuildingId = string.Empty;
                removed++;
            }
            return removed;
        }

        private static BuildingRules Find(IEnumerable<BuildingRules> buildings, string id)
        {
            foreach (BuildingRules rules in buildings)
                if (rules.Id == id) return rules;
            return null;
        }
    }
}
