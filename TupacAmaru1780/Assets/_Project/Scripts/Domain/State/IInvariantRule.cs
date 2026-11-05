using System.Collections.Generic;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Una regla de 11_TDD §9 que <see cref="InvariantChecker"/> comprueba. Cada Issue agrega la suya; la regla solo lee el
    /// contexto y anota cada violación que encuentra, sin cambiar el estado.
    /// </summary>
    public interface IInvariantRule
    {
        /// <summary>Id de la invariante, p. ej. <c>I2</c>.</summary>
        string InvariantId { get; }

        /// <summary>Agrega a <paramref name="violations"/> cada violación encontrada en <paramref name="context"/>.</summary>
        void Check(InvariantContext context, List<InvariantViolation> violations);
    }
}
