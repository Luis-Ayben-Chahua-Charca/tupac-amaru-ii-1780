using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Tests.EditMode
{
    public class ResourceRulesTests
    {
        [Test]
        public void CreateNode_StockCeroEnLaDefinicion_EsSinLimite() // 11_TDD §4.1: 0 = sin límite
        {
            ResourceNode node = TestConfigBuilder.NodeOf("maiz");
            Assert.AreEqual(WorkKind.Harvest, node.WorkKind);
            Assert.IsNull(node.RemainingStock);
            Assert.IsTrue(node.IsUnlimited);
            Assert.IsFalse(node.IsDepleted);
        }

        [Test]
        public void CreateNode_Frutales_ArrancaConDoceDeStock()
        {
            ResourceNode node = TestConfigBuilder.NodeOf("frutales");
            Assert.AreEqual(WorkKind.Gather, node.WorkKind);
            Assert.AreEqual(Fixed4.FromUnits(12), node.RemainingStock);
            Assert.IsFalse(node.IsUnlimited);
        }

        [Test]
        public void ResourceNode_StockCeroEnElEstado_EsAgotadoYNoSinLimite() // nunca 0 = sin límite en el estado
        {
            var node = new ResourceNode("frutales", WorkKind.Gather, Fixed4.Zero);
            Assert.IsTrue(node.IsDepleted);
            Assert.IsFalse(node.IsUnlimited);
        }

        [Test]
        public void ResourceNode_StockNegativo_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() =>
                new ResourceNode("frutales", WorkKind.Gather, Fixed4.FromQuarters(-1)));
        }

        [Test]
        public void ResourceRules_StockNegativo_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() =>
                new ResourceRules("frutales", WorkKind.Gather, Fixed4.FromQuarters(-1)));
        }

        [Test]
        public void ResourceRules_SinId_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new ResourceRules("", WorkKind.Gather, Fixed4.Zero));
        }
    }
}
