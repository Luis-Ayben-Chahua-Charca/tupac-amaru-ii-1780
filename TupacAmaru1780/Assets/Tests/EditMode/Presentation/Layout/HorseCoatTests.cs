using NUnit.Framework;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>Pelaje estable del caballo suelto (#34; decisión del Planificador, 29-11): id módulo la cantidad de prefabs.</summary>
    public class HorseCoatTests
    {
        [Test]
        public void IndexFor_ThreeCoats_CyclesByHorseId()
        {
            Assert.AreEqual(1, HorseCoat.IndexFor(1, 3));
            Assert.AreEqual(2, HorseCoat.IndexFor(2, 3));
            Assert.AreEqual(0, HorseCoat.IndexFor(3, 3));
            Assert.AreEqual(1, HorseCoat.IndexFor(4, 3));
        }

        [Test]
        public void IndexFor_SameHorse_AlwaysSameCoat()
        {
            Assert.AreEqual(HorseCoat.IndexFor(7, 3), HorseCoat.IndexFor(7, 3));
        }

        [Test]
        public void IndexFor_NoCoats_IsMinusOne()
        {
            Assert.AreEqual(-1, HorseCoat.IndexFor(5, 0));
        }
    }
}
