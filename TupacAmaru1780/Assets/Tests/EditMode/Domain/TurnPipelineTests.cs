using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// El turno en 5 pasos (US-08; 11_TDD §6.1): TC-TURN-01 (secuencia exacta), TC-TURN-02 (sin final: Turn + 1 y movimiento
    /// restaurado en 1h), TC-TURN-08 (cada paso publica sus hechos con su causa) y el fin del calendario (decisión 29-10, sin T61).
    /// </summary>
    public class TurnPipelineTests
    {
        private static readonly string[] AllSteps =
        {
            "1a", "1b", "1c", "1d", "1e", "1f", "1g", "1h", "2", "3", "4", "5"
        };

        private static TurnPipeline NewPipeline(int turnsPerPhase = 20) =>
            new TurnPipeline(TestCalendarBuilder.Calendar(turnsPerPhase), new CalendarState());

        // Un turno completo, paso a paso, y todos sus hechos en orden.
        private static List<DomainEvent> PlayTurn(TurnPipeline pipeline)
        {
            var events = new List<DomainEvent>();
            events.AddRange(pipeline.BeginTurn());
            events.AddRange(pipeline.EnterPlayerPhase());
            events.AddRange(pipeline.EndPlayerTurn());
            events.AddRange(pipeline.RunRealistPhase());
            events.AddRange(pipeline.CheckEnding());
            return events;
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

        private sealed class Recorder : ITurnStepHandler
        {
            private readonly List<string> _log;

            public Recorder(TurnStep step, List<string> log)
            {
                Step = step;
                _log = log;
            }

            public TurnStep Step { get; }

            public void Run(int turn, List<DomainEvent> output) => _log.Add(Label(Step));
        }

        private sealed class Emitter : ITurnStepHandler
        {
            public Emitter(TurnStep step) => Step = step;

            public TurnStep Step { get; }

            public void Run(int turn, List<DomainEvent> output) => output.Add(new CalendarEnded(turn, "hecho de prueba de un sistema"));
        }

        // ---------- TC-TURN-01: secuencia exacta ----------

        [Test]
        public void Turno_RegistroDePasos_SecuenciaExactaDeLosDoce() // TC-TURN-01
        {
            TurnPipeline pipeline = NewPipeline();
            var log = new List<string>();
            foreach (TurnStep step in Enum.GetValues(typeof(TurnStep)))
                if (step != TurnStep.None) pipeline.AddHandler(new Recorder(step, log));

            pipeline.StartGame();
            PlayTurn(pipeline);

            CollectionAssert.AreEqual(AllSteps, log);
        }

        [Test]
        public void Turno_LosStepChanged_VanEnElOrdenFijo() // TC-TURN-01 y TC-TURN-08
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();

            List<DomainEvent> events = PlayTurn(pipeline);

            string[] steps = events.OfType<StepChanged>().Select(e => Label(e.Step)).ToArray();
            CollectionAssert.AreEqual(AllSteps, steps);
        }

        [Test]
        public void BeginTurn_EmpiezaConTurnStartedAntesDelPrimerPaso()
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();

            IReadOnlyList<DomainEvent> events = pipeline.BeginTurn();

            Assert.IsInstanceOf<TurnStarted>(events[0]);
            Assert.AreEqual(1, events[0].Turn);
            Assert.IsInstanceOf<StepChanged>(events[1]);
        }

        [Test]
        public void Turno_TodoHechoTrasStepChanged_LlevaElTurnoYUnaCausa() // TC-TURN-08
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();

            foreach (DomainEvent e in PlayTurn(pipeline))
            {
                Assert.AreEqual(1, e.Turn);
                Assert.IsNotEmpty(e.Cause);
            }
        }

        [Test]
        public void StepChanged_LlevaElPasoAlQueEntra() // TC-TURN-08
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();
            pipeline.BeginTurn();

            IReadOnlyList<DomainEvent> events = pipeline.EnterPlayerPhase();

            Assert.AreEqual(TurnStep.PlayerPhase, events.OfType<StepChanged>().Single().Step);
            Assert.AreEqual(TurnStep.PlayerPhase, pipeline.CurrentStep);
        }

        // ---------- hitos en el paso 1a y T0 en StartGame ----------

        [Test]
        public void StartGame_DisparaElHitoDelTurnoCeroAntesDelPasoUnoA() // decisión 29-10 (P3)
        {
            TurnPipeline pipeline = NewPipeline();

            IReadOnlyList<DomainEvent> events = pipeline.StartGame();

            MilestoneFired fired = events.OfType<MilestoneFired>().Single();
            Assert.AreEqual(TestCalendarBuilder.Intimation, fired.MilestoneId);
            Assert.AreEqual(0, fired.Turn);
            Assert.AreEqual(1, pipeline.Turn, "el primer turno es T1");
            Assert.IsEmpty(events.OfType<StepChanged>());
        }

        [Test]
        public void BeginTurn_ElHitoSePublicaEnElPasoUnoA_EntreSuStepChangedYElSiguiente()
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();
            for (int turn = 1; turn < 16; turn++) PlayTurn(pipeline);

            IReadOnlyList<DomainEvent> events = pipeline.BeginTurn(); // T16: aviso de las cartas

            int milestones = events.ToList().FindIndex(e => e is StepChanged s && s.Step == TurnStep.Milestones);
            int auras = events.ToList().FindIndex(e => e is StepChanged s && s.Step == TurnStep.Auras);
            int warning = events.ToList().FindIndex(e => e is MilestoneFired);
            Assert.Less(milestones, warning);
            Assert.Less(warning, auras);
            Assert.IsTrue(((MilestoneFired)events[warning]).IsWarning);
        }

        // ---------- TC-TURN-02: sin final, Turn + 1 y 1h restaura el movimiento ----------

        [Test]
        public void CheckEnding_SinFinal_PasaAlTurnoSiguiente() // TC-TURN-02
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();

            PlayTurn(pipeline);

            Assert.AreEqual(2, pipeline.Turn);
            Assert.IsFalse(pipeline.IsFinished);
        }

        [Test]
        public void BeginTurn_ElMovimientoSeRestauraEn1h() // TC-TURN-02
        {
            var grid = new MapGrid(11, 9, TerrainIds.Valle);
            var roster = new UnitRoster(UnitTestCatalog.Build());
            var origin = new OffsetCoord(2, 4).ToHex();
            roster.TryAdd(UnitIds.Comunero, origin, out Unit unit);
            var planner = new MovePlanner(grid, TestConfigBuilder.NewMovementCost(), roster);
            var executor = new CommandExecutor(roster, new CommandValidator(roster, planner));

            TurnPipeline pipeline = NewPipeline();
            pipeline.AddHandler(new UnitRefreshHandler(roster));
            pipeline.StartGame();
            pipeline.BeginTurn();
            pipeline.EnterPlayerPhase();
            Assert.IsTrue(executor.Execute(new MoveCommand(unit.Id, origin.Neighbor(0).Neighbor(0).Neighbor(0)), 1).IsValid);
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft);
            Assert.IsTrue(unit.HasOrders);

            pipeline.EndPlayerTurn();
            pipeline.RunRealistPhase();
            pipeline.CheckEnding();
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft, "aún no empezó el turno siguiente");
            pipeline.BeginTurn();

            Assert.AreEqual(Fixed4.FromUnits(3), unit.MovementLeft);
            Assert.IsFalse(unit.HasOrders);
        }

        // ---------- manejadores ----------

        [Test]
        public void Manejador_SusHechosSalenDespuesDelStepChangedDeSuPaso() // TC-TURN-08
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.AddHandler(new Emitter(TurnStep.Production));
            pipeline.StartGame();

            List<DomainEvent> events = pipeline.BeginTurn().ToList();

            int production = events.FindIndex(e => e is StepChanged s && s.Step == TurnStep.Production);
            int work = events.FindIndex(e => e is StepChanged s && s.Step == TurnStep.Work);
            int own = events.FindIndex(e => e is CalendarEnded);
            Assert.Less(production, own);
            Assert.Less(own, work);
        }

        [Test]
        public void Manejadores_DelMismoPaso_CorrenEnElOrdenDeRegistro()
        {
            TurnPipeline pipeline = NewPipeline();
            var log = new List<string>();
            pipeline.AddHandler(new Recorder(TurnStep.Rations, log));
            pipeline.AddHandler(new Emitter(TurnStep.Rations));
            pipeline.AddHandler(new Recorder(TurnStep.Rations, log));
            pipeline.StartGame();

            pipeline.BeginTurn();

            Assert.AreEqual(2, log.Count);
        }

        [Test]
        public void AddHandler_PasoNone_Lanza()
        {
            Assert.Throws<ArgumentException>(() => NewPipeline().AddHandler(new Emitter(TurnStep.None)));
        }

        [Test]
        public void AddHandler_Nulo_Lanza()
        {
            Assert.Throws<ArgumentNullException>(() => NewPipeline().AddHandler(null));
        }

        // ---------- orden fijo: fuera de orden lanza ----------

        [Test]
        public void BeginTurn_SinStartGame_Lanza()
        {
            Assert.Throws<InvalidOperationException>(() => NewPipeline().BeginTurn());
        }

        [Test]
        public void StartGame_DosVeces_Lanza()
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();

            Assert.Throws<InvalidOperationException>(() => pipeline.StartGame());
        }

        [Test]
        public void BeginTurn_DosVecesSeguidas_Lanza()
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();
            pipeline.BeginTurn();

            Assert.Throws<InvalidOperationException>(() => pipeline.BeginTurn());
        }

        [Test]
        public void EnterPlayerPhase_SinBeginTurn_Lanza()
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();

            Assert.Throws<InvalidOperationException>(() => pipeline.EnterPlayerPhase());
        }

        [Test]
        public void EndPlayerTurn_SinFaseDelJugador_Lanza()
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();
            pipeline.BeginTurn();

            Assert.Throws<InvalidOperationException>(() => pipeline.EndPlayerTurn());
        }

        [Test]
        public void CheckEnding_SaltandoLaFaseRealista_Lanza()
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();
            pipeline.BeginTurn();
            pipeline.EnterPlayerPhase();
            pipeline.EndPlayerTurn();

            Assert.Throws<InvalidOperationException>(() => pipeline.CheckEnding());
        }

        [Test]
        public void IsPlayerPhase_SoloEnElPasoDos()
        {
            TurnPipeline pipeline = NewPipeline();
            Assert.IsFalse(pipeline.IsPlayerPhase);
            pipeline.StartGame();
            pipeline.BeginTurn();
            Assert.IsFalse(pipeline.IsPlayerPhase);

            pipeline.EnterPlayerPhase();
            Assert.IsTrue(pipeline.IsPlayerPhase);

            pipeline.EndPlayerTurn();
            Assert.IsFalse(pipeline.IsPlayerPhase);
        }

        // ---------- fin del calendario (decisión 29-10) ----------

        [TestCase(20, 60)]
        [TestCase(15, 45)]
        public void CheckEnding_EnElUltimoTurno_PublicaCalendarEndedYNoHayTurnoSiguiente(int turnsPerPhase, int endTurn)
        {
            TurnPipeline pipeline = NewPipeline(turnsPerPhase);
            pipeline.StartGame();
            List<DomainEvent> last = null;
            for (int turn = 1; turn <= endTurn; turn++) last = PlayTurn(pipeline);

            Assert.IsTrue(pipeline.IsFinished);
            Assert.AreEqual(endTurn, pipeline.Turn, "no hay T61: el turno se queda en el último");
            CalendarEnded ended = last.OfType<CalendarEnded>().Single();
            Assert.AreEqual(endTurn, ended.Turn);
            Assert.AreEqual(TurnStep.EndingCheck, ended.Step);
        }

        [Test]
        public void TrasElFinDelCalendario_NoSePuedeSeguir()
        {
            TurnPipeline pipeline = NewPipeline(15);
            pipeline.StartGame();
            for (int turn = 1; turn <= 45; turn++) PlayTurn(pipeline);

            Assert.Throws<InvalidOperationException>(() => pipeline.BeginTurn());
            Assert.Throws<InvalidOperationException>(() => pipeline.StartGame());
        }

        [Test]
        public void CalendarEnded_NoSePublicaAntesDelUltimoTurno()
        {
            TurnPipeline pipeline = NewPipeline();
            pipeline.StartGame();

            List<DomainEvent> events = new List<DomainEvent>();
            for (int turn = 1; turn < 60; turn++) events.AddRange(PlayTurn(pipeline));

            Assert.IsEmpty(events.OfType<CalendarEnded>());
        }

        // ---------- partida completa ----------

        [Test]
        public void PartidaCompleta_DoceStepChangedPorTurnoYCadaHitoUnaVez() // TC-TURN-01, TC-TURN-07 (I4)
        {
            TurnPipeline pipeline = NewPipeline();
            var events = new List<DomainEvent>(pipeline.StartGame());
            for (int turn = 1; turn <= 60; turn++) events.AddRange(PlayTurn(pipeline));

            Assert.AreEqual(60 * 12, events.OfType<StepChanged>().Count());
            Assert.AreEqual(60, events.OfType<TurnStarted>().Count());
            Assert.AreEqual(5, events.OfType<MilestoneFired>().Count(e => !e.IsWarning));
            Assert.AreEqual(2, events.OfType<MilestoneFired>().Count(e => e.IsWarning));
        }
    }
}
