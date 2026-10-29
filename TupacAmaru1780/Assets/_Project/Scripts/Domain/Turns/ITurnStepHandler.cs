using System.Collections.Generic;
using TupacAmaru.Domain.State;

namespace TupacAmaru.Domain.Turns
{
    /// <summary>
    /// Lo que hace un sistema en un paso del turno (11_TDD §6.1): producción, trabajo, raciones, abandono, restaurar… Se registra en
    /// <see cref="TurnPipeline.AddHandler"/> y se ejecuta cuando el turno entra a su <see cref="Step"/>, en el orden de registro. Un
    /// paso sin manejadores no hace nada: así los sistemas que aún no existen quedan «vacíos» y se enganchan después sin tocar el pipeline.
    /// </summary>
    public interface ITurnStepHandler
    {
        /// <summary>Paso del turno en el que corre.</summary>
        TurnStep Step { get; }

        /// <summary>Ejecuta el paso del <paramref name="turn"/> y agrega a <paramref name="output"/> los hechos que produce.</summary>
        void Run(int turn, List<DomainEvent> output);
    }
}
