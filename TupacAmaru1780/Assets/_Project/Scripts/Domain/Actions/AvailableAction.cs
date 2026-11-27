using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Una acción del catálogo con su disponibilidad para una unidad: el panel dibuja un botón por entrada y, si está deshabilitada,
    /// muestra la razón (<see cref="ValidationResult.ReasonKey"/>) en el tooltip (TC-CMD-01).
    /// </summary>
    public readonly struct AvailableAction
    {
        /// <param name="nameKey">Clave del nombre; <c>null</c> = <c>action.&lt;id&gt;</c> (<see cref="ActionTextKeys.NameOf"/>).</param>
        public AvailableAction(IUnitAction action, ValidationResult availability, string nameKey = null)
        {
            Action = action ?? throw new ArgumentNullException(nameof(action));
            Availability = availability;
            NameKey = nameKey ?? ActionTextKeys.NameOf(action.Id);
        }

        /// <summary>Clave del nombre del botón: la de la acción o, si cambia con la unidad, la de ahora (Dejar el trabajo, #9).</summary>
        public string NameKey { get; }

        public IUnitAction Action { get; }

        public UnitActionId Id => Action.Id;

        public ValidationResult Availability { get; }

        public bool IsEnabled => Availability.IsValid;

        /// <summary>Clave de la razón de la deshabilitación; <c>null</c> si la acción está disponible.</summary>
        public string ReasonKey => Availability.ReasonKey;
    }
}
