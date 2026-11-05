using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// <c>Tab</c> avisa qué unidad eligió para que la cámara se centre en ella (TC-CAM-07; TC-UNIT-04): el evento sale al ciclar con
    /// <c>SelectNextWithoutOrders</c> y no al seleccionar con un clic.
    /// </summary>
    public class NextUnitSelectedTests
    {
        private static readonly HexCoord First = new OffsetCoord(2, 4).ToHex();
        private static readonly HexCoord Second = new OffsetCoord(5, 4).ToHex();

        private static UnitRoster Roster(out Unit first, out Unit second)
        {
            var roster = new UnitRoster(UnitTestCatalog.Build());
            Assert.IsTrue(roster.TryAdd(UnitIds.Comunero, First, out first).IsValid);
            Assert.IsTrue(roster.TryAdd(UnitIds.Comunero, Second, out second).IsValid);
            return roster;
        }

        [Test]
        public void SelectNextWithoutOrders_DisparaElEventoConLaUnidadElegida() // TC-CAM-07
        {
            UnitRoster roster = Roster(out Unit first, out _);
            var selection = new SelectionState();
            var received = new List<UnitId>();
            selection.NextUnitSelected += received.Add;

            Assert.IsTrue(selection.SelectNextWithoutOrders(roster, Faction.Rebel));

            CollectionAssert.AreEqual(new[] { first.Id }, received);
            Assert.AreEqual(first.Id, selection.Selected);
        }

        [Test]
        public void SelectNextWithoutOrders_SeguidoDePasaALaSiguienteUnidad() // TC-UNIT-04
        {
            UnitRoster roster = Roster(out Unit first, out Unit second);
            var selection = new SelectionState();
            var received = new List<UnitId>();
            selection.NextUnitSelected += received.Add;

            selection.SelectNextWithoutOrders(roster, Faction.Rebel);
            first.HasOrders = true;
            selection.SelectNextWithoutOrders(roster, Faction.Rebel);

            CollectionAssert.AreEqual(new[] { first.Id, second.Id }, received);
        }

        [Test]
        public void SelectNextWithoutOrders_SinUnidadesPendientes_NoDisparaElEvento()
        {
            UnitRoster roster = Roster(out Unit first, out Unit second);
            first.HasOrders = true;
            second.HasOrders = true;
            var selection = new SelectionState();
            int raised = 0;
            selection.NextUnitSelected += id => raised++;

            Assert.IsFalse(selection.SelectNextWithoutOrders(roster, Faction.Rebel));

            Assert.AreEqual(0, raised);
        }

        [Test]
        public void ClicSobreUnaUnidad_NoDisparaElEvento() // seleccionar con el ratón no mueve la cámara
        {
            UnitRoster roster = Roster(out Unit first, out _);
            var selection = new SelectionState();
            int raised = 0;
            selection.NextUnitSelected += id => raised++;

            selection.OnLeftClick(first.Position, roster);

            Assert.AreEqual(first.Id, selection.Selected);
            Assert.AreEqual(0, raised);
        }

        [Test]
        public void ElEvento_LlegaDespuesDeQueLaSeleccionYaCambio() // la cámara lee una selección ya consistente
        {
            UnitRoster roster = Roster(out Unit first, out _);
            var selection = new SelectionState();
            UnitId? selectedWhenRaised = null;
            selection.NextUnitSelected += id => selectedWhenRaised = selection.Selected;

            selection.SelectNextWithoutOrders(roster, Faction.Rebel);

            Assert.AreEqual(first.Id, selectedWhenRaised);
        }
    }
}
