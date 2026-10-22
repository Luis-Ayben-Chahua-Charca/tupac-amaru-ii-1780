using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de una cobertura (<c>CoverDefinition</c>): cuánto suma al costo de entrar
    /// (el bosque suma 1, 03_Balance §6.1). Defensa y ocultación llegan con el combate y la ocultación (S4).
    /// </summary>
    public sealed class CoverRules
    {
        public CoverType Cover { get; }

        public Fixed4 MoveCostAdd { get; }

        public CoverRules(CoverType cover, Fixed4 moveCostAdd)
        {
            if (moveCostAdd.IsNegative)
                throw new ArgumentException("El costo de la cobertura no puede ser negativo.", nameof(moveCostAdd));
            Cover = cover;
            MoveCostAdd = moveCostAdd;
        }
    }
}
