using System;
using NUnit.Framework;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Tests.EditMode
{
    public class DomainEventTests
    {
        private sealed class SampleEvent : DomainEvent
        {
            public SampleEvent(int turn, string cause) : base(turn, cause) { }

            public SampleEvent(int turn, TurnStep step, string cause) : base(turn, step, cause) { }
        }

        [Test]
        public void Constructor_TurnoYCausa_QuedanGuardados()
        {
            var evt = new SampleEvent(20, "llegan las cartas de Micaela");
            Assert.AreEqual(20, evt.Turn);
            Assert.AreEqual("llegan las cartas de Micaela", evt.Cause);
        }

        [Test]
        public void Constructor_SinPaso_QuedaEnNone() // decisión 29-10: los hechos actuales no dependen de un paso
        {
            Assert.AreEqual(TurnStep.None, new SampleEvent(3, "causa").Step);
        }

        [Test]
        public void Constructor_ConPaso_LoGuarda()
        {
            var evt = new SampleEvent(3, TurnStep.Refresh, "se restaura el movimiento");

            Assert.AreEqual(TurnStep.Refresh, evt.Step);
            Assert.AreEqual(3, evt.Turn);
        }

        [Test]
        public void Constructor_PasoFueraDelEnum_LanzaExcepcion()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SampleEvent(1, (TurnStep)99, "causa"));
        }

        [Test]
        public void Constructor_TurnoCero_EsValido() // el calendario tiene hito en T0 (11_TDD §6.2)
        {
            Assert.AreEqual(0, new SampleEvent(0, "inicio").Turn);
        }

        [Test]
        public void Constructor_TurnoNegativo_LanzaExcepcion()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SampleEvent(-1, "causa"));
        }

        [TestCase(null)]
        [TestCase("")]
        public void Constructor_SinCausa_LanzaExcepcion(string cause)
        {
            Assert.Throws<ArgumentException>(() => new SampleEvent(1, cause));
        }
    }
}
