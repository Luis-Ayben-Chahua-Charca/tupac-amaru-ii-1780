using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// El calendario terminó (decisión 29-10): se acabó <c>EndTurn</c> y la partida queda terminada; no hay turno siguiente. No
    /// lleva final: el chequeo de final (<c>EndingEvaluator</c>, S5) se engancha a este punto. Se publica en el paso 5
    /// (<see cref="TurnStep.EndingCheck"/>).
    /// </summary>
    public sealed class CalendarEnded : DomainEvent
    {
        public CalendarEnded(int turn, string cause) : base(turn, TurnStep.EndingCheck, cause)
        {
        }
    }
}
