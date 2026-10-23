using NUnit.Framework;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Tests.EditMode
{
    public class HexEdgePickerTests
    {
        // 11_TDD §6.20: hex pointy-top de ~2 m de ancho → radio = 2 / √3.
        private static readonly HexLayout Layout = new HexLayout(1.1547005f);
        private static readonly HexCoord Tile = new HexCoord(2, 1);

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        public void NearestDirection_PuntoEnElMedioDeLaArista_DevuelveEsaDireccion(int direction)
        {
            PlanePoint midpoint = Layout.EdgeMidpoint(Tile, direction);
            Assert.AreEqual(direction, HexEdgePicker.NearestDirection(Layout, Tile, midpoint.X, midpoint.Z));
        }

        [TestCase(0)]
        [TestCase(3)]
        [TestCase(5)]
        public void NearestDirection_PuntoCercaDelCentroHaciaLaArista_DevuelveEsaDireccion(int direction)
        {
            PlanePoint center = Layout.ToWorld(Tile);
            PlanePoint midpoint = Layout.EdgeMidpoint(Tile, direction);
            float x = center.X + (midpoint.X - center.X) * 0.2f;
            float z = center.Z + (midpoint.Z - center.Z) * 0.2f;

            Assert.AreEqual(direction, HexEdgePicker.NearestDirection(Layout, Tile, x, z));
        }

        [Test]
        public void NearestDirection_PuntoEntreDosAristas_ElijeLaMasCercana()
        {
            // Un poco hacia el norte de la arista este (0°): sigue siendo la este; mucho más (casi 60°) es la noreste.
            PlanePoint center = Layout.ToWorld(Tile);
            Assert.AreEqual(0, HexEdgePicker.NearestDirection(Layout, Tile, center.X + 1.0f, center.Z + 0.2f));
            Assert.AreEqual(1, HexEdgePicker.NearestDirection(Layout, Tile, center.X + 0.5f, center.Z + 0.8f));
        }
    }
}
