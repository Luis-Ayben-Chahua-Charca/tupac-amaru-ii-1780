using System;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// El turno entra a un paso (11_TDD §6.1, TC-TURN-08). Su <see cref="DomainEvent.Step"/> es el paso al que entra. Se
    /// publica una vez por cada paso, en el orden fijo, aunque el paso no tenga manejadores todavía.
    /// </summary>
    public sealed class StepChanged : DomainEvent
    {
        public StepChanged(int turn, TurnStep step, string cause) : base(turn, step, cause)
        {
            if (step == TurnStep.None)
                throw new ArgumentException("El turno no puede entrar al paso 'None'.", nameof(step));
        }
    }
}
