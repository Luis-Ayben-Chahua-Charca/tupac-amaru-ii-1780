using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Pathfinding;

namespace TupacAmaru.Tests.EditMode
{
    public class RouteProbeTests
    {
        private const int East = 0;

        private static readonly HexCoord Origin = new OffsetCoord(1, 4).ToHex();

        private static MapGrid NewGrid() => new MapGrid(30, 9, TerrainIds.Valle);

        private static HexCoord EastOf(int steps)
        {
            HexCoord result = Origin;
            for (int i = 0; i < steps; i++) result = result.Neighbor(East);
            return result;
        }

        private static RouteProbe NewProbe(MapGrid grid, bool minOneTileMove = true) =>
            new RouteProbe(grid, TestConfigBuilder.NewMovementCost(minOneTileMove: minOneTileMove));

        [Test]
        public void Measure_MismaCasilla_CeroTurnos()
        {
            RouteProbeResult result = NewProbe(NewGrid()).Measure(Origin, Origin, Fixed4.FromUnits(2));
            Assert.IsTrue(result.Found);
            Assert.AreEqual(0, result.Turns);
        }

        [TestCase(2, 6, 3)]   // valle (costo 1, 03_Balance §6.1): 2 casillas por turno → 6 casillas en 3 turnos
        [TestCase(2, 7, 4)]
        [TestCase(3, 6, 2)]
        [TestCase(3, 7, 3)]
        public void Measure_ValleLlano_CuentaLosTurnosPorElMovimiento(int movement, int tiles, int expectedTurns)
        {
            RouteProbeResult result = NewProbe(NewGrid()).Measure(Origin, EastOf(tiles), Fixed4.FromUnits(movement));
            Assert.IsTrue(result.Found);
            Assert.AreEqual(expectedTurns, result.Turns);
            Assert.AreEqual(Fixed4.FromUnits(tiles), result.TotalCost);
        }

        [Test]
        public void Measure_ElMovimientoQueSobra_SePierde() // 22-10: no pasa al turno siguiente
        {
            // Tres casillas de puna (costo 2, 03_Balance §6.1) con movimiento 3: 2 + (sobra 1, se pierde) + 2 + (sobra 1) + 2 = 3 turnos.
            // Si lo que sobra se acumulara serían 6 / 3 = 2 turnos.
            MapGrid grid = NewGrid();
            foreach (Tile tile in grid.Tiles) tile.Terrain = TerrainIds.Puna; // todo puna: no hay desvío más barato

            RouteProbeResult result = NewProbe(grid).Measure(Origin, EastOf(3), Fixed4.FromUnits(3));

            Assert.AreEqual(3, result.Turns);
        }

        [Test]
        public void Measure_ConCaminoReal_SeisCasillasPorTurnoConMovimientoTres() // 03_Balance §6.1: 0,5 por casilla
        {
            MapGrid grid = NewGrid();
            for (int i = 1; i <= 20; i++) RoadNetwork.SetRoad(grid, EastOf(i), RoadLevel.RoyalRoad);

            Assert.AreEqual(4, NewProbe(grid).Measure(Origin, EastOf(20), Fixed4.FromUnits(3)).Turns); // 20 / 6 = 3,33
            Assert.AreEqual(5, NewProbe(grid).Measure(Origin, EastOf(20), Fixed4.FromUnits(2)).Turns); // 20 / 4 = 5
        }

        [Test]
        public void Measure_MontanaConMovimientoDos_EntraConElMovimientoCompleto() // TC-MOV-15, minOneTileMove
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(1)).Relief = Relief.Mountain; // costo 3 (03_Balance §6.1) > movimiento 2

            RouteProbeResult result = NewProbe(grid).Measure(Origin, EastOf(1), Fixed4.FromUnits(2));

            Assert.IsTrue(result.Found);
            Assert.AreEqual(1, result.Turns);
        }

        [Test]
        public void Measure_MontanaConMovimientoParcialGastado_EsperaAlTurnoSiguiente() // TC-MOV-15
        {
            // Primero un valle (costo 1): queda 1 de movimiento, ya no está completo; la montaña entra al turno 2 con el completo.
            MapGrid grid = NewGrid();
            grid.Get(EastOf(2)).Relief = Relief.Mountain;

            RouteProbeResult result = NewProbe(grid).Measure(Origin, EastOf(2), Fixed4.FromUnits(2));

            Assert.IsTrue(result.Found);
            Assert.AreEqual(2, result.Turns);
        }

        [Test]
        public void Measure_ConLaReglaApagada_LaMontanaEsInalcanzableConMovimientoDos() // minOneTileMove = false
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(1)).Relief = Relief.Mountain;

            RouteProbeResult result = NewProbe(grid, minOneTileMove: false).Measure(Origin, EastOf(1), Fixed4.FromUnits(2));

            Assert.IsFalse(result.Found);
        }

        [Test]
        public void Measure_DestinoEnLaguna_NoHayRuta()
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(2)).Terrain = TerrainIds.Laguna;
            Assert.IsFalse(NewProbe(grid).Measure(Origin, EastOf(2), Fixed4.FromUnits(2)).Found);
        }

        [Test]
        public void Measure_SinMovimiento_NoHayRuta()
        {
            Assert.IsFalse(NewProbe(NewGrid()).Measure(Origin, EastOf(1), Fixed4.Zero).Found);
        }

        [Test]
        public void Measure_MovimientoNegativo_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() =>
                NewProbe(NewGrid()).Measure(Origin, EastOf(1), Fixed4.FromQuarters(-1)));
        }
    }
}
