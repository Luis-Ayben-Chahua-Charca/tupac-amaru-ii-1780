using System;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Una invariante que no se cumple: su id (<c>I2</c>, de 11_TDD §9) y una descripción para el desarrollador.
    /// No es un texto del jugador.
    /// </summary>
    public readonly struct InvariantViolation
    {
        /// <summary>Id de la invariante, p. ej. <c>I2</c>.</summary>
        public string InvariantId { get; }

        /// <summary>Qué está mal y dónde (en español, para el registro de desarrollo).</summary>
        public string Message { get; }

        public InvariantViolation(string invariantId, string message)
        {
            if (string.IsNullOrEmpty(invariantId))
                throw new ArgumentException("La violación necesita el id de su invariante.", nameof(invariantId));
            InvariantId = invariantId;
            Message = message ?? string.Empty;
        }

        public override string ToString() => InvariantId + ": " + Message;
    }
}
