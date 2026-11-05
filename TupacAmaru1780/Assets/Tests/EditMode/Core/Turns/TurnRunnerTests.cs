using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Core.Commands;
using TupacAmaru.Core.Events;
using TupacAmaru.Core.Turns;
using TupacAmaru.Core.Vision;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// El Core corre el turno paso a paso y publica cada hecho en el bus (US-08; 11_TDD §3.3 y §6.1): TC-TURN-02 (Turn + 1 y
    /// movimiento restaurado), TC-TURN-03 (cuántas unidades sin órdenes), TC-TURN-08 (los hechos salen en orden), el paso 1h de la visión
    /// y el fin del calendario sin T61 (decisión 29-10).
    /// </summary>
    public class TurnRunnerTests
    {
        private static readonly HexCoord Origin = new OffsetCoord(2, 4).ToHex();
        private static readonly HexCoord Far = new OffsetCoord(12, 4).ToHex();

        private sealed class Fixture
        {
            public readonly MapGrid Grid = new MapGrid(15, 9, TerrainIds.Valle);
            public readonly UnitRoster Roster = new UnitRoster(UnitTestCatalog.Build());
            public readonly EventBus Bus = new EventBus();
            public readonly List<DomainEvent> Events = new List<DomainEvent>();
            public readonly FactionVision Vision;
            public readonly VisionSystem VisionSystem;
            public readonly TurnRunner Runner;
            public readonly CommandRunner Commands;
            public readonly Unit Rebel;

            public Fixture(int turnsPerPhase = 20)
            {
                Roster.TryAdd(UnitIds.Comunero, Origin, out Rebel);
                Roster.TryAdd(UnitIds.Lookout, Far, out Unit _);

                Vision = new FactionVision(Grid, new VisionRules(TestConfigBuilder.Reliefs()), Roster);
                VisionSystem = new VisionSystem(Vision, Roster, Bus);
                VisionSystem.Start(0);

                var pipeline = new TurnPipeline(TestCalendarBuilder.Calendar(turnsPerPhase), new CalendarState());
                pipeline.AddHandler(new UnitRefreshHandler(Roster));
                pipeline.AddHandler(new VisionRefreshHandler(VisionSystem));
                Runner = new TurnRunner(pipeline, Roster, Bus);

                var planner = new MovePlanner(Grid, TestConfigBuilder.NewMovementCost(), Roster, Vision);
                Commands = new CommandRunner(new CommandExecutor(Roster, new CommandValidator(Roster, planner)), Bus);

                Bus.Subscribe<TurnStarted>(Events.Add);
                Bus.Subscribe<StepChanged>(Events.Add);
                Bus.Subscribe<MilestoneFired>(Events.Add);
                Bus.Subscribe<CalendarEnded>(Events.Add);
                Bus.Subscribe<VisibilityChanged>(Events.Add);
            }

            public string[] Steps() => Events.OfType<StepChanged>().Select(e => Label(e.Step)).ToArray();

            public int IndexOfStep(TurnStep step, int turn) =>
                Events.FindIndex(e => e is StepChanged s && s.Step == step && s.Turn == turn);
        }

        private static string Label(TurnStep step)
        {
            switch (step)
            {
                case TurnStep.Milestones: return "1a";
                case TurnStep.Auras: return "1b";
                case TurnStep.Production: return "1c";
                case TurnStep.Work: return "1d";
                case TurnStep.Rations: return "1e";
                case TurnStep.Abandonment: return "1f";
                case TurnStep.Logistics: return "1g";
                case TurnStep.Refresh: return "1h";
                case TurnStep.PlayerPhase: return "2";
                case TurnStep.EndPlayerTurn: return "3";
                case TurnStep.RealistPhase: return "4";
                case TurnStep.EndingCheck: return "5";
                default: return "?";
            }
        }

        private static HexCoord EastOf(int steps)
        {
            HexCoord result = Origin;
            for (int i = 0; i < steps; i++) result = result.Neighbor(0);
            return result;
        }

        // ---------- empezar la partida ----------

        [Test]
        public void StartGame_PublicaElHitoT0ElTurnoUnoYLaFaseDelJugador() // TC-TURN-08
        {
            var f = new Fixture();
            f.Events.Clear();

            f.Runner.StartGame();

            string[] names = f.Events.Where(e => !(e is VisibilityChanged)).Select(e => e.GetType().Name).ToArray();
            Assert.AreEqual("MilestoneFired", names[0]);
            Assert.AreEqual("TurnStarted", names[1]);
            CollectionAssert.AreEqual(new[] { "1a", "1b", "1c", "1d", "1e", "1f", "1g", "1h", "2" }, f.Steps());
            Assert.AreEqual(0, ((MilestoneFired)f.Events[0]).Turn, "el T0 va antes del paso 1a del T1");
            Assert.AreEqual(1, f.Runner.Turn);
            Assert.IsTrue(f.Runner.CanEndTurn);
        }

        // ---------- terminar el turno ----------

        [Test]
        public void EndTurn_PublicaLosPasosTresCuatroCincoYElInicioDelSiguiente() // TC-TURN-02 y TC-TURN-08
        {
            var f = new Fixture();
            f.Runner.StartGame();
            f.Events.Clear();

            f.Runner.EndTurn();

            CollectionAssert.AreEqual(
                new[] { "3", "4", "5", "1a", "1b", "1c", "1d", "1e", "1f", "1g", "1h", "2" }, f.Steps());
            Assert.AreEqual(2, f.Runner.Turn);
            Assert.IsTrue(f.Runner.CanEndTurn);
        }

        [Test]
        public void EndTurn_LosPasosDelTurnoQueTerminaLlevanSuTurnoYLosDelSiguienteElSuyo()
        {
            var f = new Fixture();
            f.Runner.StartGame();
            f.Events.Clear();

            f.Runner.EndTurn();

            Assert.AreEqual(1, f.Events.OfType<StepChanged>().First(e => e.Step == TurnStep.EndingCheck).Turn);
            Assert.AreEqual(2, f.Events.OfType<TurnStarted>().Single().Turn);
        }

        [Test]
        public void EndTurn_RestauraElMovimientoYLasOrdenes() // TC-TURN-02
        {
            var f = new Fixture();
            f.Runner.StartGame();
            Assert.IsTrue(f.Commands.Run(new MoveCommand(f.Rebel.Id, EastOf(3)), f.Runner.Turn).IsValid);
            Assert.AreEqual(Fixed4.Zero, f.Rebel.MovementLeft);
            Assert.IsTrue(f.Rebel.HasOrders);

            f.Runner.EndTurn();

            Assert.AreEqual(Fixed4.FromUnits(3), f.Rebel.MovementLeft);
            Assert.IsFalse(f.Rebel.HasOrders);
        }

        [Test]
        public void EndTurn_LaVisionSeRehaceEnElPasoUnoH_DentroDeSuPaso()
        {
            var f = new Fixture();
            f.Runner.StartGame();
            Assert.IsTrue(f.Roster.TryMove(f.Rebel.Id, EastOf(4)).IsValid); // cambia de casilla sin pasar por UnitMoved
            f.Events.Clear();

            f.Runner.EndTurn();

            int refresh = f.IndexOfStep(TurnStep.Refresh, 2);
            int player = f.IndexOfStep(TurnStep.PlayerPhase, 2);
            int vision = f.Events.FindIndex(e => e is VisibilityChanged v && v.Faction == Faction.Rebel);
            Assert.Greater(vision, refresh, "después de entrar a 1h");
            Assert.Less(vision, player, "antes de la fase del jugador");
            Assert.IsTrue(f.Vision.IsVisibleTo(Faction.Rebel, EastOf(6)));
        }

        [Test]
        public void EndTurn_SinCambiosEnLaNiebla_NoPublicaVisibilityChanged()
        {
            var f = new Fixture();
            f.Runner.StartGame();
            f.Events.Clear();

            f.Runner.EndTurn();

            Assert.IsEmpty(f.Events.OfType<VisibilityChanged>());
        }

        // ---------- TC-TURN-03: el aviso de unidades sin órdenes ----------

        [Test]
        public void UnitsWithoutOrders_CuentaLasDelBandoQueAunNoTienenOrdenes() // TC-TURN-03
        {
            var f = new Fixture();
            f.Roster.TryAdd(UnitIds.Comunero, EastOf(1), out Unit second);
            f.Runner.StartGame();
            Assert.AreEqual(2, f.Runner.UnitsWithoutOrders(Faction.Rebel));

            f.Commands.Run(new MoveCommand(f.Rebel.Id, EastOf(2)), f.Runner.Turn);

            Assert.AreEqual(1, f.Runner.UnitsWithoutOrders(Faction.Rebel));
            Assert.IsFalse(second.HasOrders);
        }

        [Test]
        public void UnitsWithoutOrders_NoCuentaLasDelOtroBando()
        {
            var f = new Fixture();

            Assert.AreEqual(1, f.Runner.UnitsWithoutOrders(Faction.Realist));
        }

        [Test]
        public void UnitsWithoutOrders_TrasTerminarElTurno_VuelvenAContarse()
        {
            var f = new Fixture();
            f.Runner.StartGame();
            f.Commands.Run(new MoveCommand(f.Rebel.Id, EastOf(2)), f.Runner.Turn);
            Assert.AreEqual(0, f.Runner.UnitsWithoutOrders(Faction.Rebel));

            f.Runner.EndTurn();

            Assert.AreEqual(1, f.Runner.UnitsWithoutOrders(Faction.Rebel));
        }

        [Test]
        public void EndTurn_ConUnidadesSinOrdenes_SePuedeConfirmarIgual() // TC-TURN-03
        {
            var f = new Fixture();
            f.Runner.StartGame();
            Assert.Greater(f.Runner.UnitsWithoutOrders(Faction.Rebel), 0);

            Assert.DoesNotThrow(() => f.Runner.EndTurn());
            Assert.AreEqual(2, f.Runner.Turn);
        }

        // ---------- fin del calendario ----------

        [Test]
        public void EndTurn_EnElUltimoTurno_PublicaCalendarEndedUnaVezYNoHayTurnoSesentaYUno()
        {
            var f = new Fixture();
            f.Runner.StartGame();

            for (int turn = 1; turn <= 60; turn++) f.Runner.EndTurn();

            Assert.IsTrue(f.Runner.IsFinished);
            Assert.IsFalse(f.Runner.CanEndTurn);
            Assert.AreEqual(60, f.Runner.Turn);
            Assert.AreEqual(1, f.Events.OfType<CalendarEnded>().Count());
            Assert.AreEqual(60, f.Events.OfType<TurnStarted>().Max(e => e.Turn));
        }

        [Test]
        public void EndTurn_TrasElFinDelCalendario_Lanza()
        {
            var f = new Fixture(15);
            f.Runner.StartGame();
            for (int turn = 1; turn <= 45; turn++) f.Runner.EndTurn();

            Assert.Throws<InvalidOperationException>(() => f.Runner.EndTurn());
        }

        [Test]
        public void EndTurn_SinHaberEmpezado_Lanza()
        {
            var f = new Fixture();

            Assert.IsFalse(f.Runner.CanEndTurn);
            Assert.Throws<InvalidOperationException>(() => f.Runner.EndTurn());
        }

        [Test]
        public void PartidaCompleta_CadaHitoYCadaAvisoSePublicanUnaSolaVez() // I4
        {
            var f = new Fixture();
            f.Runner.StartGame();
            for (int turn = 1; turn <= 60; turn++) f.Runner.EndTurn();

            Assert.AreEqual(5, f.Events.OfType<MilestoneFired>().Count(e => !e.IsWarning));
            Assert.AreEqual(2, f.Events.OfType<MilestoneFired>().Count(e => e.IsWarning));
        }

        [Test]
        public void TurnRunner_ArgumentosNulos_Lanzan()
        {
            var f = new Fixture();
            var pipeline = new TurnPipeline(TestCalendarBuilder.Calendar(20), new CalendarState());

            Assert.Throws<ArgumentNullException>(() => new TurnRunner(null, f.Roster, f.Bus));
            Assert.Throws<ArgumentNullException>(() => new TurnRunner(pipeline, null, f.Bus));
            Assert.Throws<ArgumentNullException>(() => new TurnRunner(pipeline, f.Roster, null));
        }
    }
}
