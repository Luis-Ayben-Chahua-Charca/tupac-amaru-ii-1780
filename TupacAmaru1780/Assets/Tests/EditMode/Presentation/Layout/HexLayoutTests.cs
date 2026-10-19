using System;
using NUnit.Framework;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Tests.EditMode
{
    public class HexLayoutTests
    {
        private const float Tolerance = 1e-4f;
        private const float Sqrt3 = 1.7320508f;

        private static readonly HexLayout Unit = new HexLayout(1f);

        [Test]
        public void Constructor_RadioNoPositivo_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new HexLayout(0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HexLayout(-1f));
        }

        [Test]
        public void ToWorld_Origen_EsElOrigen()
        {
            PlanePoint p = Unit.ToWorld(HexCoord.Zero);
            Assert.AreEqual(0f, p.X, Tolerance);
            Assert.AreEqual(0f, p.Z, Tolerance);
        }

        [Test]
        public void ToWorld_VecinoEste_QuedaALaDerecha()
        {
            PlanePoint p = Unit.ToWorld(new HexCoord(1, 0));
            Assert.AreEqual(Sqrt3, p.X, Tolerance);
            Assert.AreEqual(0f, p.Z, Tolerance);
        }

        [Test]
        public void ToWorld_VecinoNorEste_QuedaAlNorte()
        {
            // TC-3D-09: NE = (+1, −1) debe subir en +Z.
            PlanePoint p = Unit.ToWorld(new HexCoord(1, -1));
            Assert.AreEqual(Sqrt3 / 2f, p.X, Tolerance);
            Assert.AreEqual(1.5f, p.Z, Tolerance);
        }

        [Test]
        public void ToWorld_LosSeisVecinos_EstanALaMismaDistancia()
        {
            var layout = new HexLayout(1.3f);
            PlanePoint center = layout.ToWorld(new HexCoord(4, -2));
            foreach (HexCoord neighbor in new HexCoord(4, -2).Neighbors())
            {
                PlanePoint p = layout.ToWorld(neighbor);
                double distance = Math.Sqrt(Math.Pow(p.X - center.X, 2) + Math.Pow(p.Z - center.Z, 2));
                Assert.AreEqual(1.3f * Sqrt3, distance, Tolerance);
            }
        }

        [TestCase(1f)]
        [TestCase(1.3f)]
        [TestCase(2.5f)]
        public void FromWorld_CentroDeCadaCasilla_DevuelveLaMismaCasilla(float radius)
        {
            var layout = new HexLayout(radius);
            for (int q = -15; q <= 15; q++)
            for (int r = -15; r <= 15; r++)
            {
                var coord = new HexCoord(q, r);
                PlanePoint p = layout.ToWorld(coord);
                Assert.AreEqual(coord, layout.FromWorld(p.X, p.Z), $"ida y vuelta de {coord}");
            }
        }

        [Test]
        public void FromWorld_PuntoCercaDelBordeDelLadoVecino_DevuelveLaVecina()
        {
            var origin = HexCoord.Zero;
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                PlanePoint edge = Unit.EdgeMidpoint(origin, direction);
                PlanePoint center = Unit.ToWorld(origin);
                // 5 % más allá del punto medio de la arista: ya es del vecino.
                float x = center.X + (edge.X - center.X) * 1.05f;
                float z = center.Z + (edge.Z - center.Z) * 1.05f;
                Assert.AreEqual(origin.Neighbor(direction), Unit.FromWorld(x, z), $"dirección {direction}");
            }
        }

        [Test]
        public void EdgeMidpoint_EsElPuntoMedioDeLosDosCentros()
        {
            var coord = new HexCoord(2, 3);
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                PlanePoint a = Unit.ToWorld(coord);
                PlanePoint b = Unit.ToWorld(coord.Neighbor(direction));
                PlanePoint mid = Unit.EdgeMidpoint(coord, direction);
                Assert.AreEqual((a.X + b.X) / 2f, mid.X, Tolerance, $"X, dirección {direction}");
                Assert.AreEqual((a.Z + b.Z) / 2f, mid.Z, Tolerance, $"Z, dirección {direction}");
            }
        }

        [Test]
        public void Corner_LosVerticesDeUnaArista_SonLosMismosVistosDesdeLaVecina()
        {
            var coord = new HexCoord(1, 1);
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                HexCoord neighbor = coord.Neighbor(direction);
                int opposite = HexDirections.Opposite(direction);
                PlanePoint a0 = Unit.Corner(coord, (direction + 5) % 6);
                PlanePoint a1 = Unit.Corner(coord, direction);
                PlanePoint b0 = Unit.Corner(neighbor, (opposite + 5) % 6);
                PlanePoint b1 = Unit.Corner(neighbor, opposite);
                // La vecina recorre la arista en sentido contrario.
                Assert.AreEqual(a0.X, b1.X, Tolerance);
                Assert.AreEqual(a0.Z, b1.Z, Tolerance);
                Assert.AreEqual(a1.X, b0.X, Tolerance);
                Assert.AreEqual(a1.Z, b0.Z, Tolerance);
            }
        }

        [Test]
        public void Corner_Y_EdgeMidpoint_FueraDeRango_Lanzan()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Unit.Corner(HexCoord.Zero, 6));
            Assert.Throws<ArgumentOutOfRangeException>(() => Unit.EdgeMidpoint(HexCoord.Zero, -1));
        }
    }
}
