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
    /// sobre él (decisión 31-10). Cuando exista el combate, <i>Atacar</i> se decide aquí antes que <i>Mover</i>; un caballo suelto ensillado
    /// propio en la casilla o al lado se monta (TC-CMD-06, #34); el edificio propio llega con su historia.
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

            // Caballo suelto ensillado propio en la casilla, la suya o una vecina → Montar (01 §18.7, TC-CMD-06; #34). Si no se puede
            // montar (sin ensillar, ya montada…), la casilla se trata como cualquier otra: Mover.
            if (_catalog.TryGet(UnitActionId.Mount, out IUnitAction mount) && mount.CanTarget(unit, target, context).IsValid)
                return ActionResolution.For(mount.Id, mount.ToCommand(unit, target));

            ValidationResult result = move.CanTarget(unit, target, context);
            return result.IsValid
                ? ActionResolution.For(move.Id, move.ToCommand(unit, target))
                : ActionResolution.None(result.ReasonKey);
        }
    }
}
