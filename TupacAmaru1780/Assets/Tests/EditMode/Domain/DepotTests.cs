using System;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>Inventario de objetos del Depósito (US-10; 12_Plan §4.8). Los ids son datos de prueba, no de contenido.</summary>
    public class DepotTests
    {
        [Test]
        public void Add_ObjetoNuevo_AparecaConLaCantidadCorrecta()
        {
            // TC-RES-08: la entrega de producción deja el objeto en el inventario.
            var depot = new Depot();

            depot.Add("objeto_a", 3);

            Assert.AreEqual(3, depot.Count("objeto_a"));
        }

        [Test]
        public void Add_ObjetoExistente_SumaALaCantidad()
        {
            // TC-RES-08.
            var depot = new Depot();
            depot.Add("objeto_a", 3);

            depot.Add("objeto_a", 2);

            Assert.AreEqual(5, depot.Count("objeto_a"));
        }

        [Test]
        public void Count_ObjetoQueNoHay_EsCero()
        {
            Assert.AreEqual(0, new Depot().Count("objeto_a"));
            Assert.AreEqual(0, new Depot().Count(null));
        }

        [Test]
        public void TryRemove_HayLosSuficientes_RestaLaCantidad()
        {
            var depot = new Depot();
            depot.Add("objeto_a", 4);

            bool removed = depot.TryRemove("objeto_a", 3);

            Assert.IsTrue(removed);
            Assert.AreEqual(1, depot.Count("objeto_a"));
        }

        [Test]
        public void TryRemove_SacarTodo_QuitaElTipoDelInventario()
        {
            var depot = new Depot();
            depot.Add("objeto_a", 2);

            Assert.IsTrue(depot.TryRemove("objeto_a", 2));

            Assert.AreEqual(0, depot.Count("objeto_a"));
            Assert.AreEqual(0, depot.TypeCount);
        }

        [Test]
        public void TryRemove_NoHayLosSuficientes_RechazaYNoCambiaNada()
        {
            // Nunca negativo (I2): N + 1 sobre N existentes.
            var depot = new Depot();
            depot.Add("objeto_a", 2);

            bool removed = depot.TryRemove("objeto_a", 3);

            Assert.IsFalse(removed);
            Assert.AreEqual(2, depot.Count("objeto_a"));
        }

        [Test]
        public void TryRemove_ObjetoQueNoHay_Rechaza()
        {
            Assert.IsFalse(new Depot().TryRemove("objeto_a", 1));
        }

        [Test]
        public void Items_SeRecorreEnOrdenDeId()
        {
            // 11_TDD §9 (I15): iterar siempre por id.
            var depot = new Depot();
            depot.Add("c", 1);
            depot.Add("a", 2);
            depot.Add("b", 3);

            string[] ids = depot.Items.Select(pair => pair.Key).ToArray();

            CollectionAssert.AreEqual(new[] { "a", "b", "c" }, ids);
        }

        [Test]
        public void Add_CantidadCeroONegativa_LanzaExcepcion()
        {
            var depot = new Depot();

            Assert.Throws<ArgumentOutOfRangeException>(() => depot.Add("objeto_a", 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => depot.Add("objeto_a", -1));
        }

        [Test]
        public void Add_IdVacio_LanzaExcepcion()
        {
            var depot = new Depot();

            Assert.Throws<ArgumentException>(() => depot.Add("", 1));
            Assert.Throws<ArgumentException>(() => depot.Add(null, 1));
        }
    }
}
