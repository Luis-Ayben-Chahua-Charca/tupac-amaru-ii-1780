using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    // TC-UNIT-04: Tab recorre las unidades sin órdenes, en orden de creación y dando la vuelta.
    public class UnitCycleTests
    {
        private static UnitRoster NewRoster() => new UnitRoster(UnitTestCatalog.Build());

        private static Unit Add(UnitRoster roster, string definitionId, int q)
        {
            Assert.IsTrue(roster.TryAdd(definitionId, new HexCoord(q, 0), out Unit unit).IsValid);
            return unit;
        }

        [Test]
        public void NextWithoutOrders_SinSeleccion_EmpiezaPorLaPrimeraDelBando()
        {
            UnitRoster roster = NewRoster();
            Unit enemy = Add(roster, UnitIds.LineSoldier, 0);
            Unit first = Add(roster, UnitIds.Comunero, 1);

            Unit next = UnitCycle.NextWithoutOrders(roster.Units, null, Faction.Rebel);

            Assert.AreSame(first, next);
            Assert.AreNotSame(enemy, next);
        }

        [Test]
        public void NextWithoutOrders_RecorreEnOrdenYDaLaVuelta()
        {
            UnitRoster roster = NewRoster();
            Unit a = Add(roster, UnitIds.Comunero, 0);
            Unit b = Add(roster, UnitIds.Comunero, 1);
            Unit c = Add(roster, UnitIds.Comunero, 2);

            Assert.AreSame(b, UnitCycle.NextWithoutOrders(roster.Units, a.Id, Faction.Rebel));
            Assert.AreSame(c, UnitCycle.NextWithoutOrders(roster.Units, b.Id, Faction.Rebel));
            Assert.AreSame(a, UnitCycle.NextWithoutOrders(roster.Units, c.Id, Faction.Rebel));
        }

        [Test]
        public void NextWithoutOrders_SaltaLasUnidadesConOrdenes()
        {
            UnitRoster roster = NewRoster();
            Unit a = Add(roster, UnitIds.Comunero, 0);
            Unit b = Add(roster, UnitIds.Comunero, 1);
            Unit c = Add(roster, UnitIds.Comunero, 2);
            b.HasOrders = true;

            Assert.AreSame(c, UnitCycle.NextWithoutOrders(roster.Units, a.Id, Faction.Rebel));
        }

        [Test]
        public void NextWithoutOrders_SaltaLasUnidadesDeOtroBando()
        {
            UnitRoster roster = NewRoster();
            Unit a = Add(roster, UnitIds.Comunero, 0);
            Add(roster, UnitIds.LineSoldier, 1);
            Unit c = Add(roster, UnitIds.Comunero, 2);

            Assert.AreSame(c, UnitCycle.NextWithoutOrders(roster.Units, a.Id, Faction.Rebel));
        }

        [Test]
        public void NextWithoutOrders_SoloQuedaLaActual_LaDevuelve()
        {
            UnitRoster roster = NewRoster();
            Unit a = Add(roster, UnitIds.Comunero, 0);
            Unit b = Add(roster, UnitIds.Comunero, 1);
            b.HasOrders = true;

            Assert.AreSame(a, UnitCycle.NextWithoutOrders(roster.Units, a.Id, Faction.Rebel));
        }

        [Test]
        public void NextWithoutOrders_TodasConOrdenes_DevuelveNull()
        {
            UnitRoster roster = NewRoster();
            Add(roster, UnitIds.Comunero, 0).HasOrders = true;
            Add(roster, UnitIds.Comunero, 1).HasOrders = true;

            Assert.IsNull(UnitCycle.NextWithoutOrders(roster.Units, null, Faction.Rebel));
        }

        [Test]
        public void NextWithoutOrders_SinUnidades_DevuelveNull()
        {
            Assert.IsNull(UnitCycle.NextWithoutOrders(new List<Unit>(), null, Faction.Rebel));
        }

        [Test]
        public void NextWithoutOrders_ActualQueYaNoEsta_EmpiezaDesdeElPrincipio()
        {
            UnitRoster roster = NewRoster();
            Unit a = Add(roster, UnitIds.Comunero, 0);
            Unit b = Add(roster, UnitIds.Comunero, 1);
            roster.Remove(a.Id);

            Assert.AreSame(b, UnitCycle.NextWithoutOrders(roster.Units, a.Id, Faction.Rebel));
        }
    }
}
