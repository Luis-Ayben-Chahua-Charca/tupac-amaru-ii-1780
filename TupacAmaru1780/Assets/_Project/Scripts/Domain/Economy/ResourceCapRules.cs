using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Tope de un recurso de la reserva, tomado de <c>ResourceDefinition.cap</c> (03_Balance §7.4: Comida 100; Madera, Metal,
    /// Pólvora y Textiles 50). No se llama <c>ResourceRules</c> porque ese nombre es el de los recursos de casilla.
    /// </summary>
    public sealed class ResourceCapRules
    {
        public ResourceType Type { get; }

        /// <summary>Máximo que admite la reserva; mayor que cero.</summary>
        public Fixed4 Cap { get; }

        public ResourceCapRules(ResourceType type, Fixed4 cap)
        {
            ResourceTypes.Require(type);
            if (cap <= Fixed4.Zero)
                throw new ArgumentException($"El tope de {type} debe ser mayor que cero.", nameof(cap));
            Type = type;
            Cap = cap;
        }
    }
}
