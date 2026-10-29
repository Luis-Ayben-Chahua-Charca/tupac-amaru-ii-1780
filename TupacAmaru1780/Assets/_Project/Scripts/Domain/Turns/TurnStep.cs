namespace TupacAmaru.Domain.Turns
{
    /// <summary>
    /// Los pasos del turno, en el orden fijo de 11_TDD §6.1. El valor numérico crece con el orden. <see cref="None"/> es para los
    /// hechos que no dependen de un paso. Los pasos 1a–1h forman el paso 1 (inicio del turno, automático); 2 es la fase libre del
    /// jugador; 3 cierra el turno del jugador; 4 es la fase realista y 5 el chequeo de final.
    /// </summary>
    public enum TurnStep
    {
        None = 0,

        /// <summary>1a · Calendario: dispara los hitos y avisos del turno.</summary>
        Milestones = 1,

        /// <summary>1b · Auras de los líderes.</summary>
        Auras = 2,

        /// <summary>1c · Producción.</summary>
        Production = 3,

        /// <summary>1d · Trabajo en bucle y obras.</summary>
        Work = 4,

        /// <summary>1e · Raciones.</summary>
        Rations = 5,

        /// <summary>1f · Abandono.</summary>
        Abandonment = 6,

        /// <summary>1g · Establo, encargos y reclutados en marcha.</summary>
        Logistics = 7,

        /// <summary>1h · Restaurar: movimiento y banderas del turno.</summary>
        Refresh = 8,

        /// <summary>2 · Fase del jugador: órdenes en el orden que quiera.</summary>
        PlayerPhase = 9,

        /// <summary>3 · Fin del turno del jugador.</summary>
        EndPlayerTurn = 10,

        /// <summary>4 · Fase realista.</summary>
        RealistPhase = 11,

        /// <summary>5 · Chequeo de final.</summary>
        EndingCheck = 12
    }
}
