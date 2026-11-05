using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>Reserva y Depósito por facción (decisión 24-10 y 05-11; 11_TDD §6.5).</summary>
    public class FactionStockpilesTests
    {
        [Test]
        public void Get_CadaBando_TieneSuPropiaReservaYDeposito()
        {
            var stockpiles = new FactionStockpiles(EconomyFixture.Caps());

            stockpiles.Get(Faction.Rebel).Resources.Add(ResourceType.Food, Fixed4.FromUnits(10));
            stockpiles.Get(Faction.Rebel).Depot.Add("objeto_a", 2);

            Assert.AreEqual(Fixed4.Zero, stockpiles.Get(Faction.Realist).Resources.Get(ResourceType.Food));
            Assert.AreEqual(0, stockpiles.Get(Faction.Realist).Depot.Count("objeto_a"));
            Assert.AreEqual(Fixed4.FromUnits(10), stockpiles.Get(Faction.Rebel).Resources.Get(ResourceType.Food));
        }

        [Test]
        public void Get_BandoRealista_ExisteVacioYConLosMismosTopes()
        {
            // Decisión 05-11: en el MVP solo la rebelde tiene datos; la realista no es un error.
            var stockpiles = new FactionStockpiles(EconomyFixture.Caps());

            FactionStockpile realist = stockpiles.Get(Faction.Realist);

            Assert.AreEqual(Fixed4.Zero, realist.Resources.Get(ResourceType.Metal));
            Assert.AreEqual(Fixed4.FromUnits(100), realist.Resources.CapOf(ResourceType.Food)); // 03_Balance §7.4
            Assert.AreEqual(0, realist.Depot.TypeCount);
        }

        [Test]
        public void Get_MismoBandoDosVeces_DevuelveLaMismaInstancia()
        {
            var stockpiles = new FactionStockpiles(EconomyFixture.Caps());

            Assert.AreSame(stockpiles.Get(Faction.Rebel), stockpiles.Get(Faction.Rebel));
        }

        [Test]
        public void Get_BandoQueNoExiste_LanzaExcepcion()
        {
            var stockpiles = new FactionStockpiles(EconomyFixture.Caps());

            Assert.Throws<ArgumentOutOfRangeException>(() => stockpiles.Get((Faction)99));
        }

        [Test]
        public void All_RecorreLosBandosEnOrdenDeLaEnumeracion()
        {
            var stockpiles = new FactionStockpiles(EconomyFixture.Caps());
            var seen = new System.Collections.Generic.List<Faction>();

            foreach (var pair in stockpiles.All()) seen.Add(pair.Key);

            CollectionAssert.AreEqual(new[] { Faction.Rebel, Faction.Realist }, seen);
        }
    }
}
