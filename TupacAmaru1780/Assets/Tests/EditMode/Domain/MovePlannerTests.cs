using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Planificador de movimiento (US-05): la ruta, el costo y la razón de rechazo que usan la previsualización y la
    /// ejecución. Cubre TC-MOV-01/03/04/10 (presupuesto), TC-MOV-09 (ruta más barata), TC-MOV-13 (aliado, enemigo, I23)
    /// y TC-MOV-15 (<c>minOneTileMove</c>). El comunero tiene movimiento 3 (03_Balance §4.1).
    /// </summary>
    public class MovePlannerTests
    {
        private static readonly HexCoord Origin = new OffsetCoord(2, 4).ToHex();
        private const int East = 0;
        private const int NorthEast = 1;

        private sealed class SetVisibility : IVisibilityQuery
        {
            public readonly HashSet<HexCoord> Hidden = new HashSet<HexCoord>();

            public bool IsVisibleTo(Faction observer, HexCoord coord) => !Hidden.Contains(coord);
        }

        private static HexCoord EastOf(int steps)
        {
            HexCoord result = Origin;
            for (int i = 0; i < steps; i++) result = result.Neighbor(East);
            return result;
        }

        private static MapGrid NewGrid() => new MapGrid(11, 9, TerrainIds.Valle);

        private static UnitRoster NewRoster() => new UnitRoster(UnitTestCatalog.Build());

        private static MovePlanner NewPlanner(MapGrid grid, UnitRoster roster, IVisibilityQuery visibility = null, bool minOneTileMove = true) =>
            new MovePlanner(grid, TestConfigBuilder.NewMovementCost(null, minOneTileMove), roster, visibility);

        private static Unit Add(UnitRoster roster, string definitionId, HexCoord position)
        {
            ValidationResult result = roster.TryAdd(definitionId, position, out Unit unit);
            Assert.IsTrue(result.IsValid, result.ToString());
            return unit;
        }

        private static Unit AddComunero(UnitRoster roster, HexCoord position) => Add(roster, UnitIds.Comunero, position);

        // ---------- presupuesto (TC-MOV-01, 04, 10) ----------

        [Test]
        public void Plan_TresCasillasDeValleLlano_CuestaTresYDejaElMovimientoEnCero() // TC-MOV-01 y TC-MOV-10
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);

            MovePlan plan = NewPlanner(NewGrid(), roster).Plan(unit, EastOf(3));

            Assert.IsTrue(plan.IsValid, plan.ReasonKey);
            Assert.AreEqual(Fixed4.FromUnits(3), plan.PathCost);
            Assert.AreEqual(Fixed4.FromUnits(3), plan.Spent);
            Assert.AreEqual(Fixed4.Zero, plan.MovementAfter); // presupuesto exacto
            Assert.AreEqual(4, plan.Path.Count);
            Assert.AreEqual(Origin, plan.Path[0]);
            Assert.AreEqual(EastOf(3), plan.Path[3]);
        }

        [Test]
        public void Plan_DestinoMasCaroQueElMovimiento_EsRechazadoFueraDeAlcance() // TC-MOV-04
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);

            MovePlan plan = NewPlanner(NewGrid(), roster).Plan(unit, EastOf(4));

            Assert.IsFalse(plan.IsValid);
            Assert.AreEqual(MovePlanner.OutOfRange, plan.ReasonKey);
            Assert.AreEqual(0, plan.Path.Count);
        }

        [Test]
        public void Plan_DestinoALaMitadDelMovimiento_DejaElRestante() // TC-MOV-04: nunca se supera el presupuesto
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);

            MovePlan plan = NewPlanner(NewGrid(), roster).Plan(unit, EastOf(2));

            Assert.AreEqual(Fixed4.FromUnits(1), plan.MovementAfter);
        }

        [Test]
        public void Plan_NoCambiaElEstadoDeLaPartida() // la previsualización no ejecuta nada
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);

            NewPlanner(NewGrid(), roster).Plan(unit, EastOf(2));

            Assert.AreEqual(Origin, unit.Position);
            Assert.AreEqual(Fixed4.FromUnits(3), unit.MovementLeft);
            Assert.IsFalse(unit.HasOrders);
        }

        // ---------- razones de rechazo ----------

        [Test]
        public void Plan_DestinoEnLaguna_EsRechazadoPorIntransitable() // TC-MOV-03
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(2)).Terrain = TerrainIds.Laguna;
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);

            MovePlan plan = NewPlanner(grid, roster).Plan(unit, EastOf(2));

            Assert.AreEqual(MovePlanner.Impassable, plan.ReasonKey);
        }

        [Test]
        public void Plan_LagunaEnElCamino_LaRodea() // TC-MOV-03
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(1)).Terrain = TerrainIds.Laguna;
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);

            MovePlan plan = NewPlanner(grid, roster).Plan(unit, EastOf(2));

            Assert.IsTrue(plan.IsValid, plan.ReasonKey);
            CollectionAssert.DoesNotContain(plan.Path, EastOf(1));
        }

        [Test]
        public void Plan_DestinoEncerradoPorLagunas_NoHayRuta()
        {
            MapGrid grid = NewGrid();
            HexCoord island = EastOf(2);
            foreach (HexCoord neighbor in island.Neighbors()) grid.Get(neighbor).Terrain = TerrainIds.Laguna;
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);

            MovePlan plan = NewPlanner(grid, roster).Plan(unit, island);

            Assert.AreEqual(MovePlanner.NoPath, plan.ReasonKey);
        }

        [Test]
        public void Plan_MismaCasilla_EsRechazada()
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);

            Assert.AreEqual(MovePlanner.SameTile, NewPlanner(NewGrid(), roster).Plan(unit, Origin).ReasonKey);
        }

        [Test]
        public void Plan_FueraDelMapa_EsRechazada()
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);

            Assert.AreEqual(MovePlanner.OutsideMap, NewPlanner(NewGrid(), roster).Plan(unit, new OffsetCoord(40, 40).ToHex()).ReasonKey);
        }

        [Test]
        public void Plan_UnidadSinMovimiento_EsRechazada() // vigía: movimiento 0 (03_Balance §4.6)
        {
            UnitRoster roster = NewRoster();
            Unit unit = Add(roster, UnitIds.Lookout, Origin);

            Assert.AreEqual(MovePlanner.NoMovementLeft, NewPlanner(NewGrid(), roster).Plan(unit, EastOf(1)).ReasonKey);
        }

        // ---------- ruta más barata (TC-MOV-09) ----------

        [Test]
        public void Plan_ConCaminoRealPorUnDesvio_ElijeLaRutaMasBarata() // TC-MOV-09
        {
            MapGrid grid = NewGrid();
            HexCoord a = Origin + HexCoord.Direction(NorthEast);
            HexCoord b = a + HexCoord.Direction(East);
            HexCoord c = b + HexCoord.Direction(East);
            foreach (HexCoord coord in new[] { a, b, c }) RoadNetwork.SetRoad(grid, coord, RoadLevel.RoyalRoad);
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);

            MovePlan plan = NewPlanner(grid, roster).Plan(unit, EastOf(3));

            Assert.IsTrue(plan.IsValid, plan.ReasonKey);
            Assert.AreEqual(Fixed4.FromQuarters(10), plan.PathCost);  // 3 × 0,5 + 1 = 2,5 en lugar de 3
            CollectionAssert.AreEqual(new[] { Origin, a, b, c, EastOf(3) }, plan.Path.ToArray());
        }

        // ---------- una unidad por casilla (TC-MOV-13, I23) ----------

        [Test]
        public void Plan_ConUnAliadoEnElCamino_LoAtraviesa() // TC-MOV-13
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);
            Add(roster, UnitIds.Comunero, EastOf(1));

            MovePlan plan = NewPlanner(NewGrid(), roster).Plan(unit, EastOf(2));

            Assert.IsTrue(plan.IsValid, plan.ReasonKey);
            Assert.AreEqual(EastOf(1), plan.Path[1]);
            Assert.AreEqual(Fixed4.FromUnits(2), plan.PathCost);
        }

        [Test]
        public void Plan_DestinoOcupadoPorUnAliado_NoSePuedeTerminarAhi() // TC-MOV-13
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);
            Add(roster, UnitIds.Comunero, EastOf(2));

            Assert.AreEqual(MovePlanner.Occupied, NewPlanner(NewGrid(), roster).Plan(unit, EastOf(2)).ReasonKey);
        }

        [Test]
        public void Plan_ConUnEnemigoVisibleEnElCamino_LoRodea() // TC-MOV-13
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);
            Add(roster, UnitIds.Militia, EastOf(1));

            MovePlan plan = NewPlanner(NewGrid(), roster).Plan(unit, EastOf(2));

            Assert.IsTrue(plan.IsValid, plan.ReasonKey);
            CollectionAssert.DoesNotContain(plan.Path, EastOf(1));
            Assert.AreEqual(Fixed4.FromUnits(3), plan.PathCost); // el rodeo cuesta una casilla más que la recta
        }

        [Test]
        public void Plan_DestinoOcupadoPorUnEnemigoVisible_EsRechazado() // TC-MOV-13
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);
            Add(roster, UnitIds.Militia, EastOf(2));

            Assert.AreEqual(MovePlanner.Occupied, NewPlanner(NewGrid(), roster).Plan(unit, EastOf(2)).ReasonKey);
        }

        [Test]
        public void Plan_EnemigoNoVisible_SeTrataComoCasillaLibre() // 11_TDD §5.6: la previsualización no filtra información
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);
            Add(roster, UnitIds.Militia, EastOf(1));
            var visibility = new SetVisibility();
            visibility.Hidden.Add(EastOf(1));

            MovePlan plan = NewPlanner(NewGrid(), roster, visibility).Plan(unit, EastOf(2));

            Assert.IsTrue(plan.IsValid, plan.ReasonKey);
            Assert.AreEqual(EastOf(1), plan.Path[1]); // pasa por donde cree que no hay nadie
        }

        [Test]
        public void Plan_PorDefectoTodoEnemigoEsVisible() // decisión 25-10 (P4): hasta US-06
        {
            UnitRoster roster = NewRoster();
            Unit unit = AddComunero(roster, Origin);
            Add(roster, UnitIds.Militia, EastOf(1));

            MovePlan plan = NewPlanner(NewGrid(), roster, null).Plan(unit, EastOf(2));

            CollectionAssert.DoesNotContain(plan.Path, EastOf(1));
        }

        // ---------- minOneTileMove (TC-MOV-15) ----------

        private static UnitRoster RosterWithMovementTwo()
        {
            var walker = new UnitRules("caminante", Faction.Rebel, 10, 3, 1, Fixed4.FromUnits(2), 2, 1, true);
            return new UnitRoster(new UnitCatalog(new[] { walker }, UnitTestCatalog.Equipment(), UnitTestCatalog.Professions()));
        }

        [Test]
        public void Plan_MontanaVecinaConElMovimientoCompleto_EntraYQuedaEnCero() // TC-MOV-15
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(1)).Relief = Relief.Mountain; // costo 3 fijo, más que el movimiento 2
            UnitRoster roster = RosterWithMovementTwo();
            roster.TryAdd("caminante", Origin, out Unit unit);

            MovePlan plan = NewPlanner(grid, roster).Plan(unit, EastOf(1));

            Assert.IsTrue(plan.IsValid, plan.ReasonKey);
            Assert.AreEqual(Fixed4.FromUnits(2), plan.Spent);       // gasta todo el movimiento
            Assert.AreEqual(Fixed4.Zero, plan.MovementAfter);
            CollectionAssert.AreEqual(new[] { Origin, EastOf(1) }, plan.Path.ToArray());
        }

        [Test]
        public void Plan_MontanaVecinaConElMovimientoGastado_NoEntra() // TC-MOV-15
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(2)).Relief = Relief.Mountain;
            UnitRoster roster = RosterWithMovementTwo();
            roster.TryAdd("caminante", Origin, out Unit unit);
            MovePlanner planner = NewPlanner(grid, roster);
            var executor = new CommandExecutor(roster, new CommandValidator(roster, planner));
            executor.Execute(new MoveCommand(unit.Id, EastOf(1)), 0); // gasta 1 de 2: ya no tiene el movimiento completo

            MovePlan plan = planner.Plan(unit, EastOf(2));

            Assert.AreEqual(MovePlanner.OutOfRange, plan.ReasonKey);
        }

        [Test]
        public void Plan_MontanaVecinaSinLaReglaMinOneTileMove_NoEntra()
        {
            MapGrid grid = NewGrid();
            grid.Get(EastOf(1)).Relief = Relief.Mountain;
            UnitRoster roster = RosterWithMovementTwo();
            roster.TryAdd("caminante", Origin, out Unit unit);

            MovePlan plan = NewPlanner(grid, roster, null, false).Plan(unit, EastOf(1));

            Assert.AreEqual(MovePlanner.OutOfRange, plan.ReasonKey);
        }
    }
}
