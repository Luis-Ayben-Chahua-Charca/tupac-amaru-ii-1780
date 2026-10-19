using System;
using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Tests.EditMode
{
    // TC-3D-14: una instancia por arista, giros 90/30/−30, codos y confluencias sin huecos.
    public class RiverLayoutTests
    {
        private const float Tolerance = 1e-3f;
        private static readonly HexLayout Layout = new HexLayout(1f);

        private static List<RiverSegment> SegmentsOf(MapGrid grid)
        {
            var segments = new List<RiverSegment>();
            foreach (Tile tile in grid.Tiles)
                RiverLayout.Segments(tile.Coord, tile.RiverMask, Layout, segments);
            return segments;
        }

        private static int CountReachingVertex(List<RiverSegment> segments, PlanePoint vertex)
        {
            int count = 0;
            foreach (RiverSegment segment in segments)
            {
                RiverLayout.Endpoints(segment, Layout, out PlanePoint a, out PlanePoint b);
                if (Near(a, vertex)) count++;
                if (Near(b, vertex)) count++;
            }
            return count;
        }

        private static bool Near(PlanePoint a, PlanePoint b) =>
            Math.Abs(a.X - b.X) < Tolerance && Math.Abs(a.Z - b.Z) < Tolerance;

        [Test]
        public void Segments_MascaraVacia_NoAgregaNada()
        {
            var output = new List<RiverSegment>();
            RiverLayout.Segments(HexCoord.Zero, RiverMask.None, Layout, output);
            Assert.IsEmpty(output);
        }

        [Test]
        public void Segments_LasSeisAristas_SoloDibujaEstaNoroesteYNoreste()
        {
            RiverMask all = RiverMask.None;
            for (int d = 0; d < 6; d++) all = all.With(d, true);

            var output = new List<RiverSegment>();
            RiverLayout.Segments(HexCoord.Zero, all, Layout, output);

            Assert.AreEqual(3, output.Count);
            Assert.AreEqual(new[] { 0, 1, 2 }, new[] { output[0].Direction, output[1].Direction, output[2].Direction });
        }

        [TestCase(0, 90f)]
        [TestCase(1, 30f)]
        [TestCase(2, -30f)]
        public void YawDegrees_AristaPropia_EsElGiroDelDocumento(int direction, float esperado)
        {
            // 07_Biblia_de_Arte §6.1.8: E = 90°, NE = 30°, NW = −30°.
            Assert.AreEqual(esperado, RiverLayout.YawDegrees(direction));
        }

        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(-1)]
        public void YawDegrees_AristaDeLaVecina_Lanza(int direction)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => RiverLayout.YawDegrees(direction));
        }

        [Test]
        public void Segments_RioSimetricoEntreVecinas_UnaSolaInstanciaPorArista()
        {
            var grid = new MapGrid(10, 10, "valle");
            var tile = new HexCoord(4, 4);
            for (int d = 0; d < 6; d++) RiverNetwork.SetEdge(grid, tile, d, true);

            List<RiverSegment> segments = SegmentsOf(grid);

            // 6 aristas con río, cada una dibujada una vez entre las 7 casillas.
            Assert.AreEqual(6, segments.Count);
        }

        [Test]
        public void Endpoints_SonLosVerticesDeLaArista()
        {
            for (int d = 0; d < RiverLayout.OwnedDirections; d++)
            {
                var coord = new HexCoord(3, -2);
                var segment = new RiverSegment(coord, d, Layout.EdgeMidpoint(coord, d), RiverLayout.YawDegrees(d));
                RiverLayout.Endpoints(segment, Layout, out PlanePoint a, out PlanePoint b);

                // El punto medio de los extremos es el punto medio de la arista y la distancia es el lado (= radio).
                Assert.AreEqual(segment.Midpoint.X, (a.X + b.X) / 2f, Tolerance);
                Assert.AreEqual(segment.Midpoint.Z, (a.Z + b.Z) / 2f, Tolerance);
                Assert.AreEqual(1f, Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Z - b.Z, 2)), Tolerance);
            }
        }

        [Test]
        public void Yaw_AlineaElEjeLargoConLaArista()
        {
            // Un giro +θ lleva +X a (cos θ, −sen θ); debe coincidir con el vector entre los vértices.
            for (int d = 0; d < RiverLayout.OwnedDirections; d++)
            {
                var coord = new HexCoord(3, -2);
                var segment = new RiverSegment(coord, d, Layout.EdgeMidpoint(coord, d), RiverLayout.YawDegrees(d));
                RiverLayout.Endpoints(segment, Layout, out PlanePoint a, out PlanePoint b);

                double yaw = RiverLayout.YawDegrees(d) * Math.PI / 180.0;
                double axisX = Math.Cos(yaw);
                double axisZ = -Math.Sin(yaw);
                double edgeX = b.X - a.X;
                double edgeZ = b.Z - a.Z;
                double cross = axisX * edgeZ - axisZ * edgeX;
                Assert.AreEqual(0.0, cross, Tolerance, $"dirección {d}: el eje y la arista deben ser paralelos");
            }
        }

        [Test]
        public void Codo120_LosExtremosCoincidenEnElVerticeComun()
        {
            var grid = new MapGrid(10, 10, "valle");
            var tile = new HexCoord(4, 4);
            RiverNetwork.SetEdge(grid, tile, 0, true); // E
            RiverNetwork.SetEdge(grid, tile, 1, true); // NE: comparte el vértice 0 con la arista E

            List<RiverSegment> segments = SegmentsOf(grid);

            Assert.AreEqual(2, segments.Count);
            Assert.AreEqual(2, CountReachingVertex(segments, Layout.Corner(tile, 0)));
        }

        [Test]
        public void Confluencia3Aristas_LosTresExtremosCoincidenEnElVertice()
        {
            var grid = new MapGrid(10, 10, "valle");
            var tile = new HexCoord(4, 4);
            RiverNetwork.SetEdge(grid, tile, 0, true);                 // T–E
            RiverNetwork.SetEdge(grid, tile, 1, true);                 // T–NE
            RiverNetwork.SetEdge(grid, tile.Neighbor(0), 2, true);     // E–NE (NW de la casilla este)

            List<RiverSegment> segments = SegmentsOf(grid);

            Assert.AreEqual(3, segments.Count);
            Assert.AreEqual(3, CountReachingVertex(segments, Layout.Corner(tile, 0)));
        }

        [Test]
        public void Cadena3Aristas_EncadenaVerticeConVertice()
        {
            // Arco E, NE, NW de una misma casilla: 3 aristas seguidas, 4 vértices; los 2 internos reciben 2 extremos.
            var grid = new MapGrid(10, 10, "valle");
            var tile = new HexCoord(4, 4);
            for (int d = 0; d < RiverLayout.OwnedDirections; d++) RiverNetwork.SetEdge(grid, tile, d, true);

            List<RiverSegment> segments = SegmentsOf(grid);

            Assert.AreEqual(3, segments.Count);
            var arrivals = new List<int>();
            for (int corner = 5; corner <= 7; corner++) // vértices 5, 0, 1 y 2 (módulo 6)
                arrivals.Add(CountReachingVertex(segments, Layout.Corner(tile, corner % 6)));
            arrivals.Add(CountReachingVertex(segments, Layout.Corner(tile, 2)));
            Assert.AreEqual(new[] { 1, 2, 2, 1 }, arrivals.ToArray());
        }
    }
}
