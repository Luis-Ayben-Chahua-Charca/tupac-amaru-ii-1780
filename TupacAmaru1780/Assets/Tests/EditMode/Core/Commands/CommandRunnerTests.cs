using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Core.Commands;
using TupacAmaru.Core.Events;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>El Core publica los hechos que devuelve el Dominio al ejecutar una orden (11_TDD §3.3).</summary>
    public class CommandRunnerTests
    {
        private static readonly HexCoord Origin = new OffsetCoord(2, 4).ToHex();

        private sealed class Fixture
        {
            public readonly UnitRoster Roster = new UnitRoster(UnitTestCatalog.Build());
            public readonly EventBus Bus = new EventBus();
            public readonly List<UnitMoved> Moved = new List<UnitMoved>();
            public readonly CommandRunner Runner;
            public readonly Unit Unit;

            public Fixture()
            {
                var grid = new MapGrid(11, 9, TerrainIds.Valle);
                var planner = new MovePlanner(grid, TestConfigBuilder.NewMovementCost(), Roster);
                var executor = new CommandExecutor(Roster, new CommandValidator(Roster, planner));
                Runner = new CommandRunner(executor, Bus);
                Bus.Subscribe<UnitMoved>(Moved.Add);
                Roster.TryAdd(UnitIds.Comunero, Origin, out Unit);
            }
        }

        [Test]
        public void Run_MovimientoValido_PublicaUnitMovedEnElBus()
        {
            var f = new Fixture();
            HexCoord destination = Origin.Neighbor(0).Neighbor(0);

            CommandResult result = f.Runner.Run(new MoveCommand(f.Unit.Id, destination), 2);

            Assert.IsTrue(result.IsValid, result.ReasonKey);
            Assert.AreEqual(1, f.Moved.Count);
            Assert.AreEqual(f.Unit.Id, f.Moved[0].Unit);
            Assert.AreEqual(destination, f.Moved[0].To);
            Assert.AreEqual(2, f.Moved[0].Turn);
        }

        [Test]
        public void Run_MovimientoRechazado_NoPublicaNada()
        {
            var f = new Fixture();
            HexCoord tooFar = Origin.Neighbor(0).Neighbor(0).Neighbor(0).Neighbor(0);

            CommandResult result = f.Runner.Run(new MoveCommand(f.Unit.Id, tooFar), 0);

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(0, f.Moved.Count);
        }

        [Test]
        public void Constructor_SinEjecutorONiBus_LanzaExcepcion()
        {
            Assert.Throws<System.ArgumentNullException>(() => new CommandRunner(null, new EventBus()));
            Assert.Throws<System.ArgumentNullException>(() => new CommandRunner(null, null));
        }
    }
}
