using System;
using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>Reserva y objetos iniciales (US-10; 03_Balance §7.4). Los ids de objeto son datos de prueba.</summary>
    public class InitialStockTests
    {
        // 03_Balance §7.4: 3 mosquetes, 4 lanzas, 4 huaracas, 1 montura, 2 alforjas, 1 equipo de explorador.
        private static List<KeyValuePair<string, int>> DepotItems() => new List<KeyValuePair<string, int>>
        {
            new KeyValuePair<string, int>("objeto_a", 3),
            new KeyValuePair<string, int>("objeto_b", 4),
            new KeyValuePair<string, int>("objeto_c", 4),
            new KeyValuePair<string, int>("objeto_d", 1),
            new KeyValuePair<string, int>("objeto_e", 2),
            new KeyValuePair<string, int>("objeto_f", 1)
        };

        private static FactionStockpile NewStockpile() =>
            new FactionStockpile(new ResourcePool(EconomyFixture.Caps()), new Depot());

        [Test]
        public void ApplyTo_ReservaInicialDeTinta_CoincideConElBalance()
        {
            // TC-RES-05: 40 / 10 / 6 / 12 / 6 (03_Balance §7.4) y los objetos del Depósito.
            var stock = new InitialStock(EconomyFixture.InitialReserve(), DepotItems());
            FactionStockpile stockpile = NewStockpile();

            stock.ApplyTo(stockpile);

            Assert.AreEqual(Fixed4.FromUnits(40), stockpile.Resources.Get(ResourceType.Food));
            Assert.AreEqual(Fixed4.FromUnits(10), stockpile.Resources.Get(ResourceType.Wood));
            Assert.AreEqual(Fixed4.FromUnits(6), stockpile.Resources.Get(ResourceType.Metal));
            Assert.AreEqual(Fixed4.FromUnits(12), stockpile.Resources.Get(ResourceType.Powder));
            Assert.AreEqual(Fixed4.FromUnits(6), stockpile.Resources.Get(ResourceType.Textiles));
            Assert.AreEqual(3, stockpile.Depot.Count("objeto_a"));
            Assert.AreEqual(4, stockpile.Depot.Count("objeto_b"));
            Assert.AreEqual(4, stockpile.Depot.Count("objeto_c"));
            Assert.AreEqual(1, stockpile.Depot.Count("objeto_d"));
            Assert.AreEqual(2, stockpile.Depot.Count("objeto_e"));
            Assert.AreEqual(1, stockpile.Depot.Count("objeto_f"));
        }

        [Test]
        public void ApplyTo_ReservaSobreElTope_LanzaYNoCargaNada()
        {
            // 03_Balance §7.4: tope de Metal 50; un dato de 51 es un error, no se pierde el sobrante en silencio.
            ResourceCost tooMuch = EconomyFixture.InitialReserve().With(ResourceType.Metal, Fixed4.FromUnits(51));
            var stock = new InitialStock(tooMuch, DepotItems());
            FactionStockpile stockpile = NewStockpile();

            var ex = Assert.Throws<InvalidOperationException>(() => stock.ApplyTo(stockpile));

            StringAssert.Contains("Metal", ex.Message);
            Assert.AreEqual(Fixed4.Zero, stockpile.Resources.Get(ResourceType.Food));
            Assert.AreEqual(0, stockpile.Depot.TypeCount);
        }

        [Test]
        public void ApplyTo_ReservaEnElTopeExacto_EsValida()
        {
            ResourceCost atCap = ResourceCost.None.With(ResourceType.Food, Fixed4.FromUnits(100)); // 03_Balance §7.4
            FactionStockpile stockpile = NewStockpile();

            new InitialStock(atCap, new List<KeyValuePair<string, int>>()).ApplyTo(stockpile);

            Assert.AreEqual(Fixed4.FromUnits(100), stockpile.Resources.Get(ResourceType.Food));
        }

        [Test]
        public void Constructor_ObjetoRepetido_Lanza()
        {
            var items = DepotItems();
            items.Add(new KeyValuePair<string, int>("objeto_a", 1));

            Assert.Throws<ArgumentException>(() => new InitialStock(ResourceCost.None, items));
        }

        [Test]
        public void Constructor_CantidadCeroONegativa_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new InitialStock(
                ResourceCost.None, new[] { new KeyValuePair<string, int>("objeto_a", 0) }));
            Assert.Throws<ArgumentException>(() => new InitialStock(
                ResourceCost.None, new[] { new KeyValuePair<string, int>("objeto_a", -2) }));
        }

        [Test]
        public void Constructor_IdVacio_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new InitialStock(
                ResourceCost.None, new[] { new KeyValuePair<string, int>("", 1) }));
        }

        [Test]
        public void Constructor_SinObjetos_EsValido()
        {
            var stock = new InitialStock(EconomyFixture.InitialReserve(), new List<KeyValuePair<string, int>>());

            Assert.AreEqual(0, stock.DepotItems.Count);
        }
    }
}
