using NUnit.Framework;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Tests.EditMode
{
    public class OffsetCoordTests
    {
        [Test]
        public void ToHex_FilaPar_NoDesplazaLaColumna()
        {
            // odd-r: en filas pares q = col - row/2
            Assert.AreEqual(new HexCoord(3, 2), new OffsetCoord(4, 2).ToHex());
        }

        [Test]
        public void ToHex_FilaImpar_DesplazaMediaCasilla()
        {
            // odd-r: en filas impares q = col - (row-1)/2
            Assert.AreEqual(new HexCoord(3, 3), new OffsetCoord(4, 3).ToHex());
        }

        [Test]
        public void FromHex_Origen_EsColumnaCeroFilaCero()
        {
            Assert.AreEqual(new OffsetCoord(0, 0), OffsetCoord.FromHex(HexCoord.Zero));
        }

        [Test]
        public void IdaYVuelta_RangoConNegativos_EsExacta()
        {
            for (int row = -5; row <= 5; row++)
            for (int col = -5; col <= 5; col++)
            {
                var offset = new OffsetCoord(col, row);
                Assert.AreEqual(offset, OffsetCoord.FromHex(offset.ToHex()), $"({col}, {row})");
            }
        }
    }
}
