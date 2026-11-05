using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>Costo multi-recurso inmutable (11_TDD §6.5).</summary>
    public class ResourceCostTests
    {
        [Test]
        public void None_NoTieneNingunRecurso()
        {
            Assert.IsTrue(ResourceCost.None.IsEmpty);
            for (int i = 0; i < ResourceTypes.Count; i++)
                Assert.AreEqual(Fixed4.Zero, ResourceCost.None.Get(ResourceTypes.At(i)));
        }

        [Test]
        public void With_DevuelveUnaCopiaYNoCambiaElOriginal()
        {
            ResourceCost original = ResourceCost.None;

            ResourceCost changed = original.With(ResourceType.Powder, Fixed4.FromUnits(2));

            Assert.AreEqual(Fixed4.Zero, original.Get(ResourceType.Powder));
            Assert.AreEqual(Fixed4.FromUnits(2), changed.Get(ResourceType.Powder));
            Assert.IsFalse(changed.IsEmpty);
        }

        [Test]
        public void With_CadaRecurso_GuardaSuPropiaCantidad()
        {
            ResourceCost cost = ResourceCost.None
                .With(ResourceType.Food, Fixed4.FromUnits(1))
                .With(ResourceType.Wood, Fixed4.FromUnits(2))
                .With(ResourceType.Metal, Fixed4.FromUnits(3))
                .With(ResourceType.Powder, Fixed4.FromUnits(4))
                .With(ResourceType.Textiles, Fixed4.FromUnits(5));

            for (int i = 0; i < ResourceTypes.Count; i++)
                Assert.AreEqual(Fixed4.FromUnits(i + 1), cost.Get(ResourceTypes.At(i)));
        }

        [Test]
        public void With_Negativo_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => ResourceCost.None.With(ResourceType.Food, Fixed4.FromQuarters(-1)));
        }

        [Test]
        public void Get_RecursoQueNoExiste_LanzaExcepcion()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => ResourceCost.None.Get((ResourceType)99));
        }
    }
}
