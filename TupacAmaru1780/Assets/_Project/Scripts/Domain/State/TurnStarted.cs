using System;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Empieza un turno (11_TDD §6.1). Se publica antes del paso 1a; la partida empieza en T1. El HUD (turno y fase) se
    /// actualiza con este hecho (13_Wireframes §7). Su paso es el primero del turno, <see cref="TurnStep.Milestones"/>.
    /// </summary>
    public sealed class TurnStarted : DomainEvent
    {
        public TurnStarted(int turn, string cause) : base(turn, TurnStep.Milestones, cause)
        {
            if (turn < 1)
                throw new ArgumentOutOfRangeException(nameof(turn), "La partida empieza en el turno 1.");
        }
    }
}
