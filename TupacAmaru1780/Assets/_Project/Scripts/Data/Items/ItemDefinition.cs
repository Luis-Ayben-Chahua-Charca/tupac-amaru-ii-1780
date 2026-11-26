using System;
using System.Collections.Generic;
using TupacAmaru.Data.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using UnityEngine;

namespace TupacAmaru.Data.Items
{
    /// <summary>
    /// Objeto del juego como ScriptableObject (11_TDD §4.1; decisión 26-11): id y receta (costo, turnos base y edificio donde se fabrica;
    /// 03_Balance §7.7). <see cref="EquipmentDefinition"/> hereda de aquí y añade la ranura y las estadísticas. Un objeto que no se
    /// equipa a la unidad (<c>montura</c>, la silla del inventario que se gasta al ensillar, #34) es un <see cref="ItemDefinition"/> sin ranura.
    /// </summary>
    [CreateAssetMenu(fileName = "ItemDefinition", menuName = "Tupac Amaru/Item Definition")]
    public class ItemDefinition : ScriptableObject
    {
        /// <summary>Un recurso de la receta tal como se escribe en el Inspector (números enteros, 03_Balance §7.7).</summary>
        [Serializable]
        public struct CostEntry
        {
            public ResourceType Type;

            [Tooltip("Cantidad entera mayor que cero.")]
            public int Amount;
        }

        [SerializeField] private string _id;

        [Header("Fabricación (03_Balance §7.7)")]
        [Tooltip("Edificio donde se fabrica (Herrería u Obraje). Vacío = no se fabrica (caballo ensillado, animal de carga).")]
        [SerializeField] private BuildingDefinition _producedAt;

        [Tooltip("Recursos que se descuentan al iniciar la orden. Vacío si no se fabrica.")]
        [SerializeField] private CostEntry[] _cost = new CostEntry[0];

        [Tooltip("Turnos base, antes del Artesano y de Micaela. 0 si no se fabrica.")]
        [SerializeField] private int _baseTurns;

        public string Id => _id;

        /// <summary>
        /// Receta inmutable del Dominio. Falla con el nombre del asset si un recurso se repite o no es mayor que cero, o si el costo y los
        /// turnos no cuadran con <c>producedAt</c>.
        /// </summary>
        public ItemRules ToItemRules()
        {
            ResourceCost cost = ResourceCost.None;
            var types = new HashSet<ResourceType>();
            foreach (CostEntry entry in _cost)
            {
                if (!types.Add(entry.Type))
                    throw new InvalidOperationException($"El objeto '{name}' repite el recurso {entry.Type} en su costo.");
                if (entry.Amount < 1)
                    throw new InvalidOperationException($"El objeto '{name}' tiene un costo de {entry.Type} que no es mayor que cero.");
                cost = cost.With(entry.Type, Fixed4.FromUnits(entry.Amount));
            }
            try
            {
                return new ItemRules(_id, cost, _baseTurns, _producedAt != null ? _producedAt.Id : null);
            }
            catch (ArgumentException exception)
            {
                throw new InvalidOperationException($"El objeto '{name}': {exception.Message}", exception);
            }
        }
    }
}
