using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Visión por relieve (US-06; 11_TDD §5.7, 03_Balance §6.1 y §6.3): radio, bloqueo de la montaña y quien ve por encima.
    /// Cubre TC-VIS-01…04 y TC-VIS-06. Reglas: colina +1, montaña +2 y ve por encima; solo la montaña bloquea.
    /// </summary>
    public class VisionCalculatorTests
    {
        private static readonly HexCoord Origin = new OffsetCoord(10, 7).ToHex();
        private const int East = 0;

        private static HexCoord EastOf(int steps)
        {
            HexCoord result = Origin;
            for (int i = 0; i < steps; i++) result = result.Neighbor(East);
            return result;
        }

        private static MapGrid NewGrid() => new MapGrid(21, 15, TerrainIds.Valle);

        private static VisionCalculator NewCalculator(MapGrid grid) =>
            new VisionCalculator(grid, new VisionRules(TestConfigBuilder.Reliefs()));

        private static void Raise(MapGrid grid, HexCoord coord, Relief relief) => grid.Get(coord).Relief = relief;

        // ---------- TC-VIS-01: plano, sin obstáculos ----------

        [Test]
        public void Collect_EnPlanoSinObstaculos_VeTodoLoQueEstaAlRadio() // TC-VIS-01
        {
            VisionCalculator calculator = NewCalculator(NewGrid());
            var seen = new List<HexCoord>();

            calculator.Collect(Origin, 3, seen);

            Assert.AreEqual(37, seen.Count); // hexágono de radio r tiene 1 + 3·r·(r+1) casillas; con r = 3, 37
            Assert.IsTrue(seen.All(c => c.DistanceTo(Origin) <= 3));
            Assert.IsTrue(seen.Contains(Origin));
            Assert.IsFalse(calculator.CanSee(Origin, 3, EastOf(4))); // un paso más allá del radio
        }

        [Test]
        public void Collect_VisionCero_SoloVeSuPropiaCasilla()
        {
            var seen = new List<HexCoord>();

            NewCalculator(NewGrid()).Collect(Origin, 0, seen);

            CollectionAssert.AreEqual(new[] { Origin }, seen);
        }

        [Test]
        public void Collect_CercaDelBorde_NoIncluyeCasillasFueraDelMapa()
        {
            MapGrid grid = NewGrid();
            HexCoord corner = new OffsetCoord(0, 0).ToHex();
            var seen = new List<HexCoord>();

            NewCalculator(grid).Collect(corner, 4, seen);

            Assert.IsTrue(seen.All(grid.Contains));
            Assert.IsTrue(seen.Count < 61); // un hexágono de radio 4 completo tendría 61
        }

        // ---------- TC-VIS-02: la montaña bloquea a quien está en el plano ----------

        [Test]
        public void CanSee_MontanaEntreObservadorYObjetivo_NoVeElObjetivo() // TC-VIS-02
        {
            MapGrid grid = NewGrid();
            Raise(grid, EastOf(1), Relief.Mountain);
            VisionCalculator calculator = NewCalculator(grid);

            Assert.IsFalse(calculator.CanSee(Origin, 5, EastOf(2)));
            Assert.IsFalse(calculator.CanSee(Origin, 5, EastOf(3)));
        }

        [Test]
        public void CanSee_LaCasillaDeMontana_SiSeVe() // TC-VIS-02
        {
            MapGrid grid = NewGrid();
            Raise(grid, EastOf(1), Relief.Mountain);

            Assert.IsTrue(NewCalculator(grid).CanSee(Origin, 5, EastOf(1)));
        }

        // ---------- TC-VIS-03: observador en montaña ----------

        [Test]
        public void RadiusAt_EnMontana_SumaDos() // TC-VIS-03
        {
            MapGrid grid = NewGrid();
            Raise(grid, Origin, Relief.Mountain);

            Assert.AreEqual(5, NewCalculator(grid).RadiusAt(Origin, 3));
        }

        [Test]
        public void CanSee_DesdeLaMontana_VeAlRadioMasDosYPorEncimaDeOtrasMontanas() // TC-VIS-03
        {
            MapGrid grid = NewGrid();
            Raise(grid, Origin, Relief.Mountain);
            Raise(grid, EastOf(1), Relief.Mountain);
            Raise(grid, EastOf(2), Relief.Mountain);
            VisionCalculator calculator = NewCalculator(grid);

            Assert.IsTrue(calculator.CanSee(Origin, 3, EastOf(3)), "ve por encima de las montañas intermedias");
            Assert.IsTrue(calculator.CanSee(Origin, 3, EastOf(5)), "radio 3 + 2");
            Assert.IsFalse(calculator.CanSee(Origin, 3, EastOf(6)), "un paso más allá del radio");
        }

        // ---------- TC-VIS-04: observador en colina ----------

        [Test]
        public void RadiusAt_EnColina_SumaUno() // TC-VIS-04
        {
            MapGrid grid = NewGrid();
            Raise(grid, Origin, Relief.Hill);

            Assert.AreEqual(4, NewCalculator(grid).RadiusAt(Origin, 3));
        }

        [Test]
        public void CanSee_DesdeColinaConColinaIntermedia_LaColinaNoBloquea() // TC-VIS-04
        {
            MapGrid grid = NewGrid();
            Raise(grid, Origin, Relief.Hill);
            Raise(grid, EastOf(1), Relief.Hill);
            VisionCalculator calculator = NewCalculator(grid);

            Assert.IsTrue(calculator.CanSee(Origin, 3, EastOf(4)), "radio 3 + 1 con una colina en medio");
            Assert.IsFalse(calculator.CanSee(Origin, 3, EastOf(5)));
        }

        [Test]
        public void CanSee_DesdePlanoConColinaIntermedia_LaColinaNoBloquea() // TC-VIS-04
        {
            MapGrid grid = NewGrid();
            Raise(grid, EastOf(1), Relief.Hill);

            Assert.IsTrue(NewCalculator(grid).CanSee(Origin, 3, EastOf(3)));
        }

        // ---------- TC-VIS-06: la colina no ve por encima de la montaña ----------

        [Test]
        public void CanSee_DesdeColinaConMontanaIntermedia_EstaBloqueado() // TC-VIS-06
        {
            MapGrid grid = NewGrid();
            Raise(grid, Origin, Relief.Hill);
            Raise(grid, EastOf(1), Relief.Mountain);

            Assert.IsFalse(NewCalculator(grid).CanSee(Origin, 3, EastOf(3)));
        }

        // ---------- consistencia ----------

        [Test]
        public void Collect_CoincideConCanSee()
        {
            MapGrid grid = NewGrid();
            Raise(grid, EastOf(1), Relief.Mountain);
            Raise(grid, Origin.Neighbor(2), Relief.Mountain);
            VisionCalculator calculator = NewCalculator(grid);
            var seen = new List<HexCoord>();

            calculator.Collect(Origin, 4, seen);

            foreach (Tile tile in grid.Tiles)
                Assert.AreEqual(calculator.CanSee(Origin, 4, tile.Coord), seen.Contains(tile.Coord), tile.Coord.ToString());
        }

        [Test]
        public void Collect_MismaConsultaDosVeces_DaLoMismo()
        {
            MapGrid grid = NewGrid();
            Raise(grid, EastOf(2), Relief.Mountain);
            VisionCalculator calculator = NewCalculator(grid);
            var first = new List<HexCoord>();
            var second = new List<HexCoord>();

            calculator.Collect(Origin, 5, first);
            calculator.Collect(Origin, 5, second);

            CollectionAssert.AreEqual(first, second);
        }

        [Test]
        public void RadiusAt_VisionNegativa_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => NewCalculator(NewGrid()).RadiusAt(Origin, -1));
        }

        [Test]
        public void VisionRules_RelieveSinReglas_Lanza()
        {
            var rules = new VisionRules(new[] { TestConfigBuilder.Reliefs()[0] });

            Assert.Throws<ArgumentException>(() => rules.Blocks(Relief.Mountain));
        }

        [Test]
        public void ReliefRules_BonoDeVisionNegativo_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new ReliefRules(Relief.Hill, true, false, MoveMode.Add, TupacAmaru.Domain.Common.Fixed4.One, -1, false, false));
        }
    }
}
