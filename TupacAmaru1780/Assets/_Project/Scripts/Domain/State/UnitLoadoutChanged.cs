using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Cambió el equipo de una unidad: equipó, desequipó o cambió un objeto en el Depósito (#32). Lo publica quien aplica el cambio
    /// (<c>DepotEquipping</c> no publica: devuelve el resultado) y el HUD lo escucha para volver a leer Z4. No lleva el equipo: quien
    /// escucha consulta la unidad.
    /// </summary>
    public sealed class UnitLoadoutChanged : DomainEvent
    {
        public UnitId Unit { get; }

        public UnitLoadoutChanged(int turn, string cause, UnitId unit) : base(turn, cause)
        {
            Unit = unit;
        }
    }
}
