using System;
using NUnit.Framework;
using TupacAmaru.Core.Events;
using TupacAmaru.Core.Hud;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Cifras de recursos de Z1 (#10; 13_Wireframes §3: «la cifra es la reserva general»): el HUD lee la reserva del bando del jugador
    /// y solo se actualiza con <see cref="ResourcesChanged"/> (TC-HUD-04: nada se calcula por fotograma).
    /// </summary>
    public class HudResourcesTests
    {
        private sealed class Fixture
        {
            public readonly EventBus Bus = new EventBus();
            public readonly FactionStockpiles Stockpiles = new FactionStockpiles(EconomyFixture.Caps());
            public readonly HudState Hud;
            public int Changes;

            public Fixture(bool withEconomy = true)
            {
                Stockpiles.Get(Faction.Rebel).Resources.AddAll(EconomyFixture.InitialReserve());
                Hud = new HudState(
                    TestCalendarBuilder.Calendar(20), new UnitRoster(UnitTestCatalog.Build()), new SelectionState(), Bus, Faction.Rebel,
                    null, withEconomy ? Stockpiles : null);
                Hud.Changed += () => Changes++;
            }
        }

        [Test]
        public void Resource_ConReserva_DevuelveLaCifraDelBandoDelJugador()
        {
            // 03_Balance §7.4: Comida 40, Madera 10, Metal 6, Pólvora 12, Textiles 6.
            var fixture = new Fixture();

            Assert.IsTrue(fixture.Hud.HasResources);
            Assert.AreEqual(Fixed4.FromUnits(40), fixture.Hud.Resource(ResourceType.Food));
            Assert.AreEqual(Fixed4.FromUnits(12), fixture.Hud.Resource(ResourceType.Powder));
        }

        [Test]
        public void HasResources_SinEconomia_EsFalsoYResourceLanza()
        {
            // Decisión 31-10: sin economía las cifras del HUD siguen siendo «—».
            var fixture = new Fixture(withEconomy: false);

            Assert.IsFalse(fixture.Hud.HasResources);
            Assert.Throws<InvalidOperationException>(() => fixture.Hud.Resource(ResourceType.Food));
        }

        [Test]
        public void ResourcesChanged_DelBandoDelJugador_AvisaYLaCifraSeActualiza()
        {
            var fixture = new Fixture();
            fixture.Stockpiles.Get(Faction.Rebel).Resources.TrySpend(ResourceCost.None.With(ResourceType.Food, Fixed4.Half * 10));

            fixture.Bus.Publish(new ResourcesChanged(1, "Consumo de raciones", Faction.Rebel));

            Assert.AreEqual(1, fixture.Changes);
            Assert.AreEqual(Fixed4.FromUnits(35), fixture.Hud.Resource(ResourceType.Food)); // TC-RES-01: 40 − 10 × 0,5
        }

        [Test]
        public void ResourcesChanged_DelOtroBando_NoAvisa()
        {
            var fixture = new Fixture();

            fixture.Bus.Publish(new ResourcesChanged(1, "Reserva realista", Faction.Realist));

            Assert.AreEqual(0, fixture.Changes);
        }

        [Test]
        public void CambiarLaReservaSinEvento_NoAvisaAlHud()
        {
            // TC-HUD-04: el HUD cambia solo con eventos.
            var fixture = new Fixture();

            fixture.Stockpiles.Get(Faction.Rebel).Resources.Add(ResourceType.Wood, Fixed4.One);

            Assert.AreEqual(0, fixture.Changes);
        }

        [Test]
        public void Dispose_DejaDeEscucharResourcesChanged()
        {
            var fixture = new Fixture();
            fixture.Hud.Dispose();

            fixture.Bus.Publish(new ResourcesChanged(1, "Consumo", Faction.Rebel));

            Assert.AreEqual(0, fixture.Changes);
        }

        [Test]
        public void ResourcesChanged_SinCausa_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new ResourcesChanged(1, "", Faction.Rebel));
        }
    }
}
