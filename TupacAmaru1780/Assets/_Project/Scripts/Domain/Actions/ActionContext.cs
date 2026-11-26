using System;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Lo que una acción necesita saber de la partida para decidir si una unidad puede ejecutarla (11_TDD §6.22, decisión 31-10): las
    /// unidades, la grilla, lo que ve cada bando y el planificador de movimiento. <b>Se sustituye por <c>GameState</c> cuando exista</b>;
    /// las firmas de <see cref="IUnitAction"/> solo cambian en este parámetro.
    /// </summary>
    public sealed class ActionContext
    {
        public ActionContext(
            UnitRoster roster, MapGrid grid, MovePlanner planner, IVisibilityQuery visibility = null, MapData map = null)
        {
            Roster = roster ?? throw new ArgumentNullException(nameof(roster));
            Grid = grid ?? throw new ArgumentNullException(nameof(grid));
            Planner = planner ?? throw new ArgumentNullException(nameof(planner));
            Visibility = visibility ?? VisibilityQueries.AllVisible;
            Map = map;
        }

        public UnitRoster Roster { get; }

        public MapGrid Grid { get; }

        public MovePlanner Planner { get; }

        /// <summary>Qué casillas ve cada bando: el clic derecho solo decide con lo que el bando ve.</summary>
        public IVisibilityQuery Visibility { get; }

        /// <summary>Mapa con sus pueblos: decide qué edificios son propios (Equipar, #32). <c>null</c> si la partida aún no lo pasa.</summary>
        public MapData Map { get; }
    }
}
