using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Recurso de una casilla (maíz, ovejas, vacas, llamas/alpacas, vizcachas, frutales…).
    /// <see cref="RemainingStock"/> en cero significa sin límite. Ver 11_TDD §4.1 y §5.2.
    /// </summary>
    public sealed class ResourceNode
    {
        public string Id { get; }
        public Fixed4 RemainingStock { get; set; }

        public ResourceNode(string id, Fixed4 remainingStock)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("El recurso necesita un id.", nameof(id));
            if (remainingStock.IsNegative)
                throw new ArgumentException("El stock del recurso no puede ser negativo.", nameof(remainingStock));
            Id = id;
            RemainingStock = remainingStock;
        }
    }
}
