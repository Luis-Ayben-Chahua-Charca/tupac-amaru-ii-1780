using System;
using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Pathfinding;

namespace TupacAmaru.Tests.EditMode
{
    public class AStarPathfinderTests
    {
        private const int East = 0;
        private const int NorthEast = 1;
        private const int SouthEast = 5;

        private static readonly HexCoord Origin = new OffsetCoord(2, 4).ToHex();

        private sealed class TestConstraints : IPathConstraints
        {
            public readonly HashSet<HexCoord> Blocked = new HashSet<HexCoord>();      // no se puede entrar (enemigo visible)
            public readonly HashSet<HexCoord> CannotEnd = new HashSet<HexCoord>();    // se atraviesa pero no se termina (aliado)

            public bool CanEnter(HexCoord coord) => !Blocked.Contains(coord);

            public bool CanEndAt(HexCoord coord) => !CannotEnd.Contains(coord);
        }

        private static MapGrid NewGrid() => new MapGrid(11, 9, TerrainIds.Valle);

        private static AStarPathfinder NewPathfinder(MapGrid grid) =>
            new AStarPathfinder(grid, TestConfigBuilder.NewMovementCost());

        /// <summary>Casilla a la que se llega desde <paramref name="from"/> siguiendo las direcciones dadas.</summary>
        private static HexCoord Walk(HexCoord from, params int[] directions)
        {
            foreach (int direction in directions) from = from.Neighbor(direction);
            return from;
        }

        private static HexCoord EastOf(int steps)
        {
            HexCoord result = Origin;
            for (int i = 0; i < steps; i++) result = result.Neighbor(East);
            return result;
        }

        [Test]
        public void FindPath_TresCasillasDeValleLlano_CuestaTres() // TC-MOV-01
        {
            MapGrid grid = NewGrid();
            PathResult path = NewPathfinder(grid).FindPath(Origin, EastOf(3));

            Assert.IsTrue(path.Found);
            Assert.AreEqual(Fixed4.FromUnits(3), path.TotalCost);
            Assert.AreEqual(4, path.Steps.Count);
            Assert.AreEqual(Origin, path.Steps[0]);
            Assert.AreEqual(EastOf(3), path.Steps[3]);
        }

        [Test]
        public void FindPath_PorCaminoReal_CuestaMedioPorCasilla() // TC-MOV-02
        {
            MapGrid grid = NewGrid();
            for (int i = 1; i <= 3; i++) RoadNetwork.SetRoad(grid, EastOf(i), RoadLevel.RoyalRoad);

            PathResult path = NewPathfinder(grid).FindPath(Origin, EastOf(3));

            Assert.AreEqual(Fixed4.FromQuarters(6), path.TotalCost); // 3 × 0,5
        }

        [Test]
        public void FindPath_DestinoEnLaguna_NoHayRuta() // TC-MOV-03
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(2)).Terrain = TerrainIds.Laguna;

            PathResult path = NewPathfinder(grid).FindPath(Origin, EastOf(2));

            Assert.IsFalse(path.Found);
            Assert.AreEqual(0, path.Steps.Count);
            Assert.AreEqual(Fixed4.Zero, path.TotalCost);
        }

        [Test]
        public void FindPath_LagunaEnElCamino_LaRodea() // TC-MOV-03
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(1)).Terrain = TerrainIds.Laguna;

            PathResult path = NewPathfinder(grid).FindPath(Origin, EastOf(2));

            Assert.IsTrue(path.Found);
            Assert.AreEqual(Fixed4.FromUnits(3), path.TotalCost); // rodeo de 3 casillas planas
            CollectionAssert.DoesNotContain(path.Steps, EastOf(1));
        }

        [Test]
        public void FindPath_ConCaminoMasBaratoPorUnDesvio_ElegiraElDesvio() // TC-MOV-09
        {
            // Directo por valle: 4 casillas × 1 = 4. Desvío por camino real: NE, E, E, E, SE = 5 casillas × 0,5 = 2,5.
            MapGrid grid = NewGrid();
            HexCoord destination = EastOf(4);
            HexCoord[] detour =
            {
                Walk(Origin, NorthEast),
                Walk(Origin, NorthEast, East),
                Walk(Origin, NorthEast, East, East),
                Walk(Origin, NorthEast, East, East, East),
                destination
            };
            foreach (HexCoord tile in detour) RoadNetwork.SetRoad(grid, tile, RoadLevel.RoyalRoad);

            PathResult path = NewPathfinder(grid).FindPath(Origin, destination);

            Assert.AreEqual(Fixed4.FromQuarters(10), path.TotalCost);
            Assert.AreEqual(6, path.Steps.Count);
            CollectionAssert.Contains(path.Steps, Walk(Origin, NorthEast, East));
            CollectionAssert.DoesNotContain(path.Steps, EastOf(2));
        }

        [Test]
        public void FindPath_CruzandoUnRio_ElegiraElPuenteSiEsMasBarato() // TC-MOV-12
        {
            // Un río corta el paso: sin camino cuesta 1 + 1 = 2; por camino real unido en ambas casillas, 0,5.
            MapGrid grid = NewGrid();
            HexCoord across = EastOf(1);
            RiverNetwork.SetEdge(grid, Origin, East, true);
            Assert.AreEqual(Fixed4.FromUnits(2), NewPathfinder(grid).FindPath(Origin, across).TotalCost);

            RoadNetwork.SetRoad(grid, Origin, RoadLevel.RoyalRoad);
            RoadNetwork.SetRoad(grid, across, RoadLevel.RoyalRoad);
            Assert.AreEqual(Fixed4.Half, NewPathfinder(grid).FindPath(Origin, across).TotalCost);
        }

        [Test]
        public void FindPath_MismaCasilla_RutaDeUnPasoSinCosto()
        {
            PathResult path = NewPathfinder(NewGrid()).FindPath(Origin, Origin);
            Assert.IsTrue(path.Found);
            Assert.AreEqual(1, path.Steps.Count);
            Assert.AreEqual(Fixed4.Zero, path.TotalCost);
        }

        [Test]
        public void FindPath_FueraDelMapa_LanzaExcepcion()
        {
            AStarPathfinder pathfinder = NewPathfinder(NewGrid());
            Assert.Throws<ArgumentException>(() => pathfinder.FindPath(Origin, new HexCoord(99, 99)));
            Assert.Throws<ArgumentException>(() => pathfinder.FindPath(new HexCoord(99, 99), Origin));
        }

        [Test]
        public void FindPath_DestinoRodeadoDeLaguna_NoHayRuta()
        {
            MapGrid grid = NewGrid();
            HexCoord island = EastOf(3);
            for (int d = 0; d < HexDirections.Count; d++) grid.Get(island.Neighbor(d)).Terrain = TerrainIds.Laguna;

            Assert.IsFalse(NewPathfinder(grid).FindPath(Origin, island).Found);
        }

        [Test]
        public void FindPath_ConEnemigoEnElCamino_LoRodea() // restricciones de paso (I23, lo implementa US-05)
        {
            MapGrid grid = NewGrid();
            var constraints = new TestConstraints();
            constraints.Blocked.Add(EastOf(1));

            PathResult path = NewPathfinder(grid).FindPath(Origin, EastOf(2), constraints);

            Assert.IsTrue(path.Found);
            CollectionAssert.DoesNotContain(path.Steps, EastOf(1));
        }

        [Test]
        public void FindPath_ConAliadoEnElCamino_LoAtraviesaSiBaraTodo()
        {
            MapGrid grid = NewGrid();
            var constraints = new TestConstraints();
            constraints.CannotEnd.Add(EastOf(1)); // aliado: se atraviesa, no se termina ahí
            RoadNetwork.SetRoad(grid, EastOf(1), RoadLevel.RoyalRoad);

            PathResult path = NewPathfinder(grid).FindPath(Origin, EastOf(2), constraints);

            Assert.IsTrue(path.Found);
            CollectionAssert.Contains(path.Steps, EastOf(1));
        }

        [Test]
        public void FindPath_DestinoOcupadoPorAliado_NoHayRuta()
        {
            var constraints = new TestConstraints();
            constraints.CannotEnd.Add(EastOf(2));
            Assert.IsFalse(NewPathfinder(NewGrid()).FindPath(Origin, EastOf(2), constraints).Found);
        }

        [Test]
        public void FindPath_DestinoBloqueado_NoHayRuta()
        {
            var constraints = new TestConstraints();
            constraints.Blocked.Add(EastOf(2));
            Assert.IsFalse(NewPathfinder(NewGrid()).FindPath(Origin, EastOf(2), constraints).Found);
        }

        [Test]
        public void FindPath_MismaConsultaDosVeces_DaLaMismaRuta() // desempate determinista
        {
            MapGrid grid = NewGrid();
            HexCoord destination = Walk(Origin, East, East, NorthEast, NorthEast); // varias rutas del mismo costo
            AStarPathfinder first = NewPathfinder(grid);

            HexCoord[] expected = Copy(first.FindPath(Origin, destination).Steps);
            CollectionAssert.AreEqual(expected, Copy(first.FindPath(Origin, destination).Steps));
            CollectionAssert.AreEqual(expected, Copy(NewPathfinder(grid).FindPath(Origin, destination).Steps));
        }

        [Test]
        public void FindPath_ReutilizaElResultadoEntreConsultas()
        {
            AStarPathfinder pathfinder = NewPathfinder(NewGrid());
            PathResult first = pathfinder.FindPath(Origin, EastOf(2));
            PathResult second = pathfinder.FindPath(Origin, EastOf(3));
            Assert.AreSame(first, second);
            Assert.AreEqual(4, second.Steps.Count);
        }

#if !UNITY_5_3_OR_NEWER
        // Solo con dotnet test: GC.GetAllocatedBytesForCurrentThread no es fiable en Mono (Unity devuelve 0),
        // así que esta prueba se compila fuera del Test Runner. La CI (domain-tests) la ejecuta en cada PR.
        [Test]
        public void FindPath_ConsultasRepetidas_NoAsignanMemoria() // colecciones reutilizadas (US-03)
        {
            MapGrid grid = NewGrid();
            AStarPathfinder pathfinder = NewPathfinder(grid);
            HexCoord destination = Walk(Origin, East, East, East, SouthEast, SouthEast);
            for (int i = 0; i < 50; i++) pathfinder.FindPath(Origin, destination); // calentamiento

            long start = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 100; i++) pathfinder.FindPath(Origin, destination);
            long allocated = GC.GetAllocatedBytesForCurrentThread() - start;

            Assert.AreEqual(0, allocated);
        }
#endif

        [Test]
        public void Reachable_ValleLlano_IncluyeElPresupuestoExactoYExcluyeLoQueLoSupera() // TC-MOV-10, TC-MOV-04
        {
            MapGrid grid = NewGrid();
            ReachableSet reachable = NewPathfinder(grid).Reachable(Origin, Fixed4.FromUnits(3));

            Assert.IsTrue(reachable.TryGetCost(EastOf(3), out Fixed4 exact));
            Assert.AreEqual(Fixed4.FromUnits(3), exact);          // costo igual al presupuesto: llega, queda 0
            Assert.IsFalse(reachable.Contains(EastOf(4)));         // costo 4 > 3: no aparece
            for (int i = 0; i < reachable.Count; i++)
                Assert.LessOrEqual(reachable.CostAt(i).Quarters, Fixed4.FromUnits(3).Quarters);
        }

        [Test]
        public void Reachable_ExcluyeElOrigen()
        {
            ReachableSet reachable = NewPathfinder(NewGrid()).Reachable(Origin, Fixed4.FromUnits(2));
            Assert.IsFalse(reachable.Contains(Origin));
        }

        [Test]
        public void Reachable_SeisCasillasPorCaminoRealConTresDePresupuesto() // 03_Balance §6.1: 0,5 por casilla
        {
            MapGrid grid = NewGrid();
            for (int i = 1; i <= 7; i++) RoadNetwork.SetRoad(grid, EastOf(i), RoadLevel.RoyalRoad);

            ReachableSet reachable = NewPathfinder(grid).Reachable(Origin, Fixed4.FromUnits(3));

            Assert.IsTrue(reachable.Contains(EastOf(6)));
            Assert.IsFalse(reachable.Contains(EastOf(7)));
        }

        [Test]
        public void Reachable_NoAtraviesaLaLaguna() // TC-MOV-03
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(1)).Terrain = TerrainIds.Laguna;
            ReachableSet reachable = NewPathfinder(grid).Reachable(Origin, Fixed4.FromUnits(1));
            Assert.IsFalse(reachable.Contains(EastOf(1)));
        }

        [Test]
        public void Reachable_ConAliado_SeAtraviesaPeroNoSeListaComoDestino()
        {
            var constraints = new TestConstraints();
            constraints.CannotEnd.Add(EastOf(1));

            ReachableSet reachable = NewPathfinder(NewGrid()).Reachable(Origin, Fixed4.FromUnits(2), constraints);

            Assert.IsFalse(reachable.Contains(EastOf(1)));
            Assert.IsTrue(reachable.Contains(EastOf(2)));
        }

        [Test]
        public void Reachable_ConEnemigoVisible_NoSeAtraviesa()
        {
            var constraints = new TestConstraints();
            constraints.Blocked.Add(EastOf(1));

            ReachableSet reachable = NewPathfinder(NewGrid()).Reachable(Origin, Fixed4.One, constraints);

            Assert.IsFalse(reachable.Contains(EastOf(1)));
        }

        [Test]
        public void Reachable_PresupuestoCero_NoDevuelveNada()
        {
            Assert.AreEqual(0, NewPathfinder(NewGrid()).Reachable(Origin, Fixed4.Zero).Count);
        }

        [Test]
        public void Reachable_PresupuestoNegativo_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() =>
                NewPathfinder(NewGrid()).Reachable(Origin, Fixed4.FromQuarters(-1)));
        }

        [Test]
        public void Reachable_ReutilizaElResultadoEntreConsultas()
        {
            AStarPathfinder pathfinder = NewPathfinder(NewGrid());
            ReachableSet first = pathfinder.Reachable(Origin, Fixed4.FromUnits(2));
            int firstCount = first.Count;
            ReachableSet second = pathfinder.Reachable(Origin, Fixed4.FromUnits(1));

            Assert.AreSame(first, second);
            Assert.Less(second.Count, firstCount);
        }

        [Test]
        public void MapaAleatorio_FindPathYReachable_CoincidenEnCostoYLaRutaCuestaLoQueDice() // optimalidad y "previsualizada = ejecutada"
        {
            const int seed = 20261021; // semilla fija de la prueba
            MapGrid grid = RandomGrid(seed);
            MovementCost cost = TestConfigBuilder.NewMovementCost();
            var pathfinder = new AStarPathfinder(grid, cost);
            HexCoord origin = FirstPassable(grid);

            var reach = new Dictionary<HexCoord, Fixed4>();
            ReachableSet reachable = pathfinder.Reachable(origin, Fixed4.FromUnits(10000));
            for (int i = 0; i < reachable.Count; i++) reach[reachable.CoordAt(i)] = reachable.CostAt(i);
            Assert.Greater(reach.Count, 10);

            foreach (Tile tile in grid.Tiles)
            {
                if (tile.Coord == origin) continue;
                PathResult path = pathfinder.FindPath(origin, tile.Coord);
                if (reach.TryGetValue(tile.Coord, out Fixed4 dijkstraCost))
                {
                    Assert.IsTrue(path.Found, tile.Coord.ToString());
                    Assert.AreEqual(dijkstraCost, path.TotalCost, tile.Coord.ToString());
                    Assert.AreEqual(path.TotalCost, CostOfSteps(grid, cost, path.Steps), tile.Coord.ToString());
                }
                else
                {
                    Assert.IsFalse(path.Found, tile.Coord.ToString());
                }
            }
        }

        [Test]
        public void Reachable_MovimientoCompletoJuntoAMontana_PuedeEntrarYQuedaEnCero() // TC-MOV-15
        {
            // Movimiento 2 y montaña de costo 3 (03_Balance §6.1): sin la regla nunca podría entrar.
            MapGrid grid = NewGrid();
            HexCoord mountain = EastOf(1);
            grid.Get(mountain).Relief = Relief.Mountain;

            ReachableSet reachable = NewPathfinder(grid).Reachable(
                Origin, Fixed4.FromUnits(2), hasFullMovement: true);

            Assert.IsTrue(reachable.TryGetCost(mountain, out Fixed4 spent));
            Assert.AreEqual(Fixed4.FromUnits(2), spent); // gasta todo el movimiento
        }

        [Test]
        public void Reachable_MovimientoYaGastado_LaMontanaNoAparece() // TC-MOV-15
        {
            MapGrid grid = NewGrid();
            HexCoord mountain = EastOf(1);
            grid.Get(mountain).Relief = Relief.Mountain;

            ReachableSet reachable = NewPathfinder(grid).Reachable(
                Origin, Fixed4.FromUnits(2), hasFullMovement: false);

            Assert.IsFalse(reachable.Contains(mountain));
        }

        [Test]
        public void Reachable_ConLaReglaApagada_LaMontanaNoAparece() // minOneTileMove = false
        {
            MapGrid grid = NewGrid();
            HexCoord mountain = EastOf(1);
            grid.Get(mountain).Relief = Relief.Mountain;
            var pathfinder = new AStarPathfinder(grid, TestConfigBuilder.NewMovementCost(minOneTileMove: false));

            Assert.IsFalse(pathfinder.Reachable(Origin, Fixed4.FromUnits(2), hasFullMovement: true).Contains(mountain));
        }

        [Test]
        public void Reachable_MontanaDeCostoTresConMovimientoTres_EntraNormalmente() // costo dentro del presupuesto: sin regla especial
        {
            MapGrid grid = NewGrid();
            HexCoord mountain = EastOf(1);
            grid.Get(mountain).Relief = Relief.Mountain;

            ReachableSet reachable = NewPathfinder(grid).Reachable(
                Origin, Fixed4.FromUnits(3), hasFullMovement: true);

            Assert.IsTrue(reachable.TryGetCost(mountain, out Fixed4 cost));
            Assert.AreEqual(Fixed4.FromUnits(3), cost);
        }

        [Test]
        public void Reachable_MovimientoCompleto_NoSeSaltaLoIntransitableNiLasRestricciones() // TC-MOV-15
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(1)).Terrain = TerrainIds.Laguna;
            HexCoord enemy = Walk(Origin, NorthEast);
            HexCoord ally = Walk(Origin, SouthEast);
            grid.Get(enemy).Relief = Relief.Mountain;
            grid.Get(ally).Relief = Relief.Mountain;
            var constraints = new TestConstraints();
            constraints.Blocked.Add(enemy);
            constraints.CannotEnd.Add(ally);

            ReachableSet reachable = NewPathfinder(grid).Reachable(
                Origin, Fixed4.FromUnits(2), constraints, hasFullMovement: true);

            Assert.IsFalse(reachable.Contains(EastOf(1))); // laguna
            Assert.IsFalse(reachable.Contains(enemy));     // enemigo visible
            Assert.IsFalse(reachable.Contains(ally));      // aliado: no se termina ahí
        }

        [Test]
        public void Reachable_MovimientoCompleto_NoLlegaMasAllaDeLaVecinaCara() // gasta todo al entrar
        {
            MapGrid grid = NewGrid();
            HexCoord mountain = EastOf(1);
            grid.Get(mountain).Relief = Relief.Mountain;
            // Rodea la montaña de lagunas para que solo se pueda seguir a través de ella.
            for (int d = 0; d < HexDirections.Count; d++)
            {
                HexCoord around = mountain.Neighbor(d);
                if (around != Origin) grid.Get(around).Terrain = TerrainIds.Laguna;
            }

            ReachableSet reachable = NewPathfinder(grid).Reachable(
                Origin, Fixed4.FromUnits(2), hasFullMovement: true);

            Assert.IsFalse(reachable.Contains(EastOf(2)));
        }

        // ---------- ayudas ----------

        private static HexCoord[] Copy(IReadOnlyList<HexCoord> steps)
        {
            var copy = new HexCoord[steps.Count];
            for (int i = 0; i < copy.Length; i++) copy[i] = steps[i];
            return copy;
        }

        private static Fixed4 CostOfSteps(MapGrid grid, MovementCost cost, IReadOnlyList<HexCoord> steps)
        {
            Fixed4 total = Fixed4.Zero;
            for (int i = 1; i < steps.Count; i++)
            {
                int direction = DirectionBetween(steps[i - 1], steps[i]);
                Assert.IsTrue(cost.TryGetEnterCost(grid.Get(steps[i - 1]), direction, grid.Get(steps[i]), out Fixed4 step));
                total += step;
            }
            return total;
        }

        private static int DirectionBetween(HexCoord a, HexCoord b)
        {
            for (int d = 0; d < HexDirections.Count; d++)
                if (a.Neighbor(d) == b) return d;
            throw new InvalidOperationException($"{a} y {b} no son vecinas.");
        }

        private static HexCoord FirstPassable(MapGrid grid)
        {
            foreach (Tile tile in grid.Tiles)
                if (tile.Terrain != TerrainIds.Laguna) return tile.Coord;
            throw new InvalidOperationException("El mapa no tiene casillas transitables.");
        }

        private static MapGrid RandomGrid(int seed)
        {
            var random = new Random(seed);
            var grid = new MapGrid(14, 12, TerrainIds.Valle);
            string[] terrains = { TerrainIds.Valle, TerrainIds.Pradera, TerrainIds.Puna, TerrainIds.Ciudad };

            foreach (Tile tile in grid.Tiles)
            {
                tile.Terrain = random.Next(100) < 12 ? TerrainIds.Laguna : terrains[random.Next(terrains.Length)];
                tile.Relief = (Relief)random.Next(3);
                tile.Cover = random.Next(100) < 15 ? CoverType.Forest : CoverType.None;
            }
            foreach (Tile tile in grid.Tiles)
            {
                int roll = random.Next(100);
                if (roll < 20) RoadNetwork.SetRoad(grid, tile.Coord, RoadLevel.RoyalRoad);
                else if (roll < 35) RoadNetwork.SetRoad(grid, tile.Coord, RoadLevel.Trail);

                int direction = random.Next(HexDirections.Count);
                if (random.Next(100) < 10 && grid.Contains(tile.Coord.Neighbor(direction)))
                    RiverNetwork.SetEdge(grid, tile.Coord, direction, true);
            }
            return grid;
        }
    }
}
