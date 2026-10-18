using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Recurso de una casilla (maíz, ovejas, vacas, llamas/alpacas, vizcachas, frutales).
    /// <see cref="RemainingStock"/>: <c>null</c> = sin límite; <c>0</c> = agotado (nunca 0 como
    /// "sin límite" en el estado). Ver 11_TDD §4.1 y §5.2.
    /// </summary>
    public sealed class ResourceNode
    {
        public string Id { get; }
        public WorkKind WorkKind { get; }
        public Fixed4? RemainingStock { get; set; }

        public bool IsUnlimited => !RemainingStock.HasValue;
        public bool IsDepleted => RemainingStock.HasValue && RemainingStock.Value == Fixed4.Zero;

        public ResourceNode(string id, WorkKind workKind, Fixed4? remainingStock)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("El recurso necesita un id.", nameof(id));
            if (remainingStock.HasValue && remainingStock.Value.IsNegative)
                throw new ArgumentException("El stock del recurso no puede ser negativo.", nameof(remainingStock));
            Id = id;
            WorkKind = workKind;
            RemainingStock = remainingStock;
        }
    }
}
