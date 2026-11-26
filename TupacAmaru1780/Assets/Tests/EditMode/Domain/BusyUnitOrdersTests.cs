using NUnit.Framework;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Una unidad Ocupada (trabaja o fabrica) no recibe órdenes: parte «Ocupada» de TC-CMD-02, movida de #9 a #32 (decisión 26-11).
    /// El panel, la validación y la ejecución rechazan con la misma razón <c>unit.busy</c> (TC-CMD-09).
    /// </summary>
    public class BusyUnitOrdersTests
    {
        [Test]
        public void Mover_UnidadOcupada_DeshabilitadoConRazon() // TC-CMD-02 «Ocupada»
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            unit.IsBusy = true;

            Assert.IsTrue(f.Catalog.TryGet(UnitActionId.Move, out IUnitAction move));
            Assert.AreEqual(Unit.BusyReason, move.CanExecute(unit, f.Context).ReasonKey);
            Assert.AreEqual(Unit.BusyReason, move.CanTarget(unit, ActionFixture.EastOf(1), f.Context).ReasonKey);
        }

        [Test]
        public void ValidarYEjecutarMover_UnidadOcupada_SeRechazaYNoSeMueve() // TC-CMD-02, TC-CMD-09
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            unit.IsBusy = true;
            var command = new MoveCommand(unit.Id, ActionFixture.EastOf(1));

            Assert.AreEqual(Unit.BusyReason, f.Validator.Validate(command).ReasonKey);
            Assert.AreEqual(ActionFixture.Origin, unit.Position);
        }

        [Test]
        public void Mover_AlDejarDeEstarOcupada_VuelveAEstarDisponible()
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            unit.IsBusy = true;
            unit.IsBusy = false;

            Assert.IsTrue(f.Catalog.TryGet(UnitActionId.Move, out IUnitAction move));
            Assert.IsTrue(move.CanExecute(unit, f.Context).IsValid);
        }

        [Test]
        public void Ocupada_TieneMasPrioridadQueSinMovimiento()
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            f.SpendAllMovement(unit);
            unit.IsBusy = true;

            Assert.IsTrue(f.Catalog.TryGet(UnitActionId.Move, out IUnitAction move));
            Assert.AreEqual(Unit.BusyReason, move.CanExecute(unit, f.Context).ReasonKey);
        }
    }
}
