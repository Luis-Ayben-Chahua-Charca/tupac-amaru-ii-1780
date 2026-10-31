using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Escenario de las pruebas del panel de órdenes (US-30; TC-CMD): grilla de valle 11 × 9, el comunero (movimiento 3), un bando que
    /// ve todo salvo las casillas marcadas, y el mismo planificador, validador y ejecutor que el juego.
    /// </summary>
    internal sealed class ActionFixture
    {
        public static readonly HexCoord Origin = new OffsetCoord(2, 4).ToHex();
        private const int East = 0;

        public sealed class SetVisibility : IVisibilityQuery
        {
            public readonly HashSet<HexCoord> Hidden = new HashSet<HexCoord>();

            public bool IsVisibleTo(Faction observer, HexCoord coord) => !Hidden.Contains(coord);
        }

        public readonly MapGrid Grid = new MapGrid(11, 9, TerrainIds.Valle);
        public readonly UnitRoster Roster = new UnitRoster(UnitTestCatalog.Build());
        public readonly SetVisibility Visibility = new SetVisibility();
        public readonly ActionContext Context;
        public readonly ActionCatalog Catalog = ActionCatalog.Default();
        public readonly DefaultActionResolver Resolver;
        public readonly CommandValidator Validator;
        public readonly CommandExecutor Executor;

        public ActionFixture()
        {
            var planner = new MovePlanner(Grid, TestConfigBuilder.NewMovementCost(), Roster, Visibility);
            Context = new ActionContext(Roster, Grid, planner, Visibility);
            Resolver = new DefaultActionResolver(Catalog);
            Validator = new CommandValidator(Roster, planner);
            Executor = new CommandExecutor(Roster, Validator);
        }

        public static HexCoord EastOf(int steps)
        {
            HexCoord result = Origin;
            for (int i = 0; i < steps; i++) result = result.Neighbor(East);
            return result;
        }

        public Unit Add(string definitionId, HexCoord position, bool unseen = false)
        {
            ValidationResult result = Roster.TryAdd(definitionId, position, out Unit unit);
            Assert.IsTrue(result.IsValid, result.ToString());
            if (unseen) Visibility.Hidden.Add(position);
            return unit;
        }

        public Unit AddComunero(HexCoord position) => Add(UnitIds.Comunero, position);

        /// <summary>Gasta todo el movimiento del comunero (3 casillas de valle llano al este).</summary>
        public void SpendAllMovement(Unit unit)
        {
            CommandResult result = Executor.Execute(new MoveCommand(unit.Id, EastOf(3)), 1);
            Assert.IsTrue(result.IsValid, result.ReasonKey);
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft);
        }
    }
}
