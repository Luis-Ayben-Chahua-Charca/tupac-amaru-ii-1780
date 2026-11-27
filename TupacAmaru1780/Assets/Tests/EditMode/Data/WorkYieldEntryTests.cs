using System;
using NUnit.Framework;
using TupacAmaru.Data.Config;
using TupacAmaru.Data.Economy;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>El bloque de trabajo del Inspector (#9; 03_Balance §7.5): ciclo 0 = no se trabaja; si no, el WorkYield del Dominio.</summary>
    public class WorkYieldEntryTests
    {
        private static GameBalanceConfig.ResourceAmountEntry Amount(ResourceType type, float amount) =>
            new GameBalanceConfig.ResourceAmountEntry { Type = type, Amount = amount };

        [Test]
        public void ToWorkYield_Ciclo0_NoSeTrabaja()
        {
            Assert.IsNull(new WorkYieldEntry().ToWorkYield("prueba"));
        }

        [Test]
        public void ToWorkYield_CorralDeTinta_CicloRendimientoYDestino() // 03_Balance §7.5: 2 turnos, Comida 4 y Textiles 2
        {
            var entry = new WorkYieldEntry
            {
                CycleTurns = 2,
                Yield = new[] { Amount(ResourceType.Food, 4f), Amount(ResourceType.Textiles, 2f) }
            };

            WorkYield work = entry.ToWorkYield("corral_tinta");
            Assert.AreEqual(2, work.CycleTurns);
            Assert.AreEqual(Fixed4.FromUnits(4), work.Yield.Get(ResourceType.Food));
            Assert.AreEqual(Fixed4.FromUnits(2), work.Yield.Get(ResourceType.Textiles));
            Assert.IsFalse(work.ToCarry);
        }

        [Test]
        public void ToWorkYield_RecursoRepetido_FallaConElAsset()
        {
            var entry = new WorkYieldEntry
            {
                CycleTurns = 2,
                Yield = new[] { Amount(ResourceType.Food, 4f), Amount(ResourceType.Food, 1f) }
            };
            var error = Assert.Throws<InvalidOperationException>(() => entry.ToWorkYield("frutales"));
            StringAssert.Contains("frutales", error.Message);
        }

        [Test]
        public void ToWorkYield_CicloSinRendimiento_FallaConElAsset()
        {
            var error = Assert.Throws<InvalidOperationException>(() => new WorkYieldEntry { CycleTurns = 2 }.ToWorkYield("obraje"));
            StringAssert.Contains("obraje", error.Message);
        }
    }
}
