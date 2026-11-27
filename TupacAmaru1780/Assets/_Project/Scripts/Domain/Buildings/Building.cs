using System;

namespace TupacAmaru.Domain.Buildings
{
    /// <summary>
    /// Instancia de un edificio en una casilla. Por ahora solo referencia su definición;
    /// el estado (lotes restantes, ranuras) se agrega con la economía del Sprint 3.
    /// </summary>
    public sealed class Building
    {
        public string DefinitionId { get; }

        /// <summary>Lotes ya extraídos al desmantelar (Casa del corregidor); con <c>maxLots</c> ya no rinde (03_Balance §7.5, #9).</summary>
        public int LotsTaken { get; internal set; }

        public Building(string definitionId)
        {
            if (string.IsNullOrEmpty(definitionId))
                throw new ArgumentException("El edificio necesita el id de su definición.", nameof(definitionId));
            DefinitionId = definitionId;
        }
    }
}
