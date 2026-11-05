using System;
using NUnit.Framework;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Tests.EditMode
{
    // TC-3D-08: centro + un rayo por conexión, rotado hacia cada vecina.
    public class RoadLayoutTests
    {
        private const double Tolerance = 1e-3;

        [Test]
        public void RayCount_UnRayoPorBitEncendido()
        {
            RoadMask mask = RoadMask.None;
            Assert.AreEqual(0, RoadLayout.RayCount(mask));

            mask = mask.With(0, true).With(3, true);
            Assert.AreEqual(2, RoadLayout.RayCount(mask));

            for (int d = 0; d < 6; d++) mask = mask.With(d, true);
            Assert.AreEqual(6, RoadLayout.RayCount(mask));
        }

        [TestCase(0, 0f)]
        [TestCase(1, -60f)]
        [TestCase(2, -120f)]
        [TestCase(3, -180f)]
        [TestCase(4, -240f)]
        [TestCase(5, -300f)]
        public void RayYawDegrees_EsSesentaGradosPorDireccion(int direction, float esperado)
        {
            Assert.AreEqual(esperado, RoadLayout.RayYawDegrees(direction));
        }

        [Test]
        public void RayYawDegrees_ApuntaAlCentroDeLaVecina()
        {
            var layout = new HexLayout(1.3f);
            var coord = new HexCoord(2, 1);
            PlanePoint from = layout.ToWorld(coord);
            for (int d = 0; d < HexDirections.Count; d++)
            {
                PlanePoint to = layout.ToWorld(coord.Neighbor(d));
                double distance = Math.Sqrt(Math.Pow(to.X - from.X, 2) + Math.Pow(to.Z - from.Z, 2));

                // Un giro +θ de Unity lleva +X a (cos θ, −sen θ).
                double yaw = RoadLayout.RayYawDegrees(d) * Math.PI / 180.0;
                Assert.AreEqual((to.X - from.X) / distance, Math.Cos(yaw), Tolerance, $"X, dirección {d}");
                Assert.AreEqual((to.Z - from.Z) / distance, -Math.Sin(yaw), Tolerance, $"Z, dirección {d}");
            }
        }

        [Test]
        public void RayYawDegrees_FueraDeRango_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => RoadLayout.RayYawDegrees(6));
        }

        [Test]
        public void Apothem_EsLaDistanciaDelCentroAlPuntoMedioDeLaArista()
        {
            var layout = new HexLayout(1.3f);
            PlanePoint center = layout.ToWorld(HexCoord.Zero);
            PlanePoint mid = layout.EdgeMidpoint(HexCoord.Zero, 2);
            double distance = Math.Sqrt(Math.Pow(mid.X - center.X, 2) + Math.Pow(mid.Z - center.Z, 2));
            Assert.AreEqual(layout.Apothem, distance, Tolerance);
        }
    }
}
