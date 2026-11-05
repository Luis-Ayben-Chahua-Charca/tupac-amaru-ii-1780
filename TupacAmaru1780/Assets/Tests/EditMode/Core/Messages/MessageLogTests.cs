using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Core.Events;
using TupacAmaru.Core.Messages;
using TupacAmaru.Core.Turns;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Registro de mensajes de Z5a (US-11; 11_TDD §6.23; 13_Wireframes §3): TC-HUD-03. Guarda cada aviso e hito del más reciente al más
    /// antiguo, con su clase y los no leídos. Sin tope en el MVP.
    /// </summary>
    public class MessageLogTests
    {
        private static MilestoneFired Fired(int turn, string key, bool warning = false, int milestoneTurn = 20) =>
            new MilestoneFired(turn, "causa", "h_x", warning, milestoneTurn, key);

        // ---------- TC-HUD-03 ----------

        [Test]
        public void Hito_SeGuardaConSuTurnoSuClaveYLaClaseMilestone() // TC-HUD-03
        {
            var bus = new EventBus();
            var log = new MessageLog(bus);

            bus.Publish(Fired(20, "E-01", milestoneTurn: 20));

            NarrativeMessage message = log.Messages.Single();
            Assert.AreEqual(20, message.Turn);
            Assert.AreEqual("E-01", message.TextKey);
            Assert.AreEqual(MessageKind.Milestone, message.Kind);
            Assert.IsEmpty(message.Args);
        }

        [Test]
        public void Aviso_SeGuardaConLaClaseWarning() // TC-HUD-03
        {
            var bus = new EventBus();
            var log = new MessageLog(bus);

            bus.Publish(Fired(16, "E-01a", warning: true));

            Assert.AreEqual(MessageKind.Warning, log.Messages.Single().Kind);
        }

        [Test]
        public void Mensajes_QuedanDelMasRecienteAlMasAntiguo() // TC-HUD-03
        {
            var bus = new EventBus();
            var log = new MessageLog(bus);

            bus.Publish(Fired(16, "E-01a", warning: true));
            bus.Publish(Fired(18, "E-01b", warning: true));
            bus.Publish(Fired(20, "E-01"));

            CollectionAssert.AreEqual(new[] { "E-01", "E-01b", "E-01a" }, log.Messages.Select(m => m.TextKey).ToArray());
        }

        [Test]
        public void NoLeidos_SumanConCadaMensajeYSeReiniciaAlAbrirElPanel() // TC-HUD-03
        {
            var bus = new EventBus();
            var log = new MessageLog(bus);
            Assert.IsFalse(log.HasUnread);

            bus.Publish(Fired(16, "E-01a", warning: true));
            bus.Publish(Fired(18, "E-01b", warning: true));
            Assert.AreEqual(2, log.UnreadCount);
            Assert.IsTrue(log.HasUnread);

            log.MarkAllRead();

            Assert.AreEqual(0, log.UnreadCount);
            Assert.AreEqual(2, log.Messages.Count);
            bus.Publish(Fired(20, "E-01"));
            Assert.AreEqual(1, log.UnreadCount);
        }

        [Test]
        public void Changed_SeAvisaAlLlegarUnMensajeYAlMarcarComoLeidos()
        {
            var bus = new EventBus();
            var log = new MessageLog(bus);
            int changes = 0;
            log.Changed += () => changes++;

            bus.Publish(Fired(16, "E-01a", warning: true));
            log.MarkAllRead();
            log.MarkAllRead(); // ya no hay nada que marcar: no avisa

            Assert.AreEqual(2, changes);
        }

        [Test]
        public void HitoSinClave_NoGeneraMensaje()
        {
            var bus = new EventBus();
            var log = new MessageLog(bus);

            bus.Publish(Fired(20, null));
            bus.Publish(Fired(20, ""));

            Assert.IsEmpty(log.Messages);
            Assert.AreEqual(0, log.UnreadCount);
        }

        [Test]
        public void Dispose_DejaDeEscucharElBus()
        {
            var bus = new EventBus();
            var log = new MessageLog(bus);
            log.Dispose();

            bus.Publish(Fired(20, "E-01"));

            Assert.IsEmpty(log.Messages);
        }

        [Test]
        public void Add_MensajeInfo_QuedaPrimeroYSinLeer()
        {
            var bus = new EventBus();
            var log = new MessageLog(bus);
            bus.Publish(Fired(20, "E-01"));

            log.Add(new NarrativeMessage(21, "N-02", MessageKind.Info));

            Assert.AreEqual("N-02", log.Messages[0].TextKey);
            Assert.AreEqual(MessageKind.Info, log.Messages[0].Kind);
            Assert.AreEqual(2, log.UnreadCount);
        }

        [Test]
        public void NarrativeMessage_SinClave_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new NarrativeMessage(1, "", MessageKind.Info));
            Assert.Throws<ArgumentException>(() => new NarrativeMessage(1, null, MessageKind.Info));
        }

        // ---------- con el calendario real ----------

        [Test]
        public void ConElCalendario_LosAvisosYHitosLlegaranEnOrdenHastaT20() // TC-HUD-03 · 04 §4 (E-00, E-01a, E-01b, E-01)
        {
            var bus = new EventBus();
            var log = new MessageLog(bus);
            var roster = new UnitRoster(UnitTestCatalog.Build());
            var runner = new TurnRunner(new TurnPipeline(TestCalendarBuilder.Calendar(20), new CalendarState()), roster, bus);

            runner.StartGame();
            for (int i = 0; i < 20; i++) runner.EndTurn();

            // Del más reciente al más antiguo: hito de T20, avisos de T18 y T16, intimación de T0.
            CollectionAssert.AreEqual(
                new[] { "texto_cartas", TestCalendarBuilder.AviseB, TestCalendarBuilder.AviseA, "texto_intimacion" },
                log.Messages.Select(m => m.TextKey).ToArray());
            CollectionAssert.AreEqual(
                new[] { MessageKind.Milestone, MessageKind.Warning, MessageKind.Warning, MessageKind.Milestone },
                log.Messages.Select(m => m.Kind).ToArray());
            Assert.AreEqual(20, log.Messages[0].Turn);
        }
    }
}
