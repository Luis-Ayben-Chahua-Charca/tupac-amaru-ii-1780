using System;
using NUnit.Framework;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Pasos del turno y sus hechos (US-08; 11_TDD §6.1 y §6.2; TC-TURN-08): el orden numérico de los pasos, y los eventos
    /// <c>TurnStarted</c>, <c>StepChanged</c>, <c>MilestoneFired</c> y <c>CalendarEnded</c> con su paso y su causa.
    /// </summary>
    public class TurnEventsTests
    {
        [Test]
        public void TurnStep_EstaEnElOrdenFijoDeLosDoceYCreceSinHuecos() // TC-TURN-01: 1a…1h, 2, 3, 4, 5
        {
            TurnStep[] expected =
            {
                TurnStep.Milestones, TurnStep.Auras, TurnStep.Production, TurnStep.Work, TurnStep.Rations,
                TurnStep.Abandonment, TurnStep.Logistics, TurnStep.Refresh,
                TurnStep.PlayerPhase, TurnStep.EndPlayerTurn, TurnStep.RealistPhase, TurnStep.EndingCheck
            };

            for (int i = 0; i < expected.Length; i++)
                Assert.AreEqual(i + 1, (int)expected[i], $"posición {i}");
            Assert.AreEqual(0, (int)TurnStep.None);
        }

        [Test]
        public void TurnStarted_LlevaElPrimerPasoDelTurno()
        {
            var started = new TurnStarted(1, "empieza el turno 1");

            Assert.AreEqual(1, started.Turn);
            Assert.AreEqual(TurnStep.Milestones, started.Step);
        }

        [Test]
        public void TurnStarted_TurnoCero_Lanza() // la partida empieza en T1; el T0 es la preparación
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new TurnStarted(0, "causa"));
        }

        [TestCase(TurnStep.Milestones)]
        [TestCase(TurnStep.Refresh)]
        [TestCase(TurnStep.PlayerPhase)]
        [TestCase(TurnStep.EndingCheck)]
        public void StepChanged_LlevaElPasoAlQueEntra(TurnStep step)
        {
            var changed = new StepChanged(4, step, "entra al paso");

            Assert.AreEqual(step, changed.Step);
            Assert.AreEqual(4, changed.Turn);
        }

        [Test]
        public void StepChanged_PasoNone_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new StepChanged(1, TurnStep.None, "causa"));
        }

        [Test]
        public void MilestoneFired_Hito_LlevaSuIdYSuPropioTurno()
        {
            var fired = new MilestoneFired(20, "llegan las cartas de Micaela", "hito_prueba", false, 20);

            Assert.AreEqual("hito_prueba", fired.MilestoneId);
            Assert.IsFalse(fired.IsWarning);
            Assert.AreEqual(20, fired.MilestoneTurn);
            Assert.AreEqual(TurnStep.Milestones, fired.Step);
        }

        [Test]
        public void MilestoneFired_Aviso_AnunciaUnHitoPosterior()
        {
            var warning = new MilestoneFired(16, "faltan 4 turnos", "hito_prueba", true, 20);

            Assert.IsTrue(warning.IsWarning);
            Assert.AreEqual(20, warning.MilestoneTurn);
            Assert.AreEqual(16, warning.Turn);
        }

        [Test]
        public void MilestoneFired_Hito_PuedeSerElDelTurnoCero() // T0: la intimación, antes del T1
        {
            Assert.AreEqual(0, new MilestoneFired(0, "preparación", "hito_prueba", false, 0).Turn);
        }

        [TestCase(null)]
        [TestCase("")]
        public void MilestoneFired_SinId_Lanza(string id)
        {
            Assert.Throws<ArgumentException>(() => new MilestoneFired(1, "causa", id, false, 1));
        }

        [Test]
        public void MilestoneFired_AvisoQueNoAnunciaUnHitoPosterior_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new MilestoneFired(20, "causa", "hito_prueba", true, 20));
            Assert.Throws<ArgumentException>(() => new MilestoneFired(20, "causa", "hito_prueba", true, 18));
        }

        [Test]
        public void MilestoneFired_HitoConOtroTurno_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new MilestoneFired(20, "causa", "hito_prueba", false, 21));
        }

        [Test]
        public void CalendarEnded_SeEmiteEnElPasoDeChequeoDeFinal()
        {
            var ended = new CalendarEnded(60, "se acabó el calendario");

            Assert.AreEqual(60, ended.Turn);
            Assert.AreEqual(TurnStep.EndingCheck, ended.Step);
        }

        [Test]
        public void LosEventosDeOrdenesYDeVision_SiguenSinPaso()
        {
            var visibility = new VisibilityChanged(1, "causa", TupacAmaru.Domain.Common.Faction.Rebel,
                new[] { new TupacAmaru.Domain.Grid.HexCoord(0, 0) });

            Assert.AreEqual(TurnStep.None, visibility.Step);
        }
    }
}
