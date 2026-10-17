using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;

namespace TupacAmaru.Tests.EditMode
{
    public class MapLoaderTests
    {
        private const int Width = 6;
        private const int Height = 4;

        private static TileSpec Plain() => new TileSpec { Terrain = "valle" };

        private static MapSpec NewSpec(out TileSpec[] tiles, OffsetCoord? plaza = null)
        {
            tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = Plain();
            return new MapSpec(Width, Height, tiles, plaza ?? new OffsetCoord(2, 1));
        }

        private static int Index(int col, int row) => row * Width + col;

        [Test]
        public void Load_ZonaDelCuscoYPlaza_IsInZoneEsCorrecto() // TC-MAP-10
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(2, 1)].Zone = ZoneKind.CityCusco;
            tiles[Index(3, 1)].Zone = ZoneKind.CityCusco;
            tiles[Index(0, 3)].Zone = ZoneKind.Town;

            MapData map = MapLoader.Load(spec);

            Assert.IsTrue(map.IsInZone(new OffsetCoord(2, 1).ToHex(), ZoneKind.CityCusco));
            Assert.IsTrue(map.IsInZone(new OffsetCoord(3, 1).ToHex(), ZoneKind.CityCusco));
            Assert.IsFalse(map.IsInZone(new OffsetCoord(0, 3).ToHex(), ZoneKind.CityCusco));
            Assert.IsTrue(map.IsInZone(new OffsetCoord(0, 3).ToHex(), ZoneKind.Town));
        }

        [Test]
        public void Load_PlazaDeArmas_EstaDentroDeLaZonaDelCusco() // TC-MAP-10
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles, new OffsetCoord(2, 1));
            tiles[Index(2, 1)].Zone = ZoneKind.CityCusco;

            MapData map = MapLoader.Load(spec);

            Assert.AreEqual(new OffsetCoord(2, 1).ToHex(), map.PlazaDeArmas);
            Assert.IsTrue(map.IsInZone(map.PlazaDeArmas, ZoneKind.CityCusco));
        }

        [Test]
        public void IsInZone_FueraDelMapa_EsFalso()
        {
            MapData map = MapLoader.Load(NewSpec(out _));
            Assert.IsFalse(map.IsInZone(new HexCoord(99, 99), ZoneKind.CityCusco));
        }

        [Test]
        public void Load_StockDeMaderaYDefensa_SeCarganComoSePintaron() // TC-MAP-12
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(1, 1)].Cover = CoverType.Forest;
            tiles[Index(1, 1)].WoodStockQuarters = Fixed4.FromUnits(30).Quarters; // ejemplo de 12_QA TC-MAP-12
            tiles[Index(2, 1)].Zone = ZoneKind.CityCusco;
            tiles[Index(2, 1)].DefenseBonus = 2;  // 01_GDD, Fortificación: Cusco +2 (DA-49)
            tiles[Index(4, 2)].Relief = Relief.Hill;
            tiles[Index(4, 2)].DefenseBonus = 3;  // 01_GDD, Fortificación: Sacsayhuamán +3 (DA-49)

            MapData map = MapLoader.Load(spec);

            Assert.AreEqual(Fixed4.FromUnits(30), map.Grid.Get(new OffsetCoord(1, 1).ToHex()).WoodStock);
            Assert.AreEqual(2, map.Grid.Get(new OffsetCoord(2, 1).ToHex()).DefenseBonus);
            Assert.AreEqual(3, map.Grid.Get(new OffsetCoord(4, 2).ToHex()).DefenseBonus);
            Assert.AreEqual(0, map.Grid.Get(new OffsetCoord(0, 0).ToHex()).DefenseBonus);
        }

        [Test]
        public void Load_RecursoYEdificio_SeCargan()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(0, 0)].ResourceId = "ovejas";
            tiles[Index(0, 0)].ResourceStockQuarters = 12 * 4;
            tiles[Index(1, 0)].BuildingId = "tambo";

            MapData map = MapLoader.Load(spec);

            Tile sheep = map.Grid.Get(new OffsetCoord(0, 0).ToHex());
            Assert.AreEqual("ovejas", sheep.Resource.Id);
            Assert.AreEqual(Fixed4.FromUnits(12), sheep.Resource.RemainingStock);
            Assert.AreEqual("tambo", map.Grid.Get(new OffsetCoord(1, 0).ToHex()).Building.DefinitionId);
            Assert.IsNull(map.Grid.Get(new OffsetCoord(2, 0).ToHex()).Building);
        }

        [Test]
        public void Load_Caminos_RecalculaLasMascaras()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(1, 1)].Road = RoadLevel.RoyalRoad;
            tiles[Index(2, 1)].Road = RoadLevel.RoyalRoad;

            MapData map = MapLoader.Load(spec);

            Assert.IsTrue(map.Grid.Get(new OffsetCoord(1, 1).ToHex()).RoadMask.Has(0));
            Assert.IsTrue(map.Grid.Get(new OffsetCoord(2, 1).ToHex()).RoadMask.Has(3));
        }

        [Test]
        public void Load_RioAsimetrico_ConservaLosBitsTalComoVienen() // base de TC-MAP-15 (validador en US-12)
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(1, 1)].RiverBits = 1; // bit 0 (E) sin su par en la vecina

            MapData map = MapLoader.Load(spec);

            Assert.IsTrue(map.Grid.Get(new OffsetCoord(1, 1).ToHex()).RiverMask.Has(0));
            Assert.AreEqual(0, map.Grid.Get(new OffsetCoord(2, 1).ToHex()).RiverMask.Bits);
        }

        [Test]
        public void IsDestructible_ZonaDelCusco_EsFalso() // I1, TC-INV-01 (propiedad de la casilla)
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(2, 1)].Zone = ZoneKind.CityCusco;
            tiles[Index(3, 1)].Zone = ZoneKind.Town;

            MapData map = MapLoader.Load(spec);

            Assert.IsFalse(map.Grid.Get(new OffsetCoord(2, 1).ToHex()).IsDestructible);
            Assert.IsTrue(map.Grid.Get(new OffsetCoord(3, 1).ToHex()).IsDestructible);
            Assert.IsTrue(map.Grid.Get(new OffsetCoord(0, 0).ToHex()).IsDestructible);
        }

        [Test]
        public void Load_CantidadDeCasillasIncorrecta_LanzaExcepcion()
        {
            var spec = new MapSpec(Width, Height, new TileSpec[3], OffsetCoord.FromHex(HexCoord.Zero));
            Assert.Throws<ArgumentException>(() => MapLoader.Load(spec));
        }

        [Test]
        public void Load_PlazaFueraDelMapa_LanzaExcepcion()
        {
            MapSpec spec = NewSpec(out _, new OffsetCoord(Width, 0));
            Assert.Throws<ArgumentException>(() => MapLoader.Load(spec));
        }

        [Test]
        public void Load_CasillaSinTerreno_LanzaExcepcion()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(3, 3)].Terrain = "";
            Assert.Throws<ArgumentException>(() => MapLoader.Load(spec));
        }

        [Test]
        public void Load_StockNegativo_LanzaExcepcion()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(0, 0)].WoodStockQuarters = -1;
            Assert.Throws<ArgumentException>(() => MapLoader.Load(spec));
        }
    }
}
