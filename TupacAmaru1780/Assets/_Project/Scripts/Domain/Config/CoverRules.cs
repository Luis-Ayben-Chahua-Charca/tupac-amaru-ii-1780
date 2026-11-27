using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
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

        /// <summary>Ciclo y rendimiento de la tala (bosque: 2 turnos, +5 Madera del stock; 03_Balance §7.5, #9); <c>null</c> si no se tala.</summary>
        public WorkYield Work { get; }

        public CoverRules(CoverType cover, Fixed4 moveCostAdd, WorkYield work = null)
        {
            Work = work;
            if (moveCostAdd.IsNegative)
                throw new ArgumentException("El costo de la cobertura no puede ser negativo.", nameof(moveCostAdd));
            Cover = cover;
            MoveCostAdd = moveCostAdd;
        }
    }
}
