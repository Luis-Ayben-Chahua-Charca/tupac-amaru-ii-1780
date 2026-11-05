using System;
using NUnit.Framework;
using TupacAmaru.Presentation.Motion;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Avance de una unidad por la ruta ejecutada (US-05): velocidad constante en m/s por la poli-línea de puntos de
    /// superficie, sin saltos entre casillas. Es geometría pura; la vista solo mueve el objeto a <c>Position</c>.
    /// </summary>
    public class PathWalkerTests
    {
        private static WorldPoint P(float x, float y, float z) => new WorldPoint(x, y, z);

        [Test]
        public void Advance_ALaMitadDelTramo_EstaEnElPuntoMedio()
        {
            var walker = new PathWalker(new[] { P(0, 0, 0), P(2, 0, 0) }, 1f);

            walker.Advance(1f);

            Assert.AreEqual(1f, walker.Position.X, 1e-5f);
            Assert.IsFalse(walker.IsFinished);
        }

        [Test]
        public void Advance_ElTiempoJustoDelTramo_TerminaExactamenteEnElDestino()
        {
            var walker = new PathWalker(new[] { P(0, 0, 0), P(2, 0, 0) }, 1f);

            walker.Advance(2f);

            Assert.AreEqual(2f, walker.Position.X, 1e-5f);
            Assert.IsTrue(walker.IsFinished);
        }

        [Test]
        public void Advance_PasandoseDelFinal_SeQuedaEnElDestino()
        {
            var walker = new PathWalker(new[] { P(0, 0, 0), P(2, 0, 0) }, 1f);

            walker.Advance(10f);

            Assert.AreEqual(2f, walker.Position.X, 1e-5f);
            Assert.IsTrue(walker.IsFinished);
            Assert.AreEqual(0f, walker.RemainingDistance, 1e-5f);
        }

        [Test]
        public void Advance_CruzandoUnaEsquina_ContinuaPorElSiguienteTramo()
        {
            var walker = new PathWalker(new[] { P(0, 0, 0), P(1, 0, 0), P(1, 0, 2) }, 1f);

            walker.Advance(2f); // 1 m hasta la esquina y 1 m más por el segundo tramo

            Assert.AreEqual(1f, walker.Position.X, 1e-5f);
            Assert.AreEqual(1f, walker.Position.Z, 1e-5f);
        }

        [Test]
        public void Advance_EnVariosPasos_EquivaleAUnoSolo() // sin acumular error entre cuadros
        {
            var one = new PathWalker(new[] { P(0, 0, 0), P(1, 0, 0), P(1, 0, 2) }, 1.6f);
            var steps = new PathWalker(new[] { P(0, 0, 0), P(1, 0, 0), P(1, 0, 2) }, 1.6f);

            one.Advance(1.5f);
            for (int i = 0; i < 15; i++) steps.Advance(0.1f);

            Assert.AreEqual(one.Position.X, steps.Position.X, 1e-4f);
            Assert.AreEqual(one.Position.Z, steps.Position.Z, 1e-4f);
        }

        [Test]
        public void Advance_ConDesnivel_InterpolaLaAltura() // la unidad sube la ladera con la superficie de cada casilla
        {
            var walker = new PathWalker(new[] { P(0, 0, 0), P(0, 0.4f, 0.0001f) }, 1f);

            walker.Advance(0.2f);

            Assert.AreEqual(0.2f, walker.Position.Y, 1e-3f);
        }

        [Test]
        public void Heading_ApuntaAlTramoActual()
        {
            var walker = new PathWalker(new[] { P(0, 0, 0), P(1, 0, 0), P(1, 0, 2) }, 1f);

            walker.Advance(0.5f);
            Assert.AreEqual(1f, walker.HeadingX, 1e-5f);
            Assert.AreEqual(0f, walker.HeadingZ, 1e-5f);

            walker.Advance(1f);
            Assert.AreEqual(0f, walker.HeadingX, 1e-5f);
            Assert.AreEqual(1f, walker.HeadingZ, 1e-5f);
        }

        [Test]
        public void Advance_PuntosRepetidos_SeSaltan()
        {
            var walker = new PathWalker(new[] { P(0, 0, 0), P(0, 0, 0), P(2, 0, 0) }, 1f);

            walker.Advance(1f);

            Assert.AreEqual(1f, walker.Position.X, 1e-5f);
        }

        [Test]
        public void Constructor_UnSoloPunto_YaEstaTerminado()
        {
            var walker = new PathWalker(new[] { P(3, 0, 4) }, 1f);

            Assert.IsTrue(walker.IsFinished);
            Assert.AreEqual(3f, walker.Position.X, 1e-5f);
        }

        [Test]
        public void TotalDistance_EsLaLongitudDeLaRuta()
        {
            var walker = new PathWalker(new[] { P(0, 0, 0), P(3, 0, 0), P(3, 0, 4) }, 1f);

            Assert.AreEqual(7f, walker.TotalDistance, 1e-5f);
        }

        [Test]
        public void Constructor_SinPuntosOVelocidadNoPositiva_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new PathWalker(new WorldPoint[0], 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PathWalker(new[] { P(0, 0, 0), P(1, 0, 0) }, 0f));
        }

        [Test]
        public void Advance_TiempoNegativo_LanzaExcepcion()
        {
            var walker = new PathWalker(new[] { P(0, 0, 0), P(1, 0, 0) }, 1f);

            Assert.Throws<ArgumentOutOfRangeException>(() => walker.Advance(-0.1f));
        }
    }
}
