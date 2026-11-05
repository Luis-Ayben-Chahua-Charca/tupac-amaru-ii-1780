using System;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Se dispara un hito del calendario, o su aviso previo (11_TDD §6.2; 13_Wireframes §7). Cada hito se dispara exactamente
    /// una vez (I4). El id es el de los datos (<c>CalendarEventDefinition.id</c>): el código no conoce ids de contenido. Un
    /// aviso lleva el turno del hito al que anuncia; en un hito, ese turno es el del propio hecho. Se publica en el paso 1a
    /// (<see cref="TurnStep.Milestones"/>), o antes del T1 si es el hito T0.
    /// </summary>
    public sealed class MilestoneFired : DomainEvent
    {
        /// <summary>Id del hito en los datos.</summary>
        public string MilestoneId { get; }

        /// <summary>Verdadero si es el aviso previo de un hito, no el hito.</summary>
        public bool IsWarning { get; }

        /// <summary>Turno del hito: el del propio hecho si no es un aviso; uno posterior si lo es.</summary>
        public int MilestoneTurn { get; }

        /// <summary>Clave del texto de 04_Guion que muestra la interfaz: la del hito, o la del aviso si <see cref="IsWarning"/>. Puede ser vacía.</summary>
        public string TextKey { get; }

        public MilestoneFired(int turn, string cause, string milestoneId, bool isWarning, int milestoneTurn, string textKey = null)
            : base(turn, TurnStep.Milestones, cause)
        {
            if (string.IsNullOrEmpty(milestoneId))
                throw new ArgumentException("Un hito necesita el id de sus datos.", nameof(milestoneId));
            if (isWarning && milestoneTurn <= turn)
                throw new ArgumentException("El aviso debe anunciar un hito posterior.", nameof(milestoneTurn));
            if (!isWarning && milestoneTurn != turn)
                throw new ArgumentException("Un hito que no es aviso ocurre en su propio turno.", nameof(milestoneTurn));

            MilestoneId = milestoneId;
            IsWarning = isWarning;
            MilestoneTurn = milestoneTurn;
            TextKey = textKey;
        }
    }
}
