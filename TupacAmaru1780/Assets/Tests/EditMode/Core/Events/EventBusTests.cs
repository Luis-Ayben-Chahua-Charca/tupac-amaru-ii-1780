using System;
using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Core.Events;
using TupacAmaru.Domain.State;

namespace TupacAmaru.Tests.EditMode
{
    public class EventBusTests
    {
        private sealed class TurnStartedEvent : DomainEvent
        {
            public TurnStartedEvent(int turn, string cause) : base(turn, cause) { }
        }

        private sealed class MilestoneFiredEvent : DomainEvent
        {
            public MilestoneFiredEvent(int turn, string cause) : base(turn, cause) { }
        }

        private static TurnStartedEvent NewTurnStarted(int turn = 1) => new TurnStartedEvent(turn, "inicio de turno");

        [Test]
        public void Publish_SinSuscriptores_NoFalla() // TC-BUS-01
        {
            var bus = new EventBus();
            Assert.DoesNotThrow(() => bus.Publish(NewTurnStarted()));
        }

        [Test]
        public void Publish_UnSuscriptor_RecibeElEvento() // TC-BUS-01
        {
            var bus = new EventBus();
            var received = new List<TurnStartedEvent>();
            bus.Subscribe<TurnStartedEvent>(received.Add);

            TurnStartedEvent sent = NewTurnStarted(3);
            bus.Publish(sent);

            Assert.AreEqual(1, received.Count);
            Assert.AreSame(sent, received[0]);
        }

        [Test]
        public void Publish_DosSuscriptoresDelMismoTipo_RecibenEnOrdenDeSuscripcion() // TC-BUS-01
        {
            var bus = new EventBus();
            var order = new List<string>();
            bus.Subscribe<TurnStartedEvent>(_ => order.Add("primero"));
            bus.Subscribe<TurnStartedEvent>(_ => order.Add("segundo"));

            bus.Publish(NewTurnStarted());

            CollectionAssert.AreEqual(new[] { "primero", "segundo" }, order);
        }

        [Test]
        public void Publish_SuscriptorDeOtroTipo_NoRecibeElEvento() // TC-BUS-01
        {
            var bus = new EventBus();
            int turnStarted = 0;
            int milestones = 0;
            bus.Subscribe<TurnStartedEvent>(_ => turnStarted++);
            bus.Subscribe<MilestoneFiredEvent>(_ => milestones++);

            bus.Publish(NewTurnStarted());

            Assert.AreEqual(1, turnStarted);
            Assert.AreEqual(0, milestones);
        }

        [Test]
        public void Publish_EventosEnSecuencia_SeEntreganEnElOrdenPublicado() // TC-BUS-01
        {
            var bus = new EventBus();
            var turns = new List<int>();
            bus.Subscribe<TurnStartedEvent>(e => turns.Add(e.Turn));

            bus.Publish(NewTurnStarted(1));
            bus.Publish(NewTurnStarted(2));
            bus.Publish(NewTurnStarted(3));

            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, turns);
        }

        [Test]
        public void Dispose_Suscripcion_YaNoRecibeEventos() // TC-BUS-02
        {
            var bus = new EventBus();
            int count = 0;
            IDisposable subscription = bus.Subscribe<TurnStartedEvent>(_ => count++);

            bus.Publish(NewTurnStarted());
            subscription.Dispose();
            bus.Publish(NewTurnStarted());

            Assert.AreEqual(1, count);
        }

        [Test]
        public void Dispose_DosVeces_NoFalla() // TC-BUS-02
        {
            var bus = new EventBus();
            IDisposable subscription = bus.Subscribe<TurnStartedEvent>(_ => { });
            subscription.Dispose();
            Assert.DoesNotThrow(() => subscription.Dispose());
        }

        [Test]
        public void Dispose_DuranteLaEntrega_NoSeSaltaAOtrosSuscriptores() // TC-BUS-02
        {
            var bus = new EventBus();
            var order = new List<string>();
            IDisposable self = null;
            self = bus.Subscribe<TurnStartedEvent>(_ =>
            {
                order.Add("a");
                self.Dispose(); // se da de baja a sí mismo en plena entrega
            });
            bus.Subscribe<TurnStartedEvent>(_ => order.Add("b"));
            bus.Subscribe<TurnStartedEvent>(_ => order.Add("c"));

            bus.Publish(NewTurnStarted());
            bus.Publish(NewTurnStarted());

            // La primera entrega completa llega a todos; la segunda ya no incluye a "a".
            CollectionAssert.AreEqual(new[] { "a", "b", "c", "b", "c" }, order);
        }

        [Test]
        public void Dispose_DeUnSuscriptorPosteriorDuranteLaEntrega_NoLoRecibe() // TC-BUS-02
        {
            var bus = new EventBus();
            var order = new List<string>();
            IDisposable victim = null;
            bus.Subscribe<TurnStartedEvent>(_ =>
            {
                order.Add("a");
                victim.Dispose();
            });
            victim = bus.Subscribe<TurnStartedEvent>(_ => order.Add("b"));
            bus.Subscribe<TurnStartedEvent>(_ => order.Add("c"));

            bus.Publish(NewTurnStarted());

            // "b" se dio de baja antes de su turno: no lo recibe; "c" sí.
            CollectionAssert.AreEqual(new[] { "a", "c" }, order);
        }

        [Test]
        public void Subscribe_DuranteLaEntrega_ElNuevoRecibeDesdeElSiguienteEvento() // TC-BUS-02
        {
            var bus = new EventBus();
            var order = new List<string>();
            bus.Subscribe<TurnStartedEvent>(_ =>
            {
                order.Add("a");
                bus.Subscribe<MilestoneFiredEvent>(__ => order.Add("nuevo"));
            });

            bus.Publish(NewTurnStarted());
            bus.Publish(new MilestoneFiredEvent(1, "hito"));

            CollectionAssert.AreEqual(new[] { "a", "nuevo" }, order);
        }

        [Test]
        public void Publish_DentroDeUnManejador_SeEntregaEnElActo() // reentrada
        {
            var bus = new EventBus();
            var order = new List<string>();
            bus.Subscribe<TurnStartedEvent>(_ =>
            {
                order.Add("turno-inicio");
                bus.Publish(new MilestoneFiredEvent(1, "hito"));
                order.Add("turno-fin");
            });
            bus.Subscribe<MilestoneFiredEvent>(_ => order.Add("hito"));

            bus.Publish(NewTurnStarted());

            CollectionAssert.AreEqual(new[] { "turno-inicio", "hito", "turno-fin" }, order);
        }

        [Test]
        public void Publish_ManejadorLanzaExcepcion_SePropagaAlQuePublica()
        {
            var bus = new EventBus();
            bus.Subscribe<TurnStartedEvent>(_ => throw new InvalidOperationException("falla del manejador"));

            Assert.Throws<InvalidOperationException>(() => bus.Publish(NewTurnStarted()));
        }

        [Test]
        public void LogSink_Activo_RegistraUnaEntradaPorEvento() // TC-BUS-03
        {
            var log = new List<EventLogEntry>();
            var bus = new EventBus(log.Add);
            bus.Subscribe<TurnStartedEvent>(_ => { });

            bus.Publish(new TurnStartedEvent(5, "empieza el turno"));
            bus.Publish(new MilestoneFiredEvent(20, "llegan las cartas"));

            Assert.AreEqual(2, log.Count);
            Assert.AreEqual(5, log[0].Turn);
            Assert.AreEqual(nameof(TurnStartedEvent), log[0].EventName);
            Assert.AreEqual("empieza el turno", log[0].Cause);
            Assert.AreEqual(20, log[1].Turn);
            Assert.AreEqual(nameof(MilestoneFiredEvent), log[1].EventName);
        }

        [Test]
        public void LogSink_SinSumidero_NoRegistraNada() // TC-BUS-03
        {
            var bus = new EventBus();
            var received = 0;
            bus.Subscribe<TurnStartedEvent>(_ => received++);

            Assert.IsNull(bus.LogSink);
            Assert.DoesNotThrow(() => bus.Publish(NewTurnStarted()));
            Assert.AreEqual(1, received);
        }

        [Test]
        public void LogSink_AsignarYQuitar_ActivaYDesactivaElLog() // TC-BUS-03
        {
            var log = new List<EventLogEntry>();
            var bus = new EventBus();

            bus.Publish(NewTurnStarted());
            bus.LogSink = log.Add;
            bus.Publish(NewTurnStarted());
            bus.LogSink = null;
            bus.Publish(NewTurnStarted());

            Assert.AreEqual(1, log.Count);
        }

        [Test]
        public void LogSink_SeRegistraAntesDeEntregarElEvento() // TC-BUS-03
        {
            var steps = new List<string>();
            var bus = new EventBus(_ => steps.Add("log"));
            bus.Subscribe<TurnStartedEvent>(_ => steps.Add("manejador"));

            bus.Publish(NewTurnStarted());

            CollectionAssert.AreEqual(new[] { "log", "manejador" }, steps);
        }

        [Test]
        public void Subscribe_ManejadorNulo_LanzaExcepcion()
        {
            var bus = new EventBus();
            Assert.Throws<ArgumentNullException>(() => bus.Subscribe<TurnStartedEvent>(null));
        }

        [Test]
        public void Publish_EventoNulo_LanzaExcepcion()
        {
            var bus = new EventBus();
            Assert.Throws<ArgumentNullException>(() => bus.Publish(null));
        }
    }
}
