using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Core.Commands;
using TupacAmaru.Core.Events;
using TupacAmaru.Core.Hud;
using TupacAmaru.Core.Selection;
using TupacAmaru.Core.Turns;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Estado del HUD (US-11; 13_Wireframes §3, §4 y §7; 11_TDD §6.23): el turno <c>n/60</c>, su fase y el próximo hito siguen al
    /// calendario (TC-HUD-01 y TC-HUD-02 con el turno real), el estado cambia <b>solo con eventos</b> (TC-HUD-04) y la unidad seleccionada
    /// no filtra información: un enemigo oculto no se expone y uno visible muestra solo estadísticas (TC-HUD-05).
    /// </summary>
    public class HudStateTests
    {
        private static readonly HexCoord Origin = new OffsetCoord(2, 4).ToHex();
        private static readonly HexCoord Neighbor = Origin.Neighbor(0);

        private sealed class SetVisibility : IVisibilityQuery
        {
            public readonly HashSet<HexCoord> Hidden = new HashSet<HexCoord>();

            public bool IsVisibleTo(Faction observer, HexCoord coord) => !Hidden.Contains(coord);
        }

        private sealed class Fixture
        {
            public readonly MapGrid Grid = new MapGrid(11, 9, TerrainIds.Valle);
            public readonly UnitRoster Roster = new UnitRoster(UnitTestCatalog.Build());
            public readonly EventBus Bus = new EventBus();
            public readonly SelectionState Selection = new SelectionState();
            public readonly SetVisibility Visibility = new SetVisibility();
            public readonly TurnRunner Runner;
            public readonly CommandRunner Commands;
            public readonly CommandExecutor Executor;
            public readonly HudState Hud;
            public int Changes;

            public Fixture(int turnsPerPhase = 20)
            {
                var calendar = TestCalendarBuilder.Calendar(turnsPerPhase);
                var pipeline = new TurnPipeline(calendar, new CalendarState());
                pipeline.AddHandler(new UnitRefreshHandler(Roster));
                Runner = new TurnRunner(pipeline, Roster, Bus);

                var planner = new MovePlanner(Grid, TestConfigBuilder.NewMovementCost(), Roster, Visibility);
                Executor = new CommandExecutor(Roster, new CommandValidator(Roster, planner));
                Commands = new CommandRunner(Executor, Bus);

                Hud = new HudState(calendar, Roster, Selection, Bus, Faction.Rebel, Visibility);
                Hud.Changed += () => Changes++;
            }

            public Unit Add(string definitionId, HexCoord position)
            {
                Assert.IsTrue(Roster.TryAdd(definitionId, position, out Unit unit).IsValid);
                return unit;
            }

            public void Select(Unit unit) => Selection.OnLeftClick(unit.Position, Roster);
        }

        // ---------- turno, fase y próximo hito (TC-HUD-01 y 02 con el turno real) ----------

        [Test]
        public void AntesDeEmpezar_ElHudEstaEnElTurnoCeroDeLaFaseUno()
        {
            var f = new Fixture();

            Assert.AreEqual(0, f.Hud.Turn);
            Assert.AreEqual(1, f.Hud.Phase);
            Assert.AreEqual(60, f.Hud.TotalTurns);
        }

        [Test]
        public void TurnoUno_FaseUnoYProximoHitoEnT20() // TC-HUD-01 y TC-HUD-02
        {
            var f = new Fixture();

            f.Runner.StartGame();

            Assert.AreEqual(1, f.Hud.Turn);
            Assert.AreEqual(1, f.Hud.Phase);
            Assert.IsTrue(f.Hud.HasNextMilestone);
            Assert.AreEqual(20, f.Hud.NextMilestoneTurn);
            Assert.AreEqual(19, f.Hud.TurnsToNextMilestone);
        }

        [Test]
        public void AlLlegarAlTurnoVeinte_PasaALaFaseDosYElProximoHitoEsT40() // TC-HUD-01 y TC-HUD-02
        {
            var f = new Fixture();
            f.Runner.StartGame();

            for (int i = 0; i < 19; i++) f.Runner.EndTurn();

            Assert.AreEqual(20, f.Runner.Turn);
            Assert.AreEqual(20, f.Hud.Turn);
            Assert.AreEqual(2, f.Hud.Phase);
            Assert.AreEqual(40, f.Hud.NextMilestoneTurn);
            Assert.AreEqual(20, f.Hud.TurnsToNextMilestone);
        }

        [Test]
        public void EnElTurnoSesentaSeguidoDelFinal_FaseTresYSinHitos() // TC-HUD-01 y TC-HUD-02
        {
            var f = new Fixture();
            f.Runner.StartGame();

            for (int i = 0; i < 59; i++) f.Runner.EndTurn();

            Assert.AreEqual(60, f.Hud.Turn);
            Assert.AreEqual(3, f.Hud.Phase);
            Assert.IsFalse(f.Hud.HasNextMilestone);
        }

        // ---------- TC-HUD-04: solo por eventos ----------

        [Test]
        public void ElTurno_AvisaConChangedAlEmpezar() // TC-HUD-04
        {
            var f = new Fixture();

            f.Runner.StartGame();

            Assert.AreEqual(1, f.Changes);
        }

        [Test]
        public void SinEventos_ElHudNoCambiaAunqueLaUnidadSeMueva() // TC-HUD-04
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Select(unit);
            f.Changes = 0;

            f.Executor.Execute(new MoveCommand(unit.Id, Origin.Neighbor(0).Neighbor(0)), 1); // sin pasar por el bus

            Assert.AreEqual(0, f.Changes);
            Assert.AreEqual(unit.Stats.Movement, f.Hud.Selected.MovementLeft);
        }

        [Test]
        public void ConElEventoDeMovimiento_ElMovimientoRestanteSeActualiza() // TC-HUD-04
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Select(unit);
            f.Changes = 0;

            f.Commands.Run(new MoveCommand(unit.Id, Origin.Neighbor(0).Neighbor(0)), 1);

            Assert.AreEqual(1, f.Changes);
            Assert.AreEqual(unit.MovementLeft, f.Hud.Selected.MovementLeft);
            Assert.AreEqual(Fixed4.FromUnits(1), f.Hud.Selected.MovementLeft);
        }

        [Test]
        public void AlEmpezarOtroTurno_ElMovimientoRestanteVuelveAlTotal() // TC-HUD-04
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Runner.StartGame();
            f.Select(unit);
            f.Commands.Run(new MoveCommand(unit.Id, Origin.Neighbor(0).Neighbor(0).Neighbor(0)), 1);
            Assert.AreEqual(Fixed4.Zero, f.Hud.Selected.MovementLeft);

            f.Runner.EndTurn();

            Assert.AreEqual(f.Hud.Selected.Movement, f.Hud.Selected.MovementLeft);
        }

        [Test]
        public void Dispose_DejaDeEscucharLosEventosYLaSeleccion() // TC-HUD-04
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Hud.Dispose();
            f.Changes = 0;

            f.Runner.StartGame();
            f.Select(unit);

            Assert.AreEqual(0, f.Changes);
            Assert.AreEqual(0, f.Hud.Turn);
        }

        // ---------- selección (TC-HUD-05) ----------

        [Test]
        public void SinSeleccion_NoHayUnidad()
        {
            var f = new Fixture();

            Assert.IsNull(f.Hud.Selected);
        }

        [Test]
        public void UnidadPropia_MuestraTodasSusEstadisticas() // TC-HUD-05 · 13 §4
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);

            f.Select(unit);

            SelectedUnitInfo info = f.Hud.Selected;
            UnitStats stats = unit.Stats;
            Assert.AreEqual(unit.Id, info.Id);
            Assert.AreEqual(UnitIds.Comunero, info.DefinitionId);
            Assert.AreEqual(Faction.Rebel, info.Side);
            Assert.IsTrue(info.IsOwn);
            Assert.AreEqual(unit.Hp, info.Hp);
            Assert.AreEqual(stats.Hp, info.MaxHp);
            Assert.AreEqual(stats.Attack, info.Attack);
            Assert.AreEqual(stats.Defense, info.Defense);
            Assert.AreEqual(stats.Movement, info.Movement);
            Assert.AreEqual(stats.Range, info.Range);
            Assert.AreEqual(unit.MovementLeft, info.MovementLeft);
            Assert.AreEqual(stats.Vision, info.Vision);
        }

        [Test]
        public void EnemigoVisible_MuestraSoloEstadisticas() // TC-HUD-05 · 13 §4 «Unidad enemiga visible»
        {
            var f = new Fixture();
            Unit enemy = f.Add(UnitIds.LineSoldier, Neighbor);

            f.Select(enemy);

            SelectedUnitInfo info = f.Hud.Selected;
            Assert.IsNotNull(info);
            Assert.IsFalse(info.IsOwn);
            Assert.AreEqual(Faction.Realist, info.Side);
            Assert.AreEqual(enemy.Stats.Attack, info.Attack);
            Assert.AreEqual(enemy.Stats.Movement, info.Movement);
            Assert.IsNull(info.MovementLeft);
            Assert.IsNull(info.Vision);
        }

        [Test]
        public void UnidadPropia_MuestraSuEquipoYProfesion() // Z4 (#32, decisión 26-11 P6)
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            Assert.IsTrue(unit.TryEquip(UnitTestCatalog.Spear).IsValid);
            Assert.IsTrue(unit.TryEquip(UnitTestCatalog.PackAnimal).IsValid);
            Assert.IsTrue(unit.TryAssignProfession(UnitTestCatalog.Craftsman).IsValid);

            f.Select(unit);

            SelectedUnitInfo info = f.Hud.Selected;
            Assert.AreEqual(UnitTestCatalog.Spear, info.EquipmentId);
            Assert.AreEqual(UnitTestCatalog.PackAnimal, info.MountId);
            Assert.AreEqual(UnitTestCatalog.Craftsman, info.ProfessionId);
        }

        [Test]
        public void ConElEventoDeEquipo_Z4SeActualiza() // #32: UnitLoadoutChanged
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Select(unit);
            unit.TryEquip(UnitTestCatalog.Spear);
            Assert.IsNull(f.Hud.Selected.EquipmentId, "sin evento, el HUD no cambia");
            int before = f.Changes;

            f.Bus.Publish(new UnitLoadoutChanged(1, "Equipar", unit.Id));

            Assert.AreEqual(UnitTestCatalog.Spear, f.Hud.Selected.EquipmentId);
            Assert.Greater(f.Changes, before);
        }

        [Test]
        public void UnidadPropiaSinEquipo_NoMuestraNada()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);

            f.Select(unit);

            Assert.IsNull(f.Hud.Selected.EquipmentId);
            Assert.IsNull(f.Hud.Selected.MountId);
            Assert.IsNull(f.Hud.Selected.ProfessionId);
        }

        [Test]
        public void EnemigoVisible_NoExponeSuEquipo() // 13 §4: solo estadísticas
        {
            var f = new Fixture();
            Unit enemy = f.Add(UnitIds.LineSoldier, Neighbor); // nace con mosquete y Formación militar

            f.Select(enemy);

            Assert.IsNull(f.Hud.Selected.EquipmentId);
            Assert.IsNull(f.Hud.Selected.ProfessionId);
        }

        [Test]
        public void EnemigoOculto_NoSeExpone() // TC-HUD-05
        {
            var f = new Fixture();
            Unit enemy = f.Add(UnitIds.LineSoldier, Neighbor);
            f.Visibility.Hidden.Add(Neighbor);

            f.Select(enemy);

            Assert.IsNull(f.Hud.Selected);
        }

        [Test]
        public void EnemigoSeleccionadoQueSeOculta_LaFichaDesapareceConElCambioDeVision() // TC-HUD-05
        {
            var f = new Fixture();
            Unit enemy = f.Add(UnitIds.LineSoldier, Neighbor);
            f.Select(enemy);
            Assert.IsNotNull(f.Hud.Selected);

            f.Visibility.Hidden.Add(Neighbor);
            f.Bus.Publish(new VisibilityChanged(1, "causa", Faction.Rebel, new[] { Neighbor }));

            Assert.IsNull(f.Hud.Selected);
        }

        [Test]
        public void AlDeseleccionar_LaFichaSeVaYSeAvisa()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Select(unit);
            f.Changes = 0;

            f.Selection.OnEscape();

            Assert.IsNull(f.Hud.Selected);
            Assert.AreEqual(1, f.Changes);
        }
    }
}
