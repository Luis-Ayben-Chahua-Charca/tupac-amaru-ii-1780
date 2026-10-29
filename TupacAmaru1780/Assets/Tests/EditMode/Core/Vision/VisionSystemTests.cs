using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Core.Commands;
using TupacAmaru.Core.Events;
using TupacAmaru.Core.Vision;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// El Core mantiene la niebla y la anuncia (US-06; decisión 26-10): publica <c>VisibilityChanged</c> por bando y por
    /// recálculo, solo si cambió algo, y la visión real hace que un enemigo no visto provoque la parada por emboscada (TC-CMD-07).
    /// </summary>
    public class VisionSystemTests
    {
        private static readonly HexCoord Origin = new OffsetCoord(2, 4).ToHex();
        private const int East = 0;

        private sealed class Fixture
        {
            public readonly MapGrid Grid = new MapGrid(15, 9, TerrainIds.Valle);
            public readonly UnitRoster Roster = new UnitRoster(UnitTestCatalog.Build());
            public readonly EventBus Bus = new EventBus();
            public readonly List<VisibilityChanged> Changes = new List<VisibilityChanged>();
            public readonly FactionVision Vision;
            public readonly VisionSystem System;
            public readonly CommandRunner Runner;

            public Fixture()
            {
                Vision = new FactionVision(Grid, new VisionRules(TestConfigBuilder.Reliefs()), Roster);
                System = new VisionSystem(Vision, Roster, Bus);
                var planner = new MovePlanner(Grid, TestConfigBuilder.NewMovementCost(), Roster, Vision);
                Runner = new CommandRunner(new CommandExecutor(Roster, new CommandValidator(Roster, planner)), Bus);
                Bus.Subscribe<VisibilityChanged>(Changes.Add);
            }

            public Unit Add(string definitionId, HexCoord position)
            {
                ValidationResult result = Roster.TryAdd(definitionId, position, out Unit unit);
                Assert.IsTrue(result.IsValid, result.ToString());
                return unit;
            }
        }

        private static HexCoord EastOf(int steps)
        {
            HexCoord result = Origin;
            for (int i = 0; i < steps; i++) result = result.Neighbor(East);
            return result;
        }

        [Test]
        public void Start_PublicaLaNieblaInicialDeCadaUnidadConSuBando()
        {
            var f = new Fixture();
            f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.Lookout, EastOf(10));

            f.System.Start(0);

            Assert.AreEqual(2, f.Changes.Count);
            Assert.AreEqual(Faction.Rebel, f.Changes[0].Faction);
            Assert.AreEqual(19, f.Changes[0].Changed.Count);
            Assert.AreEqual(Faction.Realist, f.Changes[1].Faction);
        }

        [Test]
        public void Mover_PublicaUnaVezElBandoDelQueSeMovioConLasCasillasCambiadas()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.Lookout, EastOf(10));
            f.System.Start(0);
            f.Changes.Clear();

            f.Runner.Run(new MoveCommand(unit.Id, EastOf(2)), 3);

            Assert.AreEqual(1, f.Changes.Count);
            VisibilityChanged changed = f.Changes[0];
            Assert.AreEqual(Faction.Rebel, changed.Faction);
            Assert.AreEqual(3, changed.Turn);
            Assert.IsTrue(changed.Changed.Contains(EastOf(4)), "pasó de no explorado a visible");
            Assert.IsFalse(changed.Changed.Contains(EastOf(1)), "se veía antes y se ve después");
            Assert.AreEqual(VisibilityState.Visible, f.Vision.MapOf(Faction.Rebel).StateOf(EastOf(4)));
        }

        [Test]
        public void Recalculate_SinCambiosEnLaNiebla_NoPublicaNada()
        {
            var f = new Fixture();
            f.Add(UnitIds.Comunero, Origin);
            f.System.Start(0);
            f.Changes.Clear();

            f.System.Recalculate(Faction.Rebel, 1);

            Assert.AreEqual(0, f.Changes.Count);
        }

        [Test]
        public void Emboscada_ConLaVisionReal_ElEnemigoNoVistoDetieneALaUnidadYQuedaALaVista() // TC-CMD-07
        {
            var f = new Fixture();
            Unit rebel = f.Add(UnitIds.Comunero, Origin);
            Unit realist = f.Add(UnitIds.LineSoldier, EastOf(3));
            f.System.Start(0);
            Assert.IsFalse(f.Vision.IsVisibleTo(Faction.Rebel, realist.Position), "visión 2: no lo ve a tres casillas");

            CommandResult result = f.Runner.Run(new MoveCommand(rebel.Id, EastOf(3)), 1);

            Assert.IsTrue(result.IsValid, result.ReasonKey);
            Assert.IsTrue(((UnitMoved)result.Events.Single()).StoppedByAmbush);
            Assert.AreEqual(EastOf(2), rebel.Position);
            Assert.IsTrue(f.Vision.IsVisibleTo(Faction.Rebel, realist.Position), "ahora lo tiene al lado");
        }

        [Test]
        public void Dispose_DejaDeEscucharLosMovimientos()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.System.Start(0);
            f.Changes.Clear();

            f.System.Dispose();
            f.Runner.Run(new MoveCommand(unit.Id, EastOf(2)), 1);

            Assert.AreEqual(0, f.Changes.Count);
        }

        [Test]
        public void VisibilityChanged_SinCasillas_Lanza()
        {
            Assert.Throws<System.ArgumentException>(() =>
                new VisibilityChanged(0, "causa", Faction.Rebel, new HexCoord[0]));
        }
    }
}
