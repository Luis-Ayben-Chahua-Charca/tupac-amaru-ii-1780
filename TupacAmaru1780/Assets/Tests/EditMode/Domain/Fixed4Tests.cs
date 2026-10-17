using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Tests.EditMode
{
    public class Fixed4Tests
    {
        [Test]
        public void Constantes_ValenSuCantidadDeCuartos()
        {
            Assert.AreEqual(0, Fixed4.Zero.Quarters);
            Assert.AreEqual(1, Fixed4.Quarter.Quarters);
            Assert.AreEqual(2, Fixed4.Half.Quarters);
            Assert.AreEqual(3, Fixed4.ThreeQuarters.Quarters);
            Assert.AreEqual(4, Fixed4.One.Quarters);
        }

        [Test]
        public void FromUnits_Entero_EsCuatroCuartosPorUnidad()
        {
            Assert.AreEqual(12, Fixed4.FromUnits(3).Quarters);
            Assert.AreEqual(0, Fixed4.FromUnits(0).Quarters);
        }

        [Test]
        public void Suma_CuartosYMedios_EsExacta()
        {
            // 0,25 + 0,5 = 0,75
            Assert.AreEqual(Fixed4.ThreeQuarters, Fixed4.Quarter + Fixed4.Half);
            // 0,5 + 0,5 = 1
            Assert.AreEqual(Fixed4.One, Fixed4.Half + Fixed4.Half);
        }

        [Test]
        public void Resta_PuedeDarNegativo()
        {
            Fixed4 diferencia = Fixed4.Quarter - Fixed4.Half;
            Assert.AreEqual(-1, diferencia.Quarters);
            Assert.IsTrue(diferencia.IsNegative);
        }

        [Test]
        public void Resta_MismoValor_EsCeroYNoNegativo()
        {
            Fixed4 cero = Fixed4.Half - Fixed4.Half;
            Assert.AreEqual(Fixed4.Zero, cero);
            Assert.IsFalse(cero.IsNegative);
        }

        [Test]
        public void MultiplicarPorEntero_EscalaLosCuartos()
        {
            // 0,5 por unidad de ejército × 6 unidades = 3
            Assert.AreEqual(Fixed4.FromUnits(3), Fixed4.Half * 6);
        }

        [Test]
        public void Comparacion_OrdenaPorCuartos()
        {
            Assert.IsTrue(Fixed4.Quarter < Fixed4.Half);
            Assert.IsTrue(Fixed4.One > Fixed4.ThreeQuarters);
            Fixed4 otroMedio = Fixed4.FromQuarters(2);
            Assert.IsTrue(Fixed4.Half <= otroMedio);
            Assert.IsTrue(Fixed4.Half >= otroMedio);
            Assert.IsTrue(Fixed4.Half == Fixed4.FromQuarters(2));
            Assert.IsTrue(Fixed4.Half != Fixed4.One);
        }

        [Test]
        public void Max_Min_DevuelvenElMayorYElMenor()
        {
            Assert.AreEqual(Fixed4.One, Fixed4.Max(Fixed4.Half, Fixed4.One));
            Assert.AreEqual(Fixed4.Half, Fixed4.Min(Fixed4.Half, Fixed4.One));
            Assert.AreEqual(Fixed4.Half, Fixed4.Max(Fixed4.Half, Fixed4.Half));
        }

        [TestCase(4, 50, 2)]    // 1 × 50 % = 0,5
        [TestCase(4, 75, 3)]    // 1 × 75 % = 0,75
        [TestCase(4, 100, 4)]   // sin cambio
        [TestCase(4, 150, 6)]   // +50 % = 1,5
        [TestCase(3, 50, 1)]    // 0,75 × 50 % = 0,375 → baja a 0,25
        [TestCase(1, 50, 0)]    // 0,25 × 50 % = 0,125 → baja a 0
        [TestCase(5, 0, 0)]
        public void ScalePercent_RedondeaHaciaAbajoAlCuarto(int quarters, int percent, int esperado)
        {
            Fixed4 resultado = Fixed4.FromQuarters(quarters).ScalePercent(percent);
            Assert.AreEqual(esperado, resultado.Quarters);
        }

        [Test]
        public void ScalePercent_ValorNegativo_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => Fixed4.FromQuarters(-1).ScalePercent(50));
        }

        [Test]
        public void ScalePercent_PorcentajeNegativo_LanzaExcepcion()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Fixed4.One.ScalePercent(-10));
        }

        [Test]
        public void Equals_YHashCode_SonConsistentes()
        {
            Fixed4 a = Fixed4.FromQuarters(7);
            Fixed4 b = Fixed4.FromQuarters(7);
            Assert.IsTrue(a.Equals(b));
            Assert.IsTrue(a.Equals((object)b));
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
            Assert.IsFalse(a.Equals(Fixed4.One));
        }

        [TestCase(0, "0")]
        [TestCase(1, "0,25")]
        [TestCase(2, "0,5")]
        [TestCase(3, "0,75")]
        [TestCase(4, "1")]
        [TestCase(6, "1,5")]
        [TestCase(-2, "-0,5")]
        public void ToString_UsaComaDecimalDeDosDigitosMaximo(int quarters, string esperado)
        {
            Assert.AreEqual(esperado, Fixed4.FromQuarters(quarters).ToString());
        }

        [Test]
        public void SumaSinEfectoDeFloat_DiezVecesUnCuarto_EsExactamenteDosYMedio()
        {
            // Con float acumulado se perdería exactitud; aquí no.
            Fixed4 total = Fixed4.Zero;
            for (int i = 0; i < 10; i++) total += Fixed4.Quarter;
            Assert.AreEqual(10, total.Quarters);
            Assert.AreEqual("2,5", total.ToString());
        }
    }
}
