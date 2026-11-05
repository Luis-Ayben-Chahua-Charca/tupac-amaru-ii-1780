using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Inventario de objetos del Depósito de un bando (11_TDD §6.5): id de tipo (<see cref="string"/>, igual que en
    /// <c>UnitCatalog</c> y <c>UnitLoadout</c>; decisión 05-11) → cantidad. Nunca guarda cantidades negativas ni ceros.
    /// Se recorre en orden de id para que el resultado sea determinista (11_TDD §9, I15).
    /// </summary>
    public sealed class Depot
    {
        private readonly SortedDictionary<string, int> _items = new SortedDictionary<string, int>(StringComparer.Ordinal);

        /// <summary>Los objetos con su cantidad, en orden de id.</summary>
        public IEnumerable<KeyValuePair<string, int>> Items => _items;

        /// <summary>Cuántos tipos distintos hay.</summary>
        public int TypeCount => _items.Count;

        /// <summary>Cantidad que hay de <paramref name="itemId"/>; 0 si no hay ninguno.</summary>
        public int Count(string itemId) => itemId != null && _items.TryGetValue(itemId, out int count) ? count : 0;

        /// <summary>Agrega <paramref name="quantity"/> (mayor que cero) del objeto.</summary>
        public void Add(string itemId, int quantity)
        {
            RequireId(itemId);
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "La cantidad a agregar debe ser mayor que cero.");

            _items[itemId] = checked(Count(itemId) + quantity);
        }

        /// <summary>Saca <paramref name="quantity"/> del objeto; si no hay suficientes no saca nada y devuelve <c>false</c>.</summary>
        public bool TryRemove(string itemId, int quantity)
        {
            RequireId(itemId);
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "La cantidad a sacar debe ser mayor que cero.");

            int current = Count(itemId);
            if (current < quantity) return false;

            if (current == quantity) _items.Remove(itemId);
            else _items[itemId] = current - quantity;
            return true;
        }

        private static void RequireId(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
                throw new ArgumentException("El objeto necesita un id.", nameof(itemId));
        }
    }
}
