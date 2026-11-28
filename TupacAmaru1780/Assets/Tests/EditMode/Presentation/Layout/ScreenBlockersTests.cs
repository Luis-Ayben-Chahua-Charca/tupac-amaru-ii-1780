using NUnit.Framework;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Zonas de la interfaz que no dejan pasar el clic al mapa (corrección de #30): un botón sobre el mapa no debe ordenar también a la
    /// casilla de debajo. El mapa consulta en <c>Update</c> lo dibujado en el fotograma anterior.
    /// </summary>
    public class ScreenBlockersTests
    {
        [Test]
        public void Contains_PointInsideAreaDrawnLastFrame_IsBlocked()
        {
            var blockers = new ScreenBlockers();
            blockers.Add(10, 100f, 500f, 200f, 80f);

            Assert.IsTrue(blockers.Contains(11, 150f, 520f));
            Assert.IsFalse(blockers.Contains(11, 50f, 520f));
        }

        [Test]
        public void Contains_AreaNoLongerDrawn_StopsBlockingTheFrameAfter()
        {
            var blockers = new ScreenBlockers();
            blockers.Add(10, 0f, 0f, 50f, 50f);

            Assert.IsTrue(blockers.Contains(11, 10f, 10f));
            Assert.IsFalse(blockers.Contains(12, 10f, 10f));
        }

        [Test]
        public void Add_NewFrame_KeepsPreviousFrameUntilItIsTwoFramesOld()
        {
            var blockers = new ScreenBlockers();
            blockers.Add(10, 0f, 0f, 50f, 50f);
            blockers.Add(11, 200f, 0f, 50f, 50f);

            Assert.IsTrue(blockers.Contains(11, 10f, 10f));     // lo del 10 sigue valiendo en el 11
            Assert.IsTrue(blockers.Contains(12, 210f, 10f));
            Assert.IsFalse(blockers.Contains(12, 10f, 10f));    // lo del 10 ya no en el 12
        }

        [Test]
        public void Add_EmptyArea_IsIgnored_AndClearForgetsAll()
        {
            var blockers = new ScreenBlockers();
            blockers.Add(1, 0f, 0f, 0f, 10f);
            Assert.IsFalse(blockers.Contains(1, 0f, 0f));

            blockers.Add(2, 0f, 0f, 10f, 10f);
            blockers.Clear();
            Assert.IsFalse(blockers.Contains(2, 5f, 5f));
        }
    }
}
