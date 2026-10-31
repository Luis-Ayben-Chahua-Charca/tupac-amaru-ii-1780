using System;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Qué hace el clic derecho sobre una casilla: la acción por defecto y su orden, o «nada» con la razón (11_TDD §6.22).
    /// </summary>
    public sealed class ActionResolution
    {
        private ActionResolution(UnitActionId? action, ICommand command, ValidationResult result)
        {
            Action = action;
            Command = command;
            Result = result;
        }

        /// <summary>La acción elegida; <c>null</c> si no hay ninguna.</summary>
        public UnitActionId? Action { get; }

        /// <summary>La orden lista para ejecutar; <c>null</c> si no hay acción.</summary>
        public ICommand Command { get; }

        /// <summary>Válido si hay acción; si no, la razón para mostrar.</summary>
        public ValidationResult Result { get; }

        public bool HasAction => Action.HasValue;

        public string ReasonKey => Result.ReasonKey;

        public static ActionResolution For(UnitActionId action, ICommand command) =>
            new ActionResolution(action, command ?? throw new ArgumentNullException(nameof(command)), ValidationResult.Ok);

        public static ActionResolution None(string reasonKey) =>
            new ActionResolution(null, null, ValidationResult.Fail(reasonKey));
    }
}
