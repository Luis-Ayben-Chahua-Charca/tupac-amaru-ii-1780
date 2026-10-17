using System;
using NUnit.Framework;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Tests.EditMode
{
    public class RoadAndRiverNetworkTests
    {
        private const string Valle = "valle";
        private const int East = 0;
        private const int West = 3;

        private static MapGrid NewGrid() => new MapGrid(5, 5, Valle);

        [Test]
        public void SetRoad_VecinasEyWConCamino_EnciendeBitsCeroYTres() // TC-MAP-03
        {
            MapGrid grid = NewGrid();
            var center = new HexCoord(2, 2);
            RoadNetwork.SetRoad(grid, center.Neighbor(East), RoadLevel.RoyalRoad);
            RoadNetwork.SetRoad(grid, center.Neighbor(West), RoadLevel.RoyalRoad);
            RoadNetwork.SetRoad(grid, center, RoadLevel.RoyalRoad);

            Assert.AreEqual(9, grid.Get(center).RoadMask.Bits); // bits 0 y 3
        }

        [Test]
        public void SetRoad_QuitarCaminoDeLaVecinaE_ActualizaAmbasCasillas() // TC-MAP-03
        {
            MapGrid grid = NewGrid();
            var center = new HexCoord(2, 2);
            HexCoord east = center.Neighbor(East);
            RoadNetwork.SetRoad(grid, center, RoadLevel.Trail);
            RoadNetwork.SetRoad(grid, east, RoadLevel.Trail);
            Assert.IsTrue(grid.Get(center).RoadMask.Has(East));
            Assert.IsTrue(grid.Get(east).RoadMask.Has(West));

            RoadNetwork.SetRoad(grid, east, RoadLevel.None);

            Assert.IsFalse(grid.Get(center).RoadMask.Has(East));
            Assert.AreEqual(0, grid.Get(east).RoadMask.Bits);
            Assert.AreEqual(RoadLevel.None, grid.Get(east).Road);
        }

        [Test]
        public void SetRoad_CasillaAisladaConCamino_NoTieneBits()
        {
            MapGrid grid = NewGrid();
            RoadNetwork.SetRoad(grid, new HexCoord(2, 2), RoadLevel.Trail);
            Assert.AreEqual(0, grid.Get(new HexCoord(2, 2)).RoadMask.Bits);
        }

        [Test]
        public void SetRoad_BordeDelMapa_IgnoraVecinasFueraDelRectangulo()
        {
            MapGrid grid = NewGrid();
            HexCoord corner = new OffsetCoord(0, 0).ToHex();
            RoadNetwork.SetRoad(grid, corner, RoadLevel.Trail);
            Assert.AreEqual(RoadLevel.Trail, grid.Get(corner).Road);
        }

        [Test]
        public void SetRiverEdge_EnciendeElBitEnAyEnB() // TC-MAP-15, primera mitad
        {
            MapGrid grid = NewGrid();
            var a = new HexCoord(2, 2);
            HexCoord b = a.Neighbor(East);

            RiverNetwork.SetEdge(grid, a, East, true);

            Assert.IsTrue(grid.Get(a).RiverMask.Has(East));
            Assert.IsTrue(grid.Get(b).RiverMask.Has(West));
        }

        [Test]
        public void SetRiverEdge_Quitar_ApagaAmbosBits() // TC-MAP-15
        {
            MapGrid grid = NewGrid();
            var a = new HexCoord(2, 2);
            HexCoord b = a.Neighbor(East);
            RiverNetwork.SetEdge(grid, a, East, true);

            RiverNetwork.SetEdge(grid, b, West, false);

            Assert.AreEqual(0, grid.Get(a).RiverMask.Bits);
            Assert.AreEqual(0, grid.Get(b).RiverMask.Bits);
        }

        [Test]
        public void SetRiverEdge_ConservaElTerrenoDeLasCasillas() // TC-MAP-15
        {
            MapGrid grid = NewGrid();
            var a = new HexCoord(2, 2);
            RiverNetwork.SetEdge(grid, a, East, true);
            Assert.AreEqual(Valle, grid.Get(a).Terrain);
            Assert.AreEqual(Valle, grid.Get(a.Neighbor(East)).Terrain);
        }

        [Test]
        public void SetRiverEdge_AristaConVecinaFueraDelMapa_LanzaExcepcion()
        {
            MapGrid grid = NewGrid();
            HexCoord corner = new OffsetCoord(0, 0).ToHex();
            Assert.Throws<ArgumentException>(() => RiverNetwork.SetEdge(grid, corner, West, true));
        }
    }
}
