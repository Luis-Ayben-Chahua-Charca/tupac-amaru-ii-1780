using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// <c>MoveCommand</c> con su validador y su ejecución (US-05, decisión 25-10): el validador usa el mismo planificador
    /// que la previsualización (TC-MOV-09, TC-MOV-17), así lo que el panel muestra es lo que se ejecuta y se rechaza con la
    /// misma razón (TC-CMD-09). El reinicio del movimiento por turno lo hace US-08.
    /// </summary>
    public class MoveCommandTests
    {
        private static readonly HexCoord Origin = new OffsetCoord(2, 4).ToHex();
        private const int East = 0;

        private sealed class Fixture
        {
            public readonly MapGrid Grid = new MapGrid(11, 9, TerrainIds.Valle);
            public readonly UnitRoster Roster = new UnitRoster(UnitTestCatalog.Build());
            public readonly MovePlanner Planner;
            public readonly CommandValidator Validator;
            public readonly CommandExecutor Executor;

            public Fixture()
            {
                Planner = new MovePlanner(Grid, TestConfigBuilder.NewMovementCost(), Roster);
                Validator = new CommandValidator(Roster, Planner);
                Executor = new CommandExecutor(Roster, Validator);
            }

            public Unit Add(string definitionId, HexCoord position)
            {
                ValidationResult result = Roster.TryAdd(definitionId, position, out Unit unit);
                Assert.IsTrue(result.IsValid, result.ToString());
                return unit;
            }
        }

        private static HexCoord EastOf(int steps)
        {
            HexCoord result = Origin;
            for (int i = 0; i < steps; i++) result = result.Neighbor(East);
            return result;
        }

        // ---------- unidad: movimiento restante ----------

        [Test]
        public void Unit_AlCrearse_TieneTodoSuMovimiento() // 11_TDD §6.3: MovementLeft
        {
            var f = new Fixture();

            Unit unit = f.Add(UnitIds.Comunero, Origin);

            Assert.AreEqual(Fixed4.FromUnits(3), unit.MovementLeft);
            Assert.IsTrue(unit.HasFullMovement);
        }

        [Test]
        public void Unit_ResetTurnState_RestauraElMovimientoYLasOrdenes() // lo llamará US-08 al empezar el turno
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Executor.Execute(new MoveCommand(unit.Id, EastOf(2)), 0);
            Assert.IsTrue(unit.HasOrders);

            unit.ResetTurnState();

            Assert.AreEqual(Fixed4.FromUnits(3), unit.MovementLeft);
            Assert.IsFalse(unit.HasOrders);
        }

        // ---------- validación ----------

        [Test]
        public void Validate_UnidadInexistente_EsRechazado()
        {
            var f = new Fixture();

            ValidationResult result = f.Validator.Validate(new MoveCommand(new UnitId(99), EastOf(1)));

            Assert.AreEqual(CommandValidator.UnknownUnit, result.ReasonKey);
        }

        [Test]
        public void Validate_ConLaRazonDelPlanificador() // TC-CMD-09: panel y validador dicen lo mismo
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Grid.Get(EastOf(2)).Terrain = TerrainIds.Laguna;

            ValidationResult result = f.Validator.Validate(new MoveCommand(unit.Id, EastOf(2)));

            Assert.AreEqual(f.Planner.Plan(unit, EastOf(2)).ReasonKey, result.ReasonKey);
            Assert.AreEqual(MovePlanner.Impassable, result.ReasonKey);
        }

        [Test]
        public void Validate_MovimientoValido_EsAceptadoSinCambiarElEstado()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);

            ValidationResult result = f.Validator.Validate(new MoveCommand(unit.Id, EastOf(2)));

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(Origin, unit.Position);
            Assert.AreEqual(Fixed4.FromUnits(3), unit.MovementLeft);
        }

        [Test]
        public void CommandValidator_SinPlanificador_LanzaExcepcion()
        {
            Assert.Throws<System.ArgumentNullException>(() => new CommandValidator(null, null));
        }

        // ---------- ejecución ----------

        [Test]
        public void Execute_MovimientoValido_MueveLaUnidadYGastaElCosto()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);

            CommandResult result = f.Executor.Execute(new MoveCommand(unit.Id, EastOf(2)), 4);

            Assert.IsTrue(result.IsValid, result.ReasonKey);
            Assert.AreEqual(EastOf(2), unit.Position);
            Assert.IsTrue(f.Roster.TryGetAt(EastOf(2), out _));
            Assert.IsFalse(f.Roster.TryGetAt(Origin, out _), "la casilla de origen queda libre");
            Assert.AreEqual(Fixed4.FromUnits(1), unit.MovementLeft);
            Assert.IsTrue(unit.HasOrders); // decisión 25-10 (P3)
        }

        [Test]
        public void Execute_PublicaUnitMovedConLaRutaYElCosto()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);

            CommandResult result = f.Executor.Execute(new MoveCommand(unit.Id, EastOf(2)), 4);

            var moved = (UnitMoved)result.Events.Single();
            Assert.AreEqual(unit.Id, moved.Unit);
            Assert.AreEqual(4, moved.Turn);
            Assert.AreEqual(Origin, moved.From);
            Assert.AreEqual(EastOf(2), moved.To);
            Assert.AreEqual(Fixed4.FromUnits(2), moved.Cost);
            Assert.AreEqual(Fixed4.FromUnits(1), moved.MovementLeft);
            CollectionAssert.AreEqual(new[] { Origin, EastOf(1), EastOf(2) }, moved.Path.ToArray());
        }

        [Test]
        public void Execute_LaRutaPrevisualizadaEsLaEjecutada() // TC-MOV-09 y TC-MOV-17, de punta a punta
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.Comunero, EastOf(1));                      // aliado atravesado
            f.Add(UnitIds.Militia, Origin.Neighbor(1));              // enemigo visible junto a la recta
            HexCoord destination = EastOf(3);
            MovePlan preview = f.Planner.Plan(unit, destination);

            CommandResult result = f.Executor.Execute(new MoveCommand(unit.Id, destination), 0);

            var moved = (UnitMoved)result.Events.Single();
            CollectionAssert.AreEqual(preview.Path.ToArray(), moved.Path.ToArray());
            Assert.AreEqual(preview.Spent, moved.Cost);
            Assert.AreEqual(preview.MovementAfter, unit.MovementLeft);
            Assert.AreEqual(destination, unit.Position);
            CollectionAssert.Contains(moved.Path.ToArray(), EastOf(1)); // atravesó al aliado
        }

        [Test]
        public void Execute_RodeaAlEnemigoVisibleSinPasarPorSuCasilla() // TC-MOV-17 (I23)
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.Militia, EastOf(1));

            CommandResult result = f.Executor.Execute(new MoveCommand(unit.Id, EastOf(2)), 0);

            var moved = (UnitMoved)result.Events.Single();
            CollectionAssert.DoesNotContain(moved.Path.ToArray(), EastOf(1));
            Assert.AreEqual(EastOf(2), unit.Position);
        }

        [Test]
        public void Execute_MovimientoRechazado_NoCambiaNadaNiPublicaEventos() // TC-MOV-04
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);

            CommandResult result = f.Executor.Execute(new MoveCommand(unit.Id, EastOf(4)), 0);

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(MovePlanner.OutOfRange, result.ReasonKey);
            Assert.AreEqual(0, result.Events.Count);
            Assert.AreEqual(Origin, unit.Position);
            Assert.AreEqual(Fixed4.FromUnits(3), unit.MovementLeft);
            Assert.IsFalse(unit.HasOrders);
        }

        [Test]
        public void Execute_DosMovimientosMientrasQuedeMovimiento_SePermiten() // decisión 25-10 (P3)
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);

            CommandResult first = f.Executor.Execute(new MoveCommand(unit.Id, EastOf(2)), 0);
            CommandResult second = f.Executor.Execute(new MoveCommand(unit.Id, EastOf(3)), 0);

            Assert.IsTrue(first.IsValid);
            Assert.IsTrue(second.IsValid, second.ReasonKey);
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft);
        }

        [Test]
        public void Execute_ConElMovimientoGastado_RechazaElSiguiente() // TC-MOV-04: nunca se supera el presupuesto
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Executor.Execute(new MoveCommand(unit.Id, EastOf(3)), 0);

            CommandResult result = f.Executor.Execute(new MoveCommand(unit.Id, EastOf(4)), 0);

            Assert.AreEqual(MovePlanner.NoMovementLeft, result.ReasonKey);
        }

        [Test]
        public void Execute_ComandoDeOtroTipo_LanzaExcepcion()
        {
            var f = new Fixture();

            Assert.Throws<System.NotSupportedException>(() => f.Executor.Execute(new UnknownCommand(), 0));
        }

        private sealed class UnknownCommand : ICommand
        {
        }
    }
}
