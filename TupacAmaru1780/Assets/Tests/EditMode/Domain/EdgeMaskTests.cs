using System;
using NUnit.Framework;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Tests.EditMode
{
    public class EdgeMaskTests
    {
        [Test]
        public void RoadMask_Vacia_NoTieneBits()
        {
            Assert.AreEqual(0, RoadMask.None.Bits);
            Assert.IsFalse(RoadMask.None.Has(0));
        }

        [Test]
        public void RoadMask_With_EnciendeYApagaUnBit()
        {
            RoadMask mask = RoadMask.None.With(0, true).With(3, true);
            Assert.AreEqual(9, mask.Bits); // TC-MAP-03: bits 0 y 3 = 0b001001
            Assert.IsTrue(mask.Has(0));
            Assert.IsTrue(mask.Has(3));
            Assert.IsFalse(mask.Has(1));
            Assert.AreEqual(8, mask.With(0, false).Bits);
        }

        [Test]
        public void RiverMask_UsaElMismoOrdenQueRoadMask()
        {
            RiverMask mask = RiverMask.None.With(2, true);
            Assert.AreEqual(4, mask.Bits);
            Assert.IsTrue(mask.Has(2));
            Assert.IsFalse(mask.With(2, false).Has(2));
        }

        [TestCase(-1)]
        [TestCase(6)]
        public void Mascaras_DireccionFueraDeRango_LanzaExcepcion(int direction)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => RoadMask.None.Has(direction));
            Assert.Throws<ArgumentOutOfRangeException>(() => RiverMask.None.With(direction, true));
        }

        [TestCase(0, 3)]
        [TestCase(1, 4)]
        [TestCase(2, 5)]
        [TestCase(3, 0)]
        [TestCase(4, 1)]
        [TestCase(5, 2)]
        public void Opposite_DevuelveLaDireccionContraria(int direction, int expected)
        {
            Assert.AreEqual(expected, HexDirections.Opposite(direction));
            Assert.AreEqual(HexCoord.Zero, HexCoord.Direction(direction) + HexCoord.Direction(expected));
        }
    }
}
