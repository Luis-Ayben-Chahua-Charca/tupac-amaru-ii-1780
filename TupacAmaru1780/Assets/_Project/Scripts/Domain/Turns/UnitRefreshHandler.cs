using System;
using System.Collections.Generic;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Turns
{
    /// <summary>
    /// Paso 1h (Restaurar, 11_TDD §6.1): a cada unidad le devuelve su movimiento y limpia «tiene órdenes» (<see cref="Unit.ResetTurnState"/>).
    /// Hoy el movimiento es el base; el bono de las auras (paso 1b) lo suma cuando existan. No produce hechos.
    /// </summary>
    public sealed class UnitRefreshHandler : ITurnStepHandler
    {
        private readonly UnitRoster _roster;

        public UnitRefreshHandler(UnitRoster roster)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
        }

        public TurnStep Step => TurnStep.Refresh;

        public void Run(int turn, List<DomainEvent> output)
        {
            foreach (Unit unit in _roster.Units) unit.ResetTurnState();
        }
    }
}
