using System;
using NUnit.Framework;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Tests.EditMode
{
    public class HexPickerTests
    {
        private const string Valle = "valle";
        private const double PitchDegrees = 55.0;   // 07_Biblia_de_Arte §5.4
        private const float Tolerance = 1e-4f;

        // 11_TDD §6.20: hex pointy-top de ~2 m de ancho → radio = 2 / √3.
        private static readonly HexLayout Layout = new HexLayout(1.1547005f);

        // 07_Biblia_de_Arte §6.1.2 / ReliefHeights: plano 0,2 · colina 0,4 · montaña 0,9.
        private static readonly ReliefTopHeights Heights = new ReliefTopHeights(0.2f, 0.4f, 0.9f);

        private static readonly HexCoord HillTile = At(3, 3);
        private static readonly HexCoord MountainTile = At(5, 3);
        private static readonly HexCoord FlatTile = At(4, 5);

        private static HexCoord At(int col, int row) => new OffsetCoord(col, row).ToHex();

        private static MapGrid NewGrid()
        {
            var grid = new MapGrid(9, 9, Valle);
            grid.Get(HillTile).Relief = Relief.Hill;
            grid.Get(MountainTile).Relief = Relief.Mountain;
            return grid;
        }

        /// <summary>Rayo de una cámara que mira hacia <paramref name="yawDegrees"/> con 55° de inclinación y pasa por el punto.</summary>
        private static Ray3 RayThrough(float x, float y, float z, double yawDegrees, double distance)
        {
            double yaw = yawDegrees * Math.PI / 180.0;
            double pitch = PitchDegrees * Math.PI / 180.0;
            double dirX = Math.Sin(yaw) * Math.Cos(pitch);
            double dirY = -Math.Sin(pitch);
            double dirZ = Math.Cos(yaw) * Math.Cos(pitch);
            return new Ray3(
                (float)(x - dirX * distance), (float)(y - dirY * distance), (float)(z - dirZ * distance),
                (float)dirX, (float)dirY, (float)dirZ);
        }

        private static HexCoord? Pick(MapGrid grid, Ray3 ray) => new HexPicker(Layout, grid, Heights).TryPick(ray);

        [TestCase(0.0, 9.0)]
        [TestCase(0.0, 14.0)]
        [TestCase(60.0, 9.0)]
        [TestCase(120.0, 14.0)]
        [TestCase(180.0, 9.0)]
        [TestCase(240.0, 14.0)]
        [TestCase(300.0, 9.0)]
        public void TryPick_CimaDelPlano_DevuelveLaCasilla(double yaw, double distance) // TC-3D-01, TC-CAM-04
        {
            MapGrid grid = NewGrid();
            PlanePoint center = Layout.ToWorld(FlatTile);
            Assert.AreEqual(FlatTile, Pick(grid, RayThrough(center.X, 0.2f, center.Z, yaw, distance)));
        }

        [TestCase(0.0, 9.0)]
        [TestCase(60.0, 14.0)]
        [TestCase(180.0, 9.0)]
        [TestCase(300.0, 14.0)]
        public void TryPick_CimaDeLaColina_DevuelveLaColina(double yaw, double distance) // TC-3D-01, TC-CAM-04
        {
            MapGrid grid = NewGrid();
            PlanePoint center = Layout.ToWorld(HillTile);
            Assert.AreEqual(HillTile, Pick(grid, RayThrough(center.X, 0.4f, center.Z, yaw, distance)));
        }

        [TestCase(0.0, 9.0)]
        [TestCase(120.0, 14.0)]
        [TestCase(240.0, 9.0)]
        public void TryPick_CimaDeLaMontana_DevuelveLaMontana(double yaw, double distance) // TC-3D-01, TC-CAM-04
        {
            MapGrid grid = NewGrid();
            PlanePoint center = Layout.ToWorld(MountainTile);
            Assert.AreEqual(MountainTile, Pick(grid, RayThrough(center.X, 0.9f, center.Z, yaw, distance)));
        }

        [Test]
        public void TryPick_ParedVisibleDeLaColina_DevuelveLaColina() // TC-CAM-04
        {
            // Cámara al norte mirando al sur (yaw 180°): la pared visible es la del lado norte de la colina.
            MapGrid grid = NewGrid();
            PlanePoint edge = Layout.EdgeMidpoint(HillTile, 2); // NW: arista hacia la vecina al norte, a la altura plana
            Assert.AreEqual(HillTile, Pick(grid, RayThrough(edge.X, 0.3f, edge.Z, 180.0, 12.0)));
        }

        [Test]
        public void TryPick_ParedVisibleDeLaMontana_DevuelveLaMontana() // TC-CAM-04
        {
            MapGrid grid = NewGrid();
            PlanePoint edge = Layout.EdgeMidpoint(MountainTile, 2);
            Assert.AreEqual(MountainTile, Pick(grid, RayThrough(edge.X, 0.5f, edge.Z, 180.0, 12.0)));
        }

        [Test]
        public void TryPick_PlanoTapadoPorLaMontana_DevuelveLaMontana() // TC-CAM-04
        {
            // Un rayo que cruza la cima de la montaña y seguiría hacia una casilla plana detrás: gana la montaña.
            MapGrid grid = NewGrid();
            PlanePoint center = Layout.ToWorld(MountainTile);
            Assert.AreEqual(MountainTile, Pick(grid, RayThrough(center.X, 0.9f, center.Z, 0.0, 12.0)));
        }

        [Test]
        public void TryPick_BordeEntreDosCasillasPlanas_DevuelveCadaLado() // TC-3D-01
        {
            MapGrid grid = NewGrid();
            HexCoord a = At(1, 6);
            HexCoord b = a.Neighbor(0); // este
            PlanePoint edge = Layout.EdgeMidpoint(a, 0);
            float nudge = 0.02f;

            Assert.AreEqual(a, Pick(grid, RayThrough(edge.X - nudge, 0.2f, edge.Z, 0.0, 10.0)));
            Assert.AreEqual(b, Pick(grid, RayThrough(edge.X + nudge, 0.2f, edge.Z, 0.0, 10.0)));
        }

        [Test]
        public void TryPick_RayoFueraDelMapa_DevuelveNulo() // TC-3D-01
        {
            MapGrid grid = NewGrid();
            Assert.IsNull(Pick(grid, RayThrough(500f, 0.2f, 500f, 0.0, 10.0)));
        }

        [Test]
        public void TryPick_RayoHaciaArriba_DevuelveNulo()
        {
            MapGrid grid = NewGrid();
            var up = new Ray3(0f, 5f, 0f, 0f, 1f, 0f);
            Assert.IsNull(Pick(grid, up));
        }

        [Test]
        public void TryPick_RayoHorizontal_DevuelveNulo()
        {
            MapGrid grid = NewGrid();
            var flat = new Ray3(0f, 5f, 0f, 0f, 0f, 1f);
            Assert.IsNull(Pick(grid, flat));
        }

        [Test]
        public void Ray3_DireccionCero_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new Ray3(0f, 1f, 0f, 0f, 0f, 0f));
        }

        [Test]
        public void TryIntersectHeight_RayoDescendente_DaElPuntoDelPlano()
        {
            var ray = new Ray3(0f, 10f, 0f, 1f, -1f, 0f);
            Assert.IsTrue(ray.TryIntersectHeight(4f, out PlanePoint point));
            Assert.AreEqual(6f, point.X, Tolerance);
            Assert.AreEqual(0f, point.Z, Tolerance);
        }

        [Test]
        public void TryIntersectHeight_PlanoPorEncimaDelOrigen_NoIntersecta()
        {
            var ray = new Ray3(0f, 1f, 0f, 0f, -1f, 0f);
            Assert.IsFalse(ray.TryIntersectHeight(5f, out _));
        }

        [Test]
        public void ReliefTopHeights_TopOf_DevuelveLaAlturaDeCadaRelieve()
        {
            Assert.AreEqual(0.2f, Heights.TopOf(Relief.Flat), Tolerance);
            Assert.AreEqual(0.4f, Heights.TopOf(Relief.Hill), Tolerance);
            Assert.AreEqual(0.9f, Heights.TopOf(Relief.Mountain), Tolerance);
        }
    }
}
