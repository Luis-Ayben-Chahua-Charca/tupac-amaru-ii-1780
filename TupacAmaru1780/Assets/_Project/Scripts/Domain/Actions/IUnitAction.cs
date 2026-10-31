using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Una acción que una unidad puede hacer: la fuente única de reglas para el panel de órdenes, el clic derecho y la IA (11_TDD §6.22).
    /// <see cref="CommandValidator"/> usa la misma comprobación, así lo que el panel muestra deshabilitado se rechaza con la misma razón
    /// (TC-CMD-09). No cambia ningún estado.
    /// </summary>
    public interface IUnitAction
    {
        UnitActionId Id { get; }

        /// <summary>La unidad puede hacer esta acción ahora; si no, la clave de la razón (para el tooltip).</summary>
        ValidationResult CanExecute(Unit unit, ActionContext context);

        /// <summary>La acción es válida sobre esa casilla; si no, la clave de la razón.</summary>
        ValidationResult CanTarget(Unit unit, HexCoord target, ActionContext context);

        /// <summary>La orden que se manda a <see cref="CommandRunner"/>; no valida (eso lo hace <see cref="CanTarget"/>).</summary>
        ICommand ToCommand(Unit unit, HexCoord target);
    }
}
