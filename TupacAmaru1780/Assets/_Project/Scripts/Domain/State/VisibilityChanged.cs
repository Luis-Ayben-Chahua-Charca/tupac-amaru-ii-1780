using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// La niebla de un bando cambió (decisión 26-10; 11_TDD §5.7). Lleva el bando y solo las casillas cuyo estado cambió, para
    /// que la vista actualice únicamente esas (11_TDD §11). Se publica por bando y por recálculo, y solo si cambió algo.
    /// Consultar el estado nuevo de cada casilla se hace en el <c>VisibilityMap</c> del bando.
    /// </summary>
    public sealed class VisibilityChanged : DomainEvent
    {
        public Faction Faction { get; }

        /// <summary>Casillas cuyo estado cambió (al menos una).</summary>
        public IReadOnlyList<HexCoord> Changed { get; }

        public VisibilityChanged(int turn, string cause, Faction faction, IReadOnlyList<HexCoord> changed)
            : base(turn, cause)
        {
            if (changed == null || changed.Count == 0)
                throw new ArgumentException("El evento necesita al menos una casilla cambiada.", nameof(changed));
            Faction = faction;
            Changed = changed;
        }
    }
}
