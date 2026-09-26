using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Tests.EditMode
{
    public class HexCoordTests
    {
        [Test]
        public void S_EsMenosQMenosR()
        {
            var h = new HexCoord(2, -5);
            Assert.AreEqual(3, h.S);
        }

        [Test]
        public void DistanceTo_MismaCasilla_EsCero()
        {
            var h = new HexCoord(3, -1);
            Assert.AreEqual(0, h.DistanceTo(h));
        }

        [TestCase(1, 0, 1)]
        [TestCase(0, 3, 3)]
        [TestCase(2, -1, 2)]
        [TestCase(3, -3, 3)]
        [TestCase(2, 2, 4)]
        [TestCase(-2, -1, 3)]
        public void DistanceTo_DesdeOrigen_CalculaPasosHexagonales(int q, int r, int esperado)
        {
            Assert.AreEqual(esperado, HexCoord.Zero.DistanceTo(new HexCoord(q, r)));
        }

        [Test]
        public void DistanceTo_EsSimetrica()
        {
            var a = new HexCoord(1, 4);
            var b = new HexCoord(-3, 2);
            Assert.AreEqual(a.DistanceTo(b), b.DistanceTo(a));
        }

        [Test]
        public void Neighbors_DevuelveSeisCasillasDistintasADistanciaUno()
        {
            var centro = new HexCoord(2, -1);
            var vecinos = centro.Neighbors().ToList();

            Assert.AreEqual(6, vecinos.Count);
            Assert.AreEqual(6, vecinos.Distinct().Count());
            Assert.That(vecinos.All(v => centro.DistanceTo(v) == 1));
        }

        [Test]
        public void Neighbor_DireccionesOpuestas_SeCancelan()
        {
            var h = new HexCoord(0, 0);
            for (int d = 0; d < 3; d++)
                Assert.AreEqual(h, h.Neighbor(d).Neighbor(d + 3));
        }

        [Test]
        public void Direction_FueraDeRango_LanzaExcepcion()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => HexCoord.Direction(6));
        }

        [Test]
        public void Igualdad_PorValor()
        {
            Assert.AreEqual(new HexCoord(1, 2), new HexCoord(1, 2));
            Assert.IsTrue(new HexCoord(1, 2) == new HexCoord(1, 2));
            Assert.IsTrue(new HexCoord(1, 2) != new HexCoord(2, 1));
        }
    }
}
