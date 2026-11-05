using System;
using NUnit.Framework;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Fase de un turno y próximo hito (US-11; 11_TDD §6.2; 13_Wireframes §7): TC-HUD-01 (<c>min(t ÷ L, fases − 1) + 1</c>, T60 en la fase 3) y
    /// TC-HUD-02 (el próximo hito tras cada turno, sin contar los avisos). Hitos del calendario de prueba: T0 · T20 · T40 · T50 · T60 con
    /// L = 20 y T0 · T15 · T30 · T37 · T45 con L = 15 (03_Balance §3).
    /// </summary>
    public class CalendarPhaseTests
    {
        // ---------- TC-HUD-01 ----------

        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(19, 1)]
        [TestCase(20, 2)]
        [TestCase(39, 2)]
        [TestCase(40, 3)]
        [TestCase(59, 3)]
        [TestCase(60, 3)]
        public void PhaseOf_ConLVeinte_SigueLaTablaDe04(int turn, int expectedPhase) // TC-HUD-01 · 04 §1
        {
            Assert.AreEqual(expectedPhase, TestCalendarBuilder.Calendar(20).PhaseOf(turn));
        }

        [TestCase(0, 1)]
        [TestCase(14, 1)]
        [TestCase(15, 2)]
        [TestCase(29, 2)]
        [TestCase(30, 3)]
        [TestCase(45, 3)]
        public void PhaseOf_ConLQuince_LasFasesSeMuevenConL(int turn, int expectedPhase) // TC-HUD-01
        {
            Assert.AreEqual(expectedPhase, TestCalendarBuilder.Calendar(15).PhaseOf(turn));
        }

        [Test]
        public void PhaseOf_TurnoNegativo_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => TestCalendarBuilder.Calendar(20).PhaseOf(-1));
        }

        // ---------- TC-HUD-02 ----------

        [TestCase(0, 20)]
        [TestCase(1, 20)]
        [TestCase(19, 20)]
        [TestCase(20, 40)]
        [TestCase(39, 40)]
        [TestCase(40, 50)]
        [TestCase(49, 50)]
        [TestCase(50, 60)]
        [TestCase(59, 60)]
        public void TryGetNextMilestone_ConLVeinte_DevuelveElSiguienteHito(int turn, int expectedTurn) // TC-HUD-02
        {
            Assert.IsTrue(TestCalendarBuilder.Calendar(20).TryGetNextMilestone(turn, out _, out int milestoneTurn));

            Assert.AreEqual(expectedTurn, milestoneTurn);
        }

        [Test]
        public void TryGetNextMilestone_EnElUltimoTurno_NoQuedanHitos() // TC-HUD-02
        {
            Assert.IsFalse(TestCalendarBuilder.Calendar(20).TryGetNextMilestone(60, out CalendarEventRules milestone, out _));
            Assert.IsNull(milestone);
        }

        [TestCase(0, 15)]
        [TestCase(15, 30)]
        [TestCase(30, 37)] // 2,5 × 15 = 37,5 → floor 37
        [TestCase(37, 45)]
        public void TryGetNextMilestone_ConLQuince_UsaLosTurnosConFloor(int turn, int expectedTurn) // TC-HUD-02 · 03 §3
        {
            Assert.IsTrue(TestCalendarBuilder.Calendar(15).TryGetNextMilestone(turn, out _, out int milestoneTurn));

            Assert.AreEqual(expectedTurn, milestoneTurn);
        }

        [Test]
        public void TryGetNextMilestone_DevuelveLasReglasDelHito()
        {
            Assert.IsTrue(TestCalendarBuilder.Calendar(20).TryGetNextMilestone(1, out CalendarEventRules milestone, out _));

            Assert.AreEqual(TestCalendarBuilder.Letters, milestone.Id);
        }

        [Test]
        public void TryGetNextMilestone_LosAvisosNoCuentanComoHito() // T16 y T18 son avisos de T20
        {
            Assert.IsTrue(TestCalendarBuilder.Calendar(20).TryGetNextMilestone(15, out _, out int milestoneTurn));

            Assert.AreEqual(20, milestoneTurn);
        }
    }
}
