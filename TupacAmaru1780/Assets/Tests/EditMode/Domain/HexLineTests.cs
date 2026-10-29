using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>TC-VIS-05: HexLine incluye ambos extremos y da el mismo resultado en cada ejecución y plataforma (11_TDD §5.7).</summary>
    public class HexLineTests
    {
        [Test]
        public void Between_MismaCasilla_DevuelveSoloEsaCasilla()
        {
            IReadOnlyList<HexCoord> line = HexLine.Between(new HexCoord(2, -1), new HexCoord(2, -1));

            Assert.AreEqual(1, line.Count);
            Assert.AreEqual(new HexCoord(2, -1), line[0]);
        }

        [Test]
        public void Between_EjeDelTablero_RecorreCadaCasilla()
        {
            IReadOnlyList<HexCoord> line = HexLine.Between(new HexCoord(0, 0), new HexCoord(3, 0));

            CollectionAssert.AreEqual(
                new[] { new HexCoord(0, 0), new HexCoord(1, 0), new HexCoord(2, 0), new HexCoord(3, 0) },
                line);
        }

        [Test]
        public void Between_EmpateEnArista_SeResuelveSiempreIgual()
        {
            // (0,0) → (2,-1): el punto medio cae exactamente en la arista entre (1,0) y (1,-1). ε lo manda a (1,0).
            var from = new HexCoord(0, 0);
            var to = new HexCoord(2, -1);

            for (int repeat = 0; repeat < 5; repeat++)
                CollectionAssert.AreEqual(
                    new[] { from, new HexCoord(1, 0), to },
                    HexLine.Between(from, to));
        }

        [Test]
        public void Between_CualquierPar_IncluyeExtremosYAvanzaDeUnaEnUna()
        {
            for (int q = -6; q <= 6; q++)
            for (int r = -6; r <= 6; r++)
            {
                var from = new HexCoord(-1, 2);
                var to = new HexCoord(q, r);
                IReadOnlyList<HexCoord> line = HexLine.Between(from, to);

                Assert.AreEqual(from.DistanceTo(to) + 1, line.Count, $"{from}→{to}");
                Assert.AreEqual(from, line[0]);
                Assert.AreEqual(to, line[line.Count - 1]);
                for (int i = 1; i < line.Count; i++)
                    Assert.AreEqual(1, line[i - 1].DistanceTo(line[i]), $"{from}→{to} paso {i}");
            }
        }

        [Test]
        public void Fill_ReutilizaLaListaYLaVaciaAntes()
        {
            var buffer = new List<HexCoord> { new HexCoord(9, 9) };

            HexLine.Fill(new HexCoord(0, 0), new HexCoord(2, 0), buffer);
            HexLine.Fill(new HexCoord(0, 0), new HexCoord(1, 0), buffer);

            CollectionAssert.AreEqual(new[] { new HexCoord(0, 0), new HexCoord(1, 0) }, buffer);
        }

        [Test]
        public void Between_DosEjecuciones_DanLaMismaLinea()
        {
            var from = new HexCoord(-3, 5);
            var to = new HexCoord(4, -2);

            CollectionAssert.AreEqual(HexLine.Between(from, to), HexLine.Between(from, to));
        }
    }
}
