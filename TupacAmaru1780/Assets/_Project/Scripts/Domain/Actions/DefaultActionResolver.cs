using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Clic derecho: la acción por defecto sobre una casilla (11_TDD §6.22, 01_GDD §18.7). Solo mira lo que el bando <b>ve</b>, así que no
    /// revela información: una casilla libre, o con un enemigo no visto, es <i>Mover</i> (TC-CMD-04 y TC-CMD-07; al ejecutar, la parada por
    /// emboscada se encarga). Hoy toda casilla se resuelve como <i>Mover</i> y, si no vale, «nada» con la misma razón que da el validador
    /// (TC-CMD-09): sobre un enemigo visible eso es <c>move.occupied</c>, porque <see cref="Pathfinding.MovePlanner"/> no deja terminar
    /// sobre él (decisión 31-10). Cuando exista el combate, <i>Atacar</i> se decide aquí antes que <i>Mover</i>; edificio propio y
    /// caballo suelto (TC-CMD-06) llegan con sus historias.
    /// </summary>
    public sealed class DefaultActionResolver
    {
        private readonly ActionCatalog _catalog;

        public DefaultActionResolver(ActionCatalog catalog)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        }

        public ActionResolution Resolve(Unit unit, HexCoord target, ActionContext context)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (context == null) throw new ArgumentNullException(nameof(context));

            if (!_catalog.TryGet(UnitActionId.Move, out IUnitAction move))
                throw new InvalidOperationException("El catálogo de acciones no tiene 'Mover': no hay acción por defecto.");

            ValidationResult result = move.CanTarget(unit, target, context);
            return result.IsValid
                ? ActionResolution.For(move.Id, move.ToCommand(unit, target))
                : ActionResolution.None(result.ReasonKey);
        }
    }
}
