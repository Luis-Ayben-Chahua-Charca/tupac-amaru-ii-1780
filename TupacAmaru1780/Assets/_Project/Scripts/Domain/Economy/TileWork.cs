using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Trabajo en bucle de una casilla (11_TDD §6.7, DA-46; #9). Vive en la casilla, no en la unidad: si el trabajador se va o se cambia,
    /// el progreso se pierde (TC-WORK-03). <see cref="CycleTurns"/> y <see cref="YieldSnapshot"/> se fijan al empezar cada ciclo: un líder
    /// que llega a mitad de ciclo no cambia el ciclo en curso (TC-WORK-02). Lo crea, avanza y termina <see cref="WorkSystem"/>.
    /// </summary>
    public sealed class TileWork
    {
        internal TileWork(UnitId worker, Faction faction, int cycleTurns, ResourceCost yieldSnapshot)
        {
            Worker = worker;
            Faction = faction;
            StartCycle(cycleTurns, yieldSnapshot);
        }

        /// <summary>Unidad que trabaja; queda Ocupada mientras dure el trabajo (I6).</summary>
        public UnitId Worker { get; }

        /// <summary>Bando del trabajador: a su reserva va lo que rinde.</summary>
        public Faction Faction { get; }

        /// <summary>Turnos del ciclo en curso, fijados al empezarlo (Micaela logística −1, mín. 1).</summary>
        public int CycleTurns { get; private set; }

        /// <summary>Turnos trabajados del ciclo en curso; sube 1 en el paso 1d y al llegar a <see cref="CycleTurns"/> se entrega.</summary>
        public int Progress { get; private set; }

        /// <summary>Lo que entregará el ciclo en curso, fijado al empezarlo (profesión ×1,5 y Micaela +1 Comida).</summary>
        public ResourceCost YieldSnapshot { get; private set; }

        internal void StartCycle(int cycleTurns, ResourceCost yieldSnapshot)
        {
            CycleTurns = cycleTurns;
            YieldSnapshot = yieldSnapshot;
            Progress = 0;
        }

        /// <summary>Suma un turno; verdadero si el ciclo terminó y hay que entregar.</summary>
        internal bool Advance()
        {
            Progress++;
            return Progress >= CycleTurns;
        }
    }
}
