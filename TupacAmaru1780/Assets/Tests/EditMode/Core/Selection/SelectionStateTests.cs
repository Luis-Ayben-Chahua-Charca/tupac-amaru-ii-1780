using System;
using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    // TC-UNIT-04 y la regla de selección de 01_GDD §18.1 (decisión 23-10).
    public class SelectionStateTests
    {
        private static readonly HexCoord A = new HexCoord(0, 0);
        private static readonly HexCoord B = new HexCoord(1, 0);
        private static readonly HexCoord Empty = new HexCoord(5, 5);
        private const string MoveAction = "mover";

        private UnitRoster _roster;
        private SelectionState _selection;
        private List<UnitId?> _changes;
        private Unit _first;
        private Unit _second;

        [SetUp]
        public void SetUp()
        {
            _roster = new UnitRoster(UnitTestCatalog.Build());
            Assert.IsTrue(_roster.TryAdd(UnitIds.Comunero, A, out _first).IsValid);
            Assert.IsTrue(_roster.TryAdd(UnitIds.Comunero, B, out _second).IsValid);

            _selection = new SelectionState();
            _changes = new List<UnitId?>();
            _selection.Changed += id => _changes.Add(id);
        }

        // ---------- clic izquierdo ----------

        [Test]
        public void OnLeftClick_CasillaConUnidad_LaSeleccionaYAvisaUnaVez()
        {
            SelectionClickResult result = _selection.OnLeftClick(A, _roster);

            Assert.AreEqual(SelectionClickResult.Selected, result);
            Assert.AreEqual(_first.Id, _selection.Selected);
            Assert.AreEqual(1, _changes.Count);
            Assert.AreEqual(_first.Id, _changes[0]);
        }

        [Test]
        public void OnLeftClick_LaMismaUnidadOtraVez_NoVuelveAAvisar()
        {
            _selection.OnLeftClick(A, _roster);

            Assert.AreEqual(SelectionClickResult.Selected, _selection.OnLeftClick(A, _roster));

            Assert.AreEqual(1, _changes.Count);
        }

        [Test]
        public void OnLeftClick_OtraUnidad_CambiaLaSeleccion()
        {
            _selection.OnLeftClick(A, _roster);

            _selection.OnLeftClick(B, _roster);

            Assert.AreEqual(_second.Id, _selection.Selected);
            Assert.AreEqual(2, _changes.Count);
        }

        [Test]
        public void OnLeftClick_CasillaSinNada_Deselecciona()
        {
            // Decisión 23-10: clic izquierdo en algo no seleccionable deselecciona
            _selection.OnLeftClick(A, _roster);

            SelectionClickResult result = _selection.OnLeftClick(Empty, _roster);

            Assert.AreEqual(SelectionClickResult.Deselected, result);
            Assert.IsNull(_selection.Selected);
            Assert.IsNull(_changes[_changes.Count - 1]);
        }

        [Test]
        public void OnLeftClick_SinSeleccionYSinNada_NoAvisa()
        {
            Assert.AreEqual(SelectionClickResult.Deselected, _selection.OnLeftClick(Empty, _roster));
            Assert.AreEqual(0, _changes.Count);
        }

        [Test]
        public void OnLeftClick_UnidadQueElFiltroNoPermite_SeTrataComoSiNoHubieraNada()
        {
            // Hueco para US-06: una unidad no vista no se puede seleccionar
            _selection.OnLeftClick(A, _roster);

            SelectionClickResult result = _selection.OnLeftClick(B, _roster, unit => false);

            Assert.AreEqual(SelectionClickResult.Deselected, result);
            Assert.IsNull(_selection.Selected);
        }

        // ---------- orden pendiente ----------

        [Test]
        public void OnLeftClick_ConOrdenPendiente_EsElObjetivoYNoCambiaLaSeleccion()
        {
            // Decisión 23-10: con una orden pendiente, el clic es su objetivo y no deselecciona
            _selection.OnLeftClick(A, _roster);
            _selection.BeginOrder(MoveAction);
            _changes.Clear();

            Assert.AreEqual(SelectionClickResult.OrderTarget, _selection.OnLeftClick(Empty, _roster));
            Assert.AreEqual(SelectionClickResult.OrderTarget, _selection.OnLeftClick(B, _roster));

            Assert.AreEqual(_first.Id, _selection.Selected);
            Assert.AreEqual(MoveAction, _selection.PendingOrder);
            Assert.AreEqual(0, _changes.Count);
        }

        [Test]
        public void BeginOrder_SinUnidadSeleccionada_Lanza()
        {
            Assert.Throws<InvalidOperationException>(() => _selection.BeginOrder(MoveAction));
        }

        [Test]
        public void BeginOrder_SinId_Lanza()
        {
            _selection.OnLeftClick(A, _roster);
            Assert.Throws<ArgumentException>(() => _selection.BeginOrder(""));
        }

        [Test]
        public void ClearPendingOrder_LaOrdenYaNoEsperaObjetivo()
        {
            _selection.OnLeftClick(A, _roster);
            _selection.BeginOrder(MoveAction);

            _selection.ClearPendingOrder();

            Assert.IsFalse(_selection.HasPendingOrder);
            Assert.AreEqual(SelectionClickResult.Deselected, _selection.OnLeftClick(Empty, _roster));
        }

        // ---------- Esc ----------

        [Test]
        public void OnEscape_ConOrdenPendiente_LaCancelaYConservaLaSeleccion()
        {
            _selection.OnLeftClick(A, _roster);
            _selection.BeginOrder(MoveAction);

            Assert.AreEqual(SelectionEscapeResult.OrderCancelled, _selection.OnEscape());

            Assert.IsFalse(_selection.HasPendingOrder);
            Assert.AreEqual(_first.Id, _selection.Selected);
        }

        [Test]
        public void OnEscape_SinOrdenPendiente_Deselecciona()
        {
            _selection.OnLeftClick(A, _roster);

            Assert.AreEqual(SelectionEscapeResult.Deselected, _selection.OnEscape());

            Assert.IsNull(_selection.Selected);
        }

        [Test]
        public void OnEscape_SinNada_NoHaceNada()
        {
            Assert.AreEqual(SelectionEscapeResult.Nothing, _selection.OnEscape());
            Assert.AreEqual(0, _changes.Count);
        }

        [Test]
        public void OnEscape_DosVecesConOrden_PrimeroCancelaYLuegoDeselecciona()
        {
            _selection.OnLeftClick(A, _roster);
            _selection.BeginOrder(MoveAction);

            Assert.AreEqual(SelectionEscapeResult.OrderCancelled, _selection.OnEscape());
            Assert.AreEqual(SelectionEscapeResult.Deselected, _selection.OnEscape());
        }

        // ---------- Tab ----------

        [Test]
        public void SelectNextWithoutOrders_SinSeleccion_ElegiraLaPrimeraDelBando()
        {
            Assert.IsTrue(_selection.SelectNextWithoutOrders(_roster, Faction.Rebel));

            Assert.AreEqual(_first.Id, _selection.Selected);
        }

        [Test]
        public void SelectNextWithoutOrders_RecorreLasUnidadesSinOrdenesYDaLaVuelta()
        {
            _selection.SelectNextWithoutOrders(_roster, Faction.Rebel);
            _selection.SelectNextWithoutOrders(_roster, Faction.Rebel);
            Assert.AreEqual(_second.Id, _selection.Selected);

            _selection.SelectNextWithoutOrders(_roster, Faction.Rebel);

            Assert.AreEqual(_first.Id, _selection.Selected);
        }

        [Test]
        public void SelectNextWithoutOrders_ConUnaConOrdenes_LaSalta()
        {
            _first.HasOrders = true;

            _selection.SelectNextWithoutOrders(_roster, Faction.Rebel);

            Assert.AreEqual(_second.Id, _selection.Selected);
        }

        [Test]
        public void SelectNextWithoutOrders_NoQuedaNinguna_DevuelveFalsoYNoCambiaNada()
        {
            _selection.OnLeftClick(A, _roster);
            _first.HasOrders = true;
            _second.HasOrders = true;
            _changes.Clear();

            Assert.IsFalse(_selection.SelectNextWithoutOrders(_roster, Faction.Rebel));

            Assert.AreEqual(_first.Id, _selection.Selected);
            Assert.AreEqual(0, _changes.Count);
        }

        [Test]
        public void SelectNextWithoutOrders_CambiarDeUnidad_DescartaLaOrdenPendiente()
        {
            _selection.OnLeftClick(A, _roster);
            _selection.BeginOrder(MoveAction);

            _selection.SelectNextWithoutOrders(_roster, Faction.Rebel);

            Assert.AreEqual(_second.Id, _selection.Selected);
            Assert.IsFalse(_selection.HasPendingOrder);
        }

        // ---------- retirada ----------

        [Test]
        public void OnUnitRemoved_LaSeleccionada_SeDeselecciona()
        {
            _selection.OnLeftClick(A, _roster);

            _selection.OnUnitRemoved(_first.Id);

            Assert.IsNull(_selection.Selected);
        }

        [Test]
        public void OnUnitRemoved_OtraUnidad_NoCambiaNada()
        {
            _selection.OnLeftClick(A, _roster);

            _selection.OnUnitRemoved(_second.Id);

            Assert.AreEqual(_first.Id, _selection.Selected);
        }
    }
}
