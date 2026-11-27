using System;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Ciclo y rendimiento de un trabajo en bucle (03_Balance §7.5; 11_TDD §6.7; decisión del humano, 26-11): cada
    /// <see cref="CycleTurns"/> turnos entrega <see cref="Yield"/>, a la reserva del bando o, si <see cref="ToCarry"/>, a la carga de la
    /// unidad (caza y recolección). Vive junto a su fuente: la habilidad Production o Extraction del edificio, el recurso que se trabaja
    /// sin edificio o la cobertura (tala). Valor inmutable.
    /// </summary>
    public sealed class WorkYield
    {
        public WorkYield(int cycleTurns, ResourceCost yield, bool toCarry)
        {
            if (cycleTurns < 1)
                throw new ArgumentOutOfRangeException(nameof(cycleTurns), cycleTurns, "El ciclo de trabajo dura al menos un turno.");
            if (yield.IsEmpty)
                throw new ArgumentException("Un trabajo en bucle tiene que rendir algún recurso.", nameof(yield));
            CycleTurns = cycleTurns;
            Yield = yield;
            ToCarry = toCarry;
        }

        /// <summary>Turnos del ciclo, antes de las reducciones (chacra 3; corral, obraje, tala… 2).</summary>
        public int CycleTurns { get; }

        /// <summary>Lo que rinde un ciclo, antes de los bonos (chacra +8 Comida).</summary>
        public ResourceCost Yield { get; }

        /// <summary>Entrega a la carga de la unidad, con tope (vizcachas y frutales), en lugar de a la reserva.</summary>
        public bool ToCarry { get; }
    }
}
