using System;
using NUnit.Framework;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>Recetas de los objetos (#32; 03_Balance §7.7; base ItemDefinition y producedAt, decisión 26-11).</summary>
    public class ItemRulesTests
    {
        private static readonly BuildingRules Herreria = new BuildingRules(
            "herreria", new[] { TerrainIds.Ciudad, TerrainIds.Valle }, new[] { Relief.Flat, Relief.Hill }, null,
            new[] { BuildingAbility.Fabrication(1, 0) });                       // 03_Balance §7.7: 1 ranura

        private static readonly BuildingRules Deposito = new BuildingRules(
            "deposito", new[] { TerrainIds.Ciudad, TerrainIds.Valle }, new[] { Relief.Flat, Relief.Hill }, null,
            new[] { BuildingAbility.Of(BuildingAbilityKind.Equip) });

        private static ResourceCost Cost(int wood = 0, int metal = 0, int powder = 0, int textiles = 0) => ResourceCost.None
            .With(ResourceType.Wood, Fixed4.FromUnits(wood))
            .With(ResourceType.Metal, Fixed4.FromUnits(metal))
            .With(ResourceType.Powder, Fixed4.FromUnits(powder))
            .With(ResourceType.Textiles, Fixed4.FromUnits(textiles));

        [Test]
        public void Taclla_UnaMaderaYUnMetalEnUnTurnoEnLaHerreria()
        {
            // 03_Balance §7.7: Taclla 1 Madera + 1 Metal, 1 turno.
            var taclla = new ItemRules("taclla", Cost(wood: 1, metal: 1), 1, "herreria");

            Assert.IsTrue(taclla.IsCraftable);
            Assert.AreEqual(Fixed4.FromUnits(1), taclla.Cost.Get(ResourceType.Wood));
            Assert.AreEqual(Fixed4.FromUnits(1), taclla.Cost.Get(ResourceType.Metal));
            Assert.AreEqual(1, taclla.BaseTurns);
            Assert.IsTrue(taclla.CanBeMadeAt(Herreria));
        }

        [Test]
        public void Mosquete_EsLaRecetaMasCara()
        {
            // 03_Balance §7.7: 2 Madera + 3 Metal + 3 Pólvora + 1 Textil, 3 turnos.
            var mosquete = new ItemRules("mosquete", Cost(2, 3, 3, 1), 3, "herreria");

            Assert.AreEqual(Fixed4.FromUnits(3), mosquete.Cost.Get(ResourceType.Powder));
            Assert.AreEqual(3, mosquete.BaseTurns);
        }

        [Test]
        public void CanBeMadeAt_OtroEdificioOSinFabrication_EsFalso()
        {
            var lazo = new ItemRules("lazo", Cost(textiles: 1), 1, "obraje");   // 03_Balance §7.7: Obraje
            var falsaHerreria = new BuildingRules("herreria", new[] { TerrainIds.Valle }, new[] { Relief.Flat });

            Assert.IsFalse(lazo.CanBeMadeAt(Herreria), "el lazo es del Obraje");
            Assert.IsFalse(new ItemRules("hacha", Cost(1, 1), 1, "herreria").CanBeMadeAt(falsaHerreria), "sin Fabrication");
            Assert.IsFalse(new ItemRules("hacha", Cost(1, 1), 1, "herreria").CanBeMadeAt(Deposito));
        }

        [Test]
        public void NotCraftable_SinCostoNiTurnos()
        {
            ItemRules horse = ItemRules.NotCraftable("caballo_ensillado");

            Assert.IsFalse(horse.IsCraftable);
            Assert.IsNull(horse.ProducedAt);
            Assert.IsTrue(horse.Cost.IsEmpty);
            Assert.IsFalse(horse.CanBeMadeAt(Herreria));
        }

        [Test]
        public void Constructor_SeFabricaConCeroTurnos_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ItemRules("taclla", Cost(1, 1), 0, "herreria"));
        }

        [Test]
        public void Constructor_CostoSinEdificio_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new ItemRules("taclla", Cost(1, 1), 1, null));
            Assert.Throws<ArgumentException>(() => new ItemRules("taclla", ResourceCost.None, 1, ""));
        }

        [Test]
        public void Constructor_SinId_Lanza()
        {
            Assert.Throws<ArgumentException>(() => ItemRules.NotCraftable(""));
        }
    }
}
