using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Presentation.Layout;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Niebla de los ríos (US-06, decisión 29-10; TC-3D-11): cada arista toma el estado más conocido de sus dos casillas y los
    /// segmentos que comparten un vértice van a alturas distintas (sin z-fighting).
    /// </summary>
    public class RiverFogTests
    {
        private static readonly HexCoord Center = new OffsetCoord(4, 4).ToHex();

        private static VisibilityMap NewMap() => new VisibilityMap(new MapGrid(9, 9, TerrainIds.Valle));

        private static void Set(VisibilityMap map, HexCoord coord, VisibilityState state) =>
            map.Reveal(new[] { coord }, state, new List<HexCoord>());

        [TestCase(VisibilityState.Unexplored, VisibilityState.Unexplored, VisibilityState.Unexplored)]
        [TestCase(VisibilityState.Unexplored, VisibilityState.Explored, VisibilityState.Explored)]
        [TestCase(VisibilityState.Unexplored, VisibilityState.Visible, VisibilityState.Visible)]
        [TestCase(VisibilityState.Explored, VisibilityState.Explored, VisibilityState.Explored)]
        [TestCase(VisibilityState.Explored, VisibilityState.Visible, VisibilityState.Visible)]
        [TestCase(VisibilityState.Visible, VisibilityState.Visible, VisibilityState.Visible)]
        public void MostKnown_EsElMasConocidoSinImportarElOrden(VisibilityState a, VisibilityState b, VisibilityState expected)
        {
            Assert.AreEqual(expected, RiverFog.MostKnown(a, b));
            Assert.AreEqual(expected, RiverFog.MostKnown(b, a));
        }

        [Test]
        public void EdgeState_UnaCasillaVisible_LaAristaEsVisible()
        {
            VisibilityMap map = NewMap();
            Set(map, Center.Neighbor(1), VisibilityState.Visible);

            Assert.AreEqual(VisibilityState.Visible, RiverFog.EdgeState(map, Center, 1));
            Assert.AreEqual(VisibilityState.Visible, RiverFog.EdgeState(map, Center.Neighbor(1), 4), "la misma arista vista desde la otra casilla");
        }

        [Test]
        public void EdgeState_ConLasDosSinExplorar_EsNoExplorada()
        {
            Assert.AreEqual(VisibilityState.Unexplored, RiverFog.EdgeState(NewMap(), Center, 0));
        }

        [Test]
        public void EdgeState_ExploradaYSinExplorar_EsExplorada()
        {
            VisibilityMap map = NewMap();
            Set(map, Center, VisibilityState.Explored);

            Assert.AreEqual(VisibilityState.Explored, RiverFog.EdgeState(map, Center, 2));
        }

        [Test]
        public void EdgeState_VecinaFueraDelMapa_UsaSoloLaPropia()
        {
            VisibilityMap map = NewMap();
            HexCoord corner = new OffsetCoord(0, 0).ToHex();
            Set(map, corner, VisibilityState.Visible);

            for (int direction = 0; direction < HexDirections.Count; direction++)
                Assert.AreEqual(VisibilityState.Visible, RiverFog.EdgeState(map, corner, direction));
        }

        [Test]
        public void OwnedEdge_LasTresPrimerasSonPropias()
        {
            for (int direction = 0; direction < RiverLayout.OwnedDirections; direction++)
            {
                RiverFog.OwnedEdge(Center, direction, out HexCoord owner, out int ownerDirection);

                Assert.AreEqual(Center, owner);
                Assert.AreEqual(direction, ownerDirection);
            }
        }

        [Test]
        public void OwnedEdge_LasOtrasTresLasDibujaLaVecina()
        {
            for (int direction = RiverLayout.OwnedDirections; direction < HexDirections.Count; direction++)
            {
                RiverFog.OwnedEdge(Center, direction, out HexCoord owner, out int ownerDirection);

                Assert.AreEqual(Center.Neighbor(direction), owner);
                Assert.IsTrue(RiverLayout.IsOwned(ownerDirection));
            }
        }

        [Test]
        public void OwnedEdge_LaMismaAristaDesdeLasDosCasillas_DaElMismoDueno()
        {
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                HexCoord other = Center.Neighbor(direction);
                RiverFog.OwnedEdge(Center, direction, out HexCoord ownerA, out int dirA);
                RiverFog.OwnedEdge(other, (direction + 3) % HexDirections.Count, out HexCoord ownerB, out int dirB);

                Assert.AreEqual(ownerA, ownerB, $"dirección {direction}");
                Assert.AreEqual(dirA, dirB, $"dirección {direction}");
            }
        }

        [Test]
        public void OwnedEdge_DireccionInvalida_Lanza()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => RiverFog.OwnedEdge(Center, 6, out _, out _));
        }

        [Test]
        public void HeightOffset_UnMilimetroEntreDireccionesPropias()
        {
            Assert.AreEqual(0f, RiverLayout.HeightOffset(0), 1e-6f);
            Assert.AreEqual(0.001f, RiverLayout.HeightOffset(1), 1e-6f);
            Assert.AreEqual(0.002f, RiverLayout.HeightOffset(2), 1e-6f);
        }

        [Test]
        public void HeightOffset_SegmentosQueComparteUnVertice_VanAAlturasDistintas()
        {
            var layout = new HexLayout(1f);
            var segments = new List<RiverSegment>();
            RiverMask all = RiverMask.None;
            for (int direction = 0; direction < RiverLayout.OwnedDirections; direction++) all = all.With(direction, true);
            for (int q = -2; q <= 2; q++)
            for (int r = -2; r <= 2; r++)
                RiverLayout.Segments(new HexCoord(q, r), all, layout, segments);

            for (int i = 0; i < segments.Count; i++)
            for (int j = i + 1; j < segments.Count; j++)
            {
                if (!SharesVertex(segments[i], segments[j], layout)) continue;
                Assert.AreNotEqual(
                    RiverLayout.HeightOffset(segments[i].Direction),
                    RiverLayout.HeightOffset(segments[j].Direction),
                    $"{segments[i].Coord}/{segments[i].Direction} y {segments[j].Coord}/{segments[j].Direction} comparten vértice");
            }
        }

        private static bool SharesVertex(RiverSegment a, RiverSegment b, HexLayout layout)
        {
            RiverLayout.Endpoints(a, layout, out PlanePoint a1, out PlanePoint a2);
            RiverLayout.Endpoints(b, layout, out PlanePoint b1, out PlanePoint b2);
            return Near(a1, b1) || Near(a1, b2) || Near(a2, b1) || Near(a2, b2);
        }

        private static bool Near(PlanePoint p, PlanePoint q) =>
            System.Math.Abs(p.X - q.X) < 1e-3f && System.Math.Abs(p.Z - q.Z) < 1e-3f;
    }
}
