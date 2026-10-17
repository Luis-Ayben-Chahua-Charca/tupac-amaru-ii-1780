using System;

namespace TupacAmaru.Domain.Buildings
{
    /// <summary>
    /// Obra en curso en una casilla. Por ahora solo ocupa la casilla (TC-MAP-09);
    /// el constructor y el avance por turnos llegan con la construcción (Sprint 3).
    /// </summary>
    public sealed class Construction
    {
        public string DefinitionId { get; }
        public int RemainingTurns { get; }

        public Construction(string definitionId, int remainingTurns)
        {
            if (string.IsNullOrEmpty(definitionId))
                throw new ArgumentException("La obra necesita el id de su definición.", nameof(definitionId));
            if (remainingTurns < 0)
                throw new ArgumentOutOfRangeException(nameof(remainingTurns), "Los turnos restantes no pueden ser negativos.");
            DefinitionId = definitionId;
            RemainingTurns = remainingTurns;
        }
    }
}
