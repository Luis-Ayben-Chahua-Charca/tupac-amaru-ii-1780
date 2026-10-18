using System;
using NUnit.Framework;
using TupacAmaru.Domain.State;

namespace TupacAmaru.Tests.EditMode
{
    public class DomainEventTests
    {
        private sealed class SampleEvent : DomainEvent
        {
            public SampleEvent(int turn, string cause) : base(turn, cause) { }
        }

        [Test]
        public void Constructor_TurnoYCausa_QuedanGuardados()
        {
            var evt = new SampleEvent(20, "llegan las cartas de Micaela");
            Assert.AreEqual(20, evt.Turn);
            Assert.AreEqual("llegan las cartas de Micaela", evt.Cause);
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
