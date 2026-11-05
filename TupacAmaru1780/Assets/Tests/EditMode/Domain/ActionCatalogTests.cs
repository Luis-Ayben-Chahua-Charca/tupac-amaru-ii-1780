using System;
using NUnit.Framework;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Catálogo de acciones (US-30; 11_TDD §6.22): TC-CMD-01 (una acción por entrada, en orden fijo, con su razón si está deshabilitada)
    /// y la parte de movimiento 0 de TC-CMD-02 (<i>Ocupada/Retirada</i> espera a su estado, decisión 31-10).
    /// </summary>
    public class ActionCatalogTests
    {
        private sealed class FakeAction : IUnitAction
        {
            private readonly UnitActionId _id;

            public FakeAction(UnitActionId id) { _id = id; }

            public UnitActionId Id => _id;

            public ValidationResult CanExecute(Unit unit, ActionContext context) => ValidationResult.Ok;

            public ValidationResult CanTarget(Unit unit, TupacAmaru.Domain.Grid.HexCoord target, ActionContext context) => ValidationResult.Ok;

            public ICommand ToCommand(Unit unit, TupacAmaru.Domain.Grid.HexCoord target) => new MoveCommand(unit.Id, target);
        }

        [Test]
        public void GetAvailableActions_ComuneroConMovimiento_TraeMoverHabilitado() // TC-CMD-01
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);

            var actions = f.Catalog.GetAvailableActions(unit, f.Context);

            Assert.AreEqual(1, actions.Count);
            Assert.AreEqual(UnitActionId.Move, actions[0].Id);
            Assert.IsTrue(actions[0].IsEnabled);
            Assert.IsNull(actions[0].ReasonKey);
        }

        [Test]
        public void GetAvailableActions_SinMovimiento_MoverQuedaDeshabilitadoConSuRazon() // TC-CMD-02 (movimiento 0)
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            f.SpendAllMovement(unit);

            var actions = f.Catalog.GetAvailableActions(unit, f.Context);

            Assert.IsFalse(actions[0].IsEnabled);
            Assert.AreEqual(MovePlanner.NoMovementLeft, actions[0].ReasonKey);
        }

        [Test]
        public void GetAvailableActions_AlTerminarElTurno_MoverVuelveAEstarDisponible() // 1h Restaurar devuelve el movimiento
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            f.SpendAllMovement(unit);

            unit.ResetTurnState();

            Assert.IsTrue(f.Catalog.GetAvailableActions(unit, f.Context)[0].IsEnabled);
        }

        [Test]
        public void GetAvailableActions_VariasAcciones_ConservanElOrdenDeRegistro() // TC-CMD-01: orden fijo
        {
            var catalog = new ActionCatalog(new IUnitAction[] { new MoveAction(), new FakeAction((UnitActionId)99) });
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);

            var actions = catalog.GetAvailableActions(unit, f.Context);

            Assert.AreEqual(UnitActionId.Move, actions[0].Id);
            Assert.AreEqual((UnitActionId)99, actions[1].Id);
        }

        [Test]
        public void Constructor_AccionRepetida_Lanza()
        {
            var ex = Assert.Throws<ArgumentException>(() =>
                new ActionCatalog(new IUnitAction[] { new MoveAction(), new MoveAction() }));

            StringAssert.Contains("Move", ex.Message);
        }

        [Test]
        public void Constructor_EntradaNula_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new ActionCatalog(new IUnitAction[] { null }));
            Assert.Throws<ArgumentNullException>(() => new ActionCatalog(null));
        }

        [Test]
        public void Default_RegistraSoloMover() // decisión 31-10: las demás casillas quedan vacías
        {
            ActionCatalog catalog = ActionCatalog.Default();

            Assert.AreEqual(1, catalog.Actions.Count);
            Assert.IsTrue(catalog.TryGet(UnitActionId.Move, out IUnitAction move));
            Assert.IsInstanceOf<MoveAction>(move);
        }

        [Test]
        public void ToCommand_Mover_ProduceUnMoveCommandConLaUnidadYElDestino()
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);

            ICommand command = new MoveAction().ToCommand(unit, ActionFixture.EastOf(2));

            var move = (MoveCommand)command;
            Assert.AreEqual(unit.Id, move.Unit);
            Assert.AreEqual(ActionFixture.EastOf(2), move.Destination);
        }
    }
}
