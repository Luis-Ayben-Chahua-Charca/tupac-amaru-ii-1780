using System;
using System.Collections.Generic;
using TupacAmaru.Domain.State;

namespace TupacAmaru.Domain.Turns
{
    /// <summary>
    /// El turno en 5 pasos (11_TDD §6.1, DA-40): un método público por paso, en orden fijo, que devuelve los hechos del paso. Los
    /// sub-pasos 1a–1h son <see cref="TurnStep"/>; cada uno publica <see cref="StepChanged"/> y luego ejecuta los
    /// <see cref="ITurnStepHandler"/> registrados para él. El paso 1a es el calendario (<see cref="MilestoneScheduler"/>). Un paso sin
    /// manejadores queda vacío. Llamar a un paso fuera de orden lanza una excepción: el orden se verifica con TC-TURN-01.
    /// <code>
    /// StartGame()          T0 · luego BeginTurn()      1a–1h · EnterPlayerPhase()  2
    /// EndPlayerTurn()      3 · RunRealistPhase()  4 · CheckEnding()  5  → siguiente turno, o fin del calendario
    /// </code>
    /// Al terminar <c>EndTurn</c> la partida queda terminada y se publica <see cref="CalendarEnded"/>; no hay turno siguiente
    /// (decisión 29-10). El paso 5 real (<c>EndingEvaluator</c>) llega en el S5. El pipeline solo devuelve hechos: no publica; lo hace Core.
    /// </summary>
    public sealed class TurnPipeline
    {
        private enum Stage
        {
            NotStarted,
            ReadyToBegin,
            BeginDone,
            PlayerPhase,
            PlayerTurnEnded,
            RealistDone,
            Finished
        }

        private static readonly TurnStep[] BeginSteps =
        {
            TurnStep.Milestones, TurnStep.Auras, TurnStep.Production, TurnStep.Work,
            TurnStep.Rations, TurnStep.Abandonment, TurnStep.Logistics, TurnStep.Refresh
        };

        private readonly Calendar _calendar;
        private readonly MilestoneScheduler _scheduler;
        private readonly Dictionary<TurnStep, List<ITurnStepHandler>> _handlers = new Dictionary<TurnStep, List<ITurnStepHandler>>();
        private Stage _stage = Stage.NotStarted;

        public TurnPipeline(Calendar calendar, CalendarState state)
        {
            _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            _scheduler = new MilestoneScheduler(calendar, state ?? throw new ArgumentNullException(nameof(state)));
        }

        /// <summary>Turno en curso (1 al empezar). Tras <see cref="StartGame"/> es 1; al terminar la partida se queda en el último.</summary>
        public int Turn { get; private set; }

        /// <summary>Último paso al que entró el turno; <see cref="TurnStep.None"/> antes de empezar.</summary>
        public TurnStep CurrentStep { get; private set; }

        /// <summary>La partida terminó: se acabó el calendario y no hay turno siguiente.</summary>
        public bool IsFinished => _stage == Stage.Finished;

        /// <summary>Verdadero mientras el jugador puede dar órdenes (paso 2).</summary>
        public bool IsPlayerPhase => _stage == Stage.PlayerPhase;

        /// <summary>Registra un sistema en su paso. Se ejecuta en el orden de registro, después de lo propio del paso.</summary>
        public void AddHandler(ITurnStepHandler handler)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            if (handler.Step == TurnStep.None)
                throw new ArgumentException("Un manejador necesita un paso del turno.", nameof(handler));

            if (!_handlers.TryGetValue(handler.Step, out List<ITurnStepHandler> list))
                _handlers.Add(handler.Step, list = new List<ITurnStepHandler>());
            list.Add(handler);
        }

        /// <summary>Prepara la partida: dispara el hito T0 (la intimación, solo texto) antes del paso 1a del T1 y deja listo el turno 1.</summary>
        public IReadOnlyList<DomainEvent> StartGame()
        {
            Require(Stage.NotStarted, nameof(StartGame));

            var events = new List<DomainEvent>();
            foreach (MilestoneFired fired in _scheduler.Fire(0)) events.Add(fired);

            Turn = 1;
            _stage = Stage.ReadyToBegin;
            return events;
        }

        /// <summary>Paso 1 (automático): <see cref="TurnStarted"/> y los sub-pasos 1a–1h, cada uno con su <see cref="StepChanged"/>.</summary>
        public IReadOnlyList<DomainEvent> BeginTurn()
        {
            Require(Stage.ReadyToBegin, nameof(BeginTurn));

            var events = new List<DomainEvent> { new TurnStarted(Turn, "Empieza un turno") };
            foreach (TurnStep step in BeginSteps)
            {
                Enter(step, events);
                if (step == TurnStep.Milestones)
                    foreach (MilestoneFired fired in _scheduler.Fire(Turn)) events.Add(fired);
                RunHandlers(step, events);
            }

            _stage = Stage.BeginDone;
            return events;
        }

        /// <summary>Paso 2: empieza la fase libre del jugador. Las órdenes se dan fuera del pipeline.</summary>
        public IReadOnlyList<DomainEvent> EnterPlayerPhase()
        {
            Require(Stage.BeginDone, nameof(EnterPlayerPhase));
            return Run(TurnStep.PlayerPhase, Stage.PlayerPhase);
        }

        /// <summary>Paso 3: termina el turno del jugador.</summary>
        public IReadOnlyList<DomainEvent> EndPlayerTurn()
        {
            Require(Stage.PlayerPhase, nameof(EndPlayerTurn));
            return Run(TurnStep.EndPlayerTurn, Stage.PlayerTurnEnded);
        }

        /// <summary>Paso 4: fase realista.</summary>
        public IReadOnlyList<DomainEvent> RunRealistPhase()
        {
            Require(Stage.PlayerTurnEnded, nameof(RunRealistPhase));
            return Run(TurnStep.RealistPhase, Stage.RealistDone);
        }

        /// <summary>
        /// Paso 5: chequeo de final. En el último turno del calendario publica <see cref="CalendarEnded"/> y la partida queda terminada;
        /// en cualquier otro pasa al turno siguiente (<c>Turn + 1</c>).
        /// </summary>
        public IReadOnlyList<DomainEvent> CheckEnding()
        {
            Require(Stage.RealistDone, nameof(CheckEnding));

            var events = new List<DomainEvent>();
            Enter(TurnStep.EndingCheck, events);
            RunHandlers(TurnStep.EndingCheck, events);

            if (Turn >= _calendar.EndTurn)
            {
                events.Add(new CalendarEnded(Turn, "Se acabó el calendario: no hay turno siguiente"));
                _stage = Stage.Finished;
            }
            else
            {
                Turn++;
                _stage = Stage.ReadyToBegin;
            }
            return events;
        }

        private IReadOnlyList<DomainEvent> Run(TurnStep step, Stage next)
        {
            var events = new List<DomainEvent>();
            Enter(step, events);
            RunHandlers(step, events);
            _stage = next;
            return events;
        }

        private void Enter(TurnStep step, List<DomainEvent> events)
        {
            CurrentStep = step;
            events.Add(new StepChanged(Turn, step, CauseOf(step)));
        }

        private void RunHandlers(TurnStep step, List<DomainEvent> events)
        {
            if (!_handlers.TryGetValue(step, out List<ITurnStepHandler> list)) return;
            foreach (ITurnStepHandler handler in list) handler.Run(Turn, events);
        }

        private void Require(Stage expected, string method)
        {
            if (_stage == expected) return;
            throw new InvalidOperationException(
                _stage == Stage.Finished
                    ? $"La partida terminó: no se puede llamar a {method}."
                    : $"{method} se llamó fuera de orden: el turno está en '{_stage}' y se esperaba '{expected}'.");
        }

        // Causa legible de cada paso, para el registro de eventos; el texto del jugador sale de los datos.
        private static string CauseOf(TurnStep step)
        {
            switch (step)
            {
                case TurnStep.Milestones: return "Se revisa el calendario";
                case TurnStep.Auras: return "Se reconstruyen las auras de los líderes";
                case TurnStep.Production: return "Avanza la producción";
                case TurnStep.Work: return "Avanzan el trabajo y las obras";
                case TurnStep.Rations: return "Se consumen las raciones";
                case TurnStep.Abandonment: return "Se aplica el abandono";
                case TurnStep.Logistics: return "Avanzan el establo, los encargos y los reclutados";
                case TurnStep.Refresh: return "Se restaura el movimiento y las banderas del turno";
                case TurnStep.PlayerPhase: return "Es el turno del jugador";
                case TurnStep.EndPlayerTurn: return "Termina el turno del jugador";
                case TurnStep.RealistPhase: return "Es el turno de los realistas";
                case TurnStep.EndingCheck: return "Se comprueba si la partida terminó";
                default: throw new ArgumentOutOfRangeException(nameof(step), "El turno no puede entrar al paso 'None'.");
            }
        }
    }
}
