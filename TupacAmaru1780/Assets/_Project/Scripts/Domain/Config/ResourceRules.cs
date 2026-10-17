using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de un recurso de casilla, tomadas de <c>ResourceNodeDefinition.ToRules()</c>
    /// (id, <c>workKind</c>, stock). Ver 11_Arquitectura_Tecnica_TDD §4.1 y §4.2.
    /// </summary>
    public sealed class ResourceRules
    {
        public string Id { get; }
        public WorkKind WorkKind { get; }

        /// <summary>Stock de la definición: cero significa sin límite.</summary>
        public Fixed4 Stock { get; }

        public ResourceRules(string id, WorkKind workKind, Fixed4 stock)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("El recurso necesita un id.", nameof(id));
            if (stock.IsNegative)
                throw new ArgumentException("El stock del recurso no puede ser negativo.", nameof(stock));
            Id = id;
            WorkKind = workKind;
            Stock = stock;
        }

        /// <summary>Crea el nodo de una casilla: stock cero en la definición → <c>null</c> (sin límite).</summary>
        public ResourceNode CreateNode() =>
            new ResourceNode(Id, WorkKind, Stock == Fixed4.Zero ? (Fixed4?)null : Stock);
    }
}
