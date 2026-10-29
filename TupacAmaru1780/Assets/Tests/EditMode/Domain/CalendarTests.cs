using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Calendario y disparo de hitos (US-08; 11_TDD §6.2; 03_Balance §3): TC-TURN-04 (L = 20), TC-TURN-05 (L = 15), TC-TURN-06
    /// (avisos) y TC-TURN-07 (exactamente una vez, I4). Fracciones en centésimas de fase, siempre <c>floor</c>.
    /// </summary>
    public class CalendarTests
    {
        private static int[] MilestoneTurns(Calendar calendar) =>
            calendar.Events.Select(calendar.MilestoneTurn).ToArray();

        private static List<MilestoneFired> FireWholeGame(int turnsPerPhase, CalendarState state = null)
        {
            Calendar calendar = TestCalendarBuilder.Calendar(turnsPerPhase);
            var scheduler = new MilestoneScheduler(calendar, state ?? new CalendarState());
            var all = new List<MilestoneFired>();
            for (int turn = 0; turn <= calendar.EndTurn; turn++) all.AddRange(scheduler.Fire(turn));
            return all;
        }

        // ---------- TC-TURN-04 y 05 ----------

        [Test]
        public void MilestoneTurn_ConLVeinte_CaeEnT0T20T40T50YT60() // TC-TURN-04
        {
            Calendar calendar = TestCalendarBuilder.Calendar(20);

            CollectionAssert.AreEqual(new[] { 0, 20, 40, 50, 60 }, MilestoneTurns(calendar));
            Assert.AreEqual(60, calendar.EndTurn);
        }

        [Test]
        public void MilestoneTurn_ConLQuince_CaeEnT0T15T30T37YT45() // TC-TURN-05: 2,5 × 15 = 37,5 → floor 37
        {
            Calendar calendar = TestCalendarBuilder.Calendar(15);

            CollectionAssert.AreEqual(new[] { 0, 15, 30, 37, 45 }, MilestoneTurns(calendar));
            Assert.AreEqual(45, calendar.EndTurn);
        }

        [Test]
        public void MilestoneTurn_CambiarL_MueveLosHitosSolos()
        {
            CollectionAssert.AreEqual(new[] { 0, 10, 20, 25, 30 }, MilestoneTurns(TestCalendarBuilder.Calendar(10)));
        }

        // ---------- TC-TURN-06 ----------

        [Test]
        public void WarningTurns_ConLVeinte_SonT16YT18() // TC-TURN-06
        {
            Calendar calendar = TestCalendarBuilder.Calendar(20);

            CollectionAssert.AreEqual(new[] { 16, 18 }, calendar.WarningTurns(calendar.Events[1]));
        }

        [Test]
        public void WarningTurns_ConLQuince_SonT12YT13() // decisión 29-10: 0,9 × 15 = 13,5 → floor 13
        {
            Calendar calendar = TestCalendarBuilder.Calendar(15);

            CollectionAssert.AreEqual(new[] { 12, 13 }, calendar.WarningTurns(calendar.Events[1]));
        }

        [Test]
        public void Fire_ConLVeinte_AvisoSoloEnT16YT18YNingunoEnOtroTurno() // TC-TURN-06
        {
            List<MilestoneFired> all = FireWholeGame(20);

            int[] warningTurns = all.Where(e => e.IsWarning).Select(e => e.Turn).ToArray();
            CollectionAssert.AreEqual(new[] { 16, 18 }, warningTurns);
            Assert.IsTrue(all.Where(e => e.IsWarning).All(e => e.MilestoneTurn == 20 && e.MilestoneId == TestCalendarBuilder.Letters));
        }

        [Test]
        public void Fire_ConLQuince_AvisoEnT12YT13()
        {
            CollectionAssert.AreEqual(new[] { 12, 13 }, FireWholeGame(15).Where(e => e.IsWarning).Select(e => e.Turn).ToArray());
        }

        // ---------- TC-TURN-07: exactamente una vez (I4) ----------

        [Test]
        public void Fire_RecorriendoLaPartida_CadaHitoSeDisparaUnaSolaVez() // I4
        {
            List<MilestoneFired> milestones = FireWholeGame(20).Where(e => !e.IsWarning).ToList();

            CollectionAssert.AreEqual(
                new[] { TestCalendarBuilder.Intimation, TestCalendarBuilder.Letters, TestCalendarBuilder.Troops, TestCalendarBuilder.Reinforcement, TestCalendarBuilder.End },
                milestones.Select(e => e.MilestoneId).ToArray());
            CollectionAssert.AreEqual(new[] { 0, 20, 40, 50, 60 }, milestones.Select(e => e.Turn).ToArray());
        }

        [Test]
        public void Fire_RepetirElMismoTurno_NoVuelveADispararNada() // TC-TURN-07
        {
            var scheduler = new MilestoneScheduler(TestCalendarBuilder.Calendar(20), new CalendarState());

            Assert.AreEqual(1, scheduler.Fire(20).Count);
            Assert.AreEqual(0, scheduler.Fire(20).Count);
        }

        [Test]
        public void Fire_RepetirUnAviso_NoVuelveAMostrarlo()
        {
            var scheduler = new MilestoneScheduler(TestCalendarBuilder.Calendar(20), new CalendarState());

            Assert.AreEqual(1, scheduler.Fire(16).Count);
            Assert.AreEqual(0, scheduler.Fire(16).Count);
        }

        [Test]
        public void Fire_SaltarYVolverAtras_NoRepiteLoYaDisparado() // TC-TURN-07: depuración
        {
            var scheduler = new MilestoneScheduler(TestCalendarBuilder.Calendar(20), new CalendarState());

            int first = scheduler.Fire(20).Count;
            scheduler.Fire(40);
            int again = scheduler.Fire(20).Count;

            Assert.AreEqual(1, first);
            Assert.AreEqual(0, again);
        }

        [Test]
        public void Fire_SaltarTurnos_NoRecuperaLoQueSeSalto()
        {
            var scheduler = new MilestoneScheduler(TestCalendarBuilder.Calendar(20), new CalendarState());
            scheduler.Fire(0);

            IReadOnlyList<MilestoneFired> atSixty = scheduler.Fire(60);

            CollectionAssert.AreEqual(new[] { TestCalendarBuilder.End }, atSixty.Select(e => e.MilestoneId).ToArray());
        }

        [Test]
        public void Fire_CompartiendoElEstado_NoRepiteEntreProgramadores()
        {
            var state = new CalendarState();
            FireWholeGame(20, state);

            Assert.AreEqual(5, state.FiredMilestoneCount);
            Assert.AreEqual(0, new MilestoneScheduler(TestCalendarBuilder.Calendar(20), state).Fire(20).Count);
        }

        // ---------- forma de los hechos ----------

        [Test]
        public void Fire_Hito_LlevaSuIdSuTurnoYUnaCausa()
        {
            var scheduler = new MilestoneScheduler(TestCalendarBuilder.Calendar(20), new CalendarState());

            MilestoneFired fired = scheduler.Fire(40).Single();

            Assert.AreEqual(TestCalendarBuilder.Troops, fired.MilestoneId);
            Assert.IsFalse(fired.IsWarning);
            Assert.AreEqual(40, fired.Turn);
            Assert.AreEqual(40, fired.MilestoneTurn);
            Assert.IsNotEmpty(fired.Cause);
        }

        [Test]
        public void Fire_TurnoCero_DisparaLaIntimacion() // P3: T0 en StartGame
        {
            var scheduler = new MilestoneScheduler(TestCalendarBuilder.Calendar(20), new CalendarState());

            MilestoneFired fired = scheduler.Fire(0).Single();

            Assert.AreEqual(TestCalendarBuilder.Intimation, fired.MilestoneId);
            Assert.AreEqual(0, fired.Turn);
        }

        [Test]
        public void Fire_TurnoSinHitos_NoDevuelveNada()
        {
            Assert.AreEqual(0, new MilestoneScheduler(TestCalendarBuilder.Calendar(20), new CalendarState()).Fire(7).Count);
        }

        [Test]
        public void Fire_DosHitosEnElMismoTurno_VanEnElOrdenDeLosDatos()
        {
            var rules = new CalendarRules(10, 3, new[]
            {
                new CalendarEventRules("segundo", 100, new int[0], new string[0], null),
                new CalendarEventRules("primero", 100, new int[0], new string[0], null)
            });
            var scheduler = new MilestoneScheduler(new Calendar(rules), new CalendarState());

            CollectionAssert.AreEqual(new[] { "segundo", "primero" }, scheduler.Fire(10).Select(e => e.MilestoneId).ToArray());
        }

        [Test]
        public void Fire_TurnoNegativo_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new MilestoneScheduler(TestCalendarBuilder.Calendar(20), new CalendarState()).Fire(-1));
        }

        // ---------- L pequeño: avisos que el floor junta o lleva al hito ----------

        [Test]
        public void WarningTurns_ConLCinco_DescartaElAvisoRepetido() // 0,8 × 5 = 4 y 0,9 × 5 = 4,5 → 4: un solo aviso
        {
            Calendar calendar = TestCalendarBuilder.Calendar(5);

            CollectionAssert.AreEqual(new[] { 4 }, calendar.WarningTurns(calendar.Events[1]));
        }

        [Test]
        public void WarningTurns_ConLUno_DescartaLosQueNoCaenAntesDelHito()
        {
            Calendar calendar = TestCalendarBuilder.Calendar(1); // 0,8 y 0,9 × 1 = 0, y el hito cae en T1

            Assert.AreEqual(0, calendar.WarningTurns(calendar.Events[1]).Count);
        }

        // ---------- validación de las reglas ----------

        [Test]
        public void CalendarRules_FasesDeCeroTurnos_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CalendarRules(0, 3, TestCalendarBuilder.Events()));
        }

        [Test]
        public void CalendarRules_SinFases_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CalendarRules(20, 0, TestCalendarBuilder.Events()));
        }

        [Test]
        public void CalendarRules_IdRepetido_Lanza()
        {
            var events = new[]
            {
                new CalendarEventRules("repetido", 0, new int[0], new string[0], null),
                new CalendarEventRules("repetido", 100, new int[0], new string[0], null)
            };

            Assert.Throws<ArgumentException>(() => new CalendarRules(20, 3, events));
        }

        [Test]
        public void CalendarRules_HitoDespuesDelFinDelCalendario_Lanza()
        {
            var events = new[] { new CalendarEventRules("tarde", 301, new int[0], new string[0], null) };

            Assert.Throws<ArgumentOutOfRangeException>(() => new CalendarRules(20, 3, events));
        }

        [Test]
        public void CalendarRules_UltimoTurno_EsFasesPorL()
        {
            Assert.AreEqual(60, TestCalendarBuilder.Rules(20).EndTurn);
            Assert.AreEqual(45, TestCalendarBuilder.Rules(15).EndTurn);
        }

        [TestCase(null)]
        [TestCase("")]
        public void CalendarEventRules_SinId_Lanza(string id)
        {
            Assert.Throws<ArgumentException>(() => new CalendarEventRules(id, 100, new int[0], new string[0], null));
        }

        [Test]
        public void CalendarEventRules_FraccionNegativa_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CalendarEventRules("x", -1, new int[0], new string[0], null));
        }

        [Test]
        public void CalendarEventRules_AvisoNoAnteriorAlHito_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CalendarEventRules("x", 100, new[] { 100 }, new[] { "k" }, null));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CalendarEventRules("x", 100, new[] { 120 }, new[] { "k" }, null));
        }

        [Test]
        public void CalendarEventRules_AvisosDesordenados_QuedanEnOrdenCreciente()
        {
            var rules = new CalendarEventRules("x", 100, new[] { 90, 80 }, new[] { "de_90", "de_80" }, null);

            CollectionAssert.AreEqual(new[] { 80, 90 }, rules.WarningPercents);
            CollectionAssert.AreEqual(new[] { "de_80", "de_90" }, rules.WarningTextKeys, "cada clave viaja con su aviso");
        }

        [Test]
        public void CalendarEventRules_ClavesDeAvisoDeOtroLargo_Lanza() // decisión 29-10: warningTextKeys paralelo a warningFractions
        {
            Assert.Throws<ArgumentException>(() => new CalendarEventRules("x", 100, new[] { 80, 90 }, new[] { "solo_una" }, null));
            Assert.Throws<ArgumentException>(() => new CalendarEventRules("x", 100, new int[0], new[] { "sobra" }, null));
        }

        [Test]
        public void Fire_CadaAvisoLlevaSuPropiaClave() // decisión 29-10
        {
            List<MilestoneFired> warnings = FireWholeGame(20).Where(e => e.IsWarning).ToList();

            CollectionAssert.AreEqual(
                new[] { TestCalendarBuilder.AviseA, TestCalendarBuilder.AviseB }, warnings.Select(w => w.TextKey).ToArray());
        }

        [Test]
        public void Fire_ElHitoLlevaLaClaveDeSuTexto()
        {
            MilestoneFired fired = new MilestoneScheduler(TestCalendarBuilder.Calendar(20), new CalendarState()).Fire(20).Single();

            Assert.AreEqual("texto_cartas", fired.TextKey);
        }

        [Test]
        public void Warnings_ConLCinco_LaClaveDelAvisoDescartadoNoSeMezclaConLaDelQueQueda()
        {
            Calendar calendar = TestCalendarBuilder.Calendar(5); // 0,8 y 0,9 × 5 caen ambos en T4: queda el primero

            CalendarWarning only = calendar.Warnings(calendar.Events[1]).Single();

            Assert.AreEqual(4, only.Turn);
            Assert.AreEqual(TestCalendarBuilder.AviseA, only.TextKey);
        }

        [Test]
        public void CalendarState_IdVacio_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new CalendarState().TryMarkMilestoneFired(""));
        }
    }
}
