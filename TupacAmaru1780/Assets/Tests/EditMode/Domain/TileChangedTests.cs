using System;
using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Core.Events;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.State;

namespace TupacAmaru.Tests.EditMode
{
    public class TileChangedTests
    {
        [Test]
        public void Constructor_SinCapas_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new TileChanged(0, "prueba", HexCoord.Zero, TileLayers.None));
        }

        [Test]
        public void Affects_CapaIncluida_EsVerdadero()
        {
            var e = new TileChanged(0, "prueba", new HexCoord(1, 2), TileLayers.Road | TileLayers.River);

            Assert.IsTrue(e.Affects(TileLayers.Road));
            Assert.IsTrue(e.Affects(TileLayers.River | TileLayers.Relief));
            Assert.IsFalse(e.Affects(TileLayers.Relief | TileLayers.Cover));
            Assert.AreEqual(new HexCoord(1, 2), e.Coord);
        }

        [Test]
        public void EventBus_EntregaTileChangedASusSuscriptores()
        {
            var bus = new EventBus();
            var received = new List<TileChanged>();
            using (bus.Subscribe<TileChanged>(received.Add))
            {
                bus.Publish(new TileChanged(3, "camino nuevo", new HexCoord(0, 1), TileLayers.Road));
            }

            Assert.AreEqual(1, received.Count);
            Assert.AreEqual(TileLayers.Road, received[0].Layers);
            Assert.AreEqual(3, received[0].Turn);
        }
    }
}
