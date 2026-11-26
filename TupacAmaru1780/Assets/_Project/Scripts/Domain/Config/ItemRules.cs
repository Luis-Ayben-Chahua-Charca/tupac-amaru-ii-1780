using System;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Receta inmutable de un objeto, tomada de <c>ItemDefinition</c> (11_TDD §4.1 y §6.6; decisión 26-11): costo, turnos base y edificio
    /// donde se fabrica (<see cref="ProducedAt"/>, el id de un <c>BuildingDefinition</c> con Fabrication). Un objeto sin
    /// <see cref="ProducedAt"/> no se fabrica (caballo ensillado, animal de carga). Valores en 03_Balance §7.7.
    /// </summary>
    public sealed class ItemRules
    {
        public string Id { get; }

        /// <summary>Recursos que se descuentan al iniciar la orden (03_Balance §7.7, I12).</summary>
        public ResourceCost Cost { get; }

        /// <summary>Turnos base de fabricación, antes de los bonos (03_Balance §7.7); 0 si no se fabrica.</summary>
        public int BaseTurns { get; }

        /// <summary>Id del edificio donde se fabrica (Herrería u Obraje); <c>null</c> si no se fabrica.</summary>
        public string ProducedAt { get; }

        public bool IsCraftable => ProducedAt != null;

        public ItemRules(string id, ResourceCost cost, int baseTurns, string producedAt)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("El objeto necesita un id.", nameof(id));
            Id = id;
            ProducedAt = string.IsNullOrEmpty(producedAt) ? null : producedAt;
            if (ProducedAt != null && baseTurns < 1)
                throw new ArgumentOutOfRangeException(nameof(baseTurns), baseTurns, $"El objeto '{id}' se fabrica y necesita al menos 1 turno.");
            if (ProducedAt == null && (baseTurns != 0 || !cost.IsEmpty))
                throw new ArgumentException($"El objeto '{id}' tiene costo o turnos pero no dice dónde se fabrica.", nameof(producedAt));
            Cost = cost;
            BaseTurns = baseTurns;
        }

        /// <summary>No se fabrica: ni costo ni turnos.</summary>
        public static ItemRules NotCraftable(string id) => new ItemRules(id, ResourceCost.None, 0, null);

        /// <summary>Se puede fabricar en ese edificio: es el de la receta y tiene la habilidad Fabrication (decisión 26-11, P3).</summary>
        public bool CanBeMadeAt(BuildingRules building)
        {
            if (building == null) throw new ArgumentNullException(nameof(building));
            return IsCraftable && building.Id == ProducedAt && building.Has(BuildingAbilityKind.Fabrication);
        }
    }
}
