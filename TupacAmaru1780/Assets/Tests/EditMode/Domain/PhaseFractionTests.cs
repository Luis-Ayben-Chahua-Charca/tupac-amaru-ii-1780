using System;
using NUnit.Framework;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Frontera de datos del calendario (US-08): la fracción de fase escrita en el Inspector pasa a centésimas enteras
    /// (<c>floor(fracción × L)</c> exacto, 03_Balance §3). Las fracciones de abajo son las de los hitos y avisos de 03_Balance §3.
    /// </summary>
    public class PhaseFractionTests
    {
        [TestCase(0.0, 0)]    // 03_Balance §3: intimación
        [TestCase(0.8, 80)]   // aviso
        [TestCase(0.9, 90)]   // aviso
        [TestCase(1.0, 100)]  // cartas de Micaela
        [TestCase(2.0, 200)]  // más tropas se van
        [TestCase(2.5, 250)]  // llega Avilés
        [TestCase(3.0, 300)]  // fin del calendario
        public void ToPercent_FraccionesDelBalance_DanCentesimasExactas(double fraction, int expected)
        {
            Assert.AreEqual(expected, PhaseFraction.ToPercent(fraction, "campo"));
        }

        [Test]
        public void ToPercent_FraccionGuardadaComoFloat_NoPierdeExactitud() // el Inspector guarda float: 0,8f ≠ 0,8 exacto
        {
            Assert.AreEqual(80, PhaseFraction.ToPercent(0.8f, "campo"));
            Assert.AreEqual(90, PhaseFraction.ToPercent(0.9f, "campo"));
            Assert.AreEqual(250, PhaseFraction.ToPercent(2.5f, "campo"));
        }

        [Test]
        public void ToPercent_DosDecimales_Vale()
        {
            Assert.AreEqual(125, PhaseFraction.ToPercent(1.25, "campo"));
        }

        [Test]
        public void ToPercent_MasDeDosDecimales_FallaDiciendoElCampo()
        {
            var ex = Assert.Throws<ArgumentException>(() => PhaseFraction.ToPercent(0.805, "hito.phaseFraction"));

            StringAssert.Contains("hito.phaseFraction", ex.Message);
        }

        [Test]
        public void ToPercent_Negativa_Falla()
        {
            Assert.Throws<ArgumentException>(() => PhaseFraction.ToPercent(-0.5, "campo"));
        }

        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void ToPercent_NoNumerica_Falla(double fraction)
        {
            Assert.Throws<ArgumentException>(() => PhaseFraction.ToPercent(fraction, "campo"));
        }

        [Test]
        public void ToPercent_ConLasFraccionesDelBalance_ElCalendarioDaLosTurnosDeLosCasosDePrueba() // TC-TURN-04, 05, 06
        {
            var cartas = new CalendarEventRules(
                "x", PhaseFraction.ToPercent(1.0f, "f"),
                new[] { PhaseFraction.ToPercent(0.8f, "w0"), PhaseFraction.ToPercent(0.9f, "w1") }, new[] { "a", "b" }, null);
            var llegada = new CalendarEventRules("y", PhaseFraction.ToPercent(2.5f, "f"), new int[0], new string[0], null);
            var calendar15 = new Calendar(new CalendarRules(15, 3, new[] { cartas, llegada }));
            var calendar20 = new Calendar(new CalendarRules(20, 3, new[] { cartas, llegada }));

            Assert.AreEqual(37, calendar15.MilestoneTurn(llegada));
            Assert.AreEqual(50, calendar20.MilestoneTurn(llegada));
            CollectionAssert.AreEqual(new[] { 12, 13 }, calendar15.WarningTurns(cartas));
            CollectionAssert.AreEqual(new[] { 16, 18 }, calendar20.WarningTurns(cartas));
        }
    }
}
