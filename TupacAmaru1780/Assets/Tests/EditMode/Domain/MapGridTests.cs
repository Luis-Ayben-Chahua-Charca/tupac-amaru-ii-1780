using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Tests.EditMode
{
    public class MapGridTests
    {
        private const string Valle = "valle";

        [Test]
        public void Tile_CapasIndependientes_CambiarElReliveNoTocaLasDemas() // TC-MAP-01
        {
            var tile = new Tile(HexCoord.Zero, Valle)
            {
                Relief = Relief.Hill,
                Cover = CoverType.Forest,
                WoodStock = Fixed4.FromUnits(30), // ejemplo de 12_QA TC-MAP-12
                Resource = new ResourceNode("maiz", Fixed4.Zero)
            };

            tile.Relief = Relief.Flat;

            Assert.AreEqual(Valle, tile.Terrain);
            Assert.AreEqual(CoverType.Forest, tile.Cover);
            Assert.AreEqual(Fixed4.FromUnits(30), tile.WoodStock);
            Assert.AreEqual("maiz", tile.Resource.Id);
            Assert.AreEqual(Relief.Flat, tile.Relief);
        }

        [Test]
        public void Tile_Nueva_TieneValoresPorDefecto()
        {
            var tile = new Tile(new HexCoord(2, 1), Valle);
            Assert.AreEqual(Relief.Flat, tile.Relief);
            Assert.AreEqual(CoverType.None, tile.Cover);
            Assert.AreEqual(RoadLevel.None, tile.Road);
            Assert.AreEqual(0, tile.RoadMask.Bits);
            Assert.AreEqual(0, tile.RiverMask.Bits);
            Assert.AreEqual(0, tile.DefenseBonus);
            Assert.IsNull(tile.Resource);
        }

        [Test]
        public void Constructor_MapaDe30Por15_Carga450Casillas() // TC-MAP-02
        {
            var grid = new MapGrid(30, 15, Valle);
            Assert.AreEqual(450, grid.Count);
            Assert.AreEqual(30, grid.Width);
            Assert.AreEqual(15, grid.Height);
        }

        [Test]
        public void TryGet_CadaCasilla_IdaYVueltaOffsetCoincide() // TC-MAP-02
        {
            var grid = new MapGrid(30, 15, Valle);
            for (int row = 0; row < 15; row++)
            for (int col = 0; col < 30; col++)
            {
                HexCoord hex = new OffsetCoord(col, row).ToHex();
                Assert.IsTrue(grid.TryGet(hex, out Tile tile), $"({col}, {row})");
                Assert.AreEqual(hex, tile.Coord);
                Assert.AreEqual(new OffsetCoord(col, row), OffsetCoord.FromHex(tile.Coord));
            }
        }

        [TestCase(-1, 0)]
        [TestCase(30, 0)]
        [TestCase(0, -1)]
        [TestCase(0, 15)]
        [TestCase(29, 15)]
        public void TryGet_FueraDelRectangulo_DevuelveFalse(int col, int row) // TC-MAP-02
        {
            var grid = new MapGrid(30, 15, Valle);
            HexCoord outside = new OffsetCoord(col, row).ToHex();
            Assert.IsFalse(grid.TryGet(outside, out Tile tile));
            Assert.IsNull(tile);
            Assert.IsFalse(grid.Contains(outside));
        }

        [Test]
        public void Get_FueraDelMapa_LanzaExcepcion()
        {
            var grid = new MapGrid(3, 3, Valle);
            Assert.Throws<ArgumentOutOfRangeException>(() => grid.Get(new HexCoord(50, 50)));
        }

        [TestCase(0, 3)]
        [TestCase(3, 0)]
        [TestCase(-1, 5)]
        public void Constructor_DimensionesInvalidas_LanzaExcepcion(int width, int height)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new MapGrid(width, height, Valle));
        }

        [Test]
        public void Constructor_TerrenoVacio_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new MapGrid(3, 3, ""));
        }
    }
}
