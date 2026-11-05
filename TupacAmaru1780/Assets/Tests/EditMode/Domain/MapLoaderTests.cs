using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;

namespace TupacAmaru.Tests.EditMode
{
    public class MapLoaderTests
    {
        private const int Width = 6;
        private const int Height = 4;
        private const string Cusco = "cusco";
        private const string Tinta = "tinta";

        private static TileSpec Plain() => new TileSpec { Terrain = "valle" };

        private static SettlementSpec[] Settlements() => new[]
        {
            new SettlementSpec { Id = Cusco, NameKey = "settlement.cusco", IsIndestructible = true },  // 11_TDD §5.4: solo el Cusco
            new SettlementSpec { Id = Tinta, NameKey = "settlement.tinta", IsIndestructible = false }
        };

        private static MapSpec NewSpec(out TileSpec[] tiles, OffsetCoord? plaza = null, SettlementSpec[] settlements = null)
        {
            tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = Plain();
            return new MapSpec(Width, Height, tiles, plaza ?? new OffsetCoord(2, 1), settlements ?? Settlements());
        }

        private static int Index(int col, int row) => row * Width + col;

        private static HexCoord Hex(int col, int row) => new OffsetCoord(col, row).ToHex();

        private static void PaintCusco(TileSpec[] tiles, params int[] indices)
        {
            foreach (int index in indices)
            {
                tiles[index].SettlementId = Cusco;
                tiles[index].Zone = ZoneKind.City;
            }
        }

        [Test]
        public void Load_ZonaDelCusco_IsInZoneEsCorrecto() // TC-MAP-10
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            PaintCusco(tiles, Index(2, 1), Index(3, 1));
            tiles[Index(0, 3)].SettlementId = Tinta;
            tiles[Index(0, 3)].Zone = ZoneKind.City;

            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            Assert.IsTrue(map.IsInZone(Hex(2, 1), new SettlementId(Cusco)));
            Assert.IsTrue(map.IsInZone(Hex(3, 1), new SettlementId(Cusco)));
            Assert.IsFalse(map.IsInZone(Hex(0, 3), new SettlementId(Cusco)));
            Assert.IsTrue(map.IsInZone(Hex(0, 3), new SettlementId(Tinta)));
            Assert.IsFalse(map.IsInZone(Hex(0, 0), new SettlementId(Cusco)));
        }

        [Test]
        public void Load_PlazaDeArmas_EstaDentroDeLaZonaDelCusco() // TC-MAP-10
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles, new OffsetCoord(2, 1));
            PaintCusco(tiles, Index(2, 1));

            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            Assert.AreEqual(Hex(2, 1), map.PlazaDeArmas);
            Assert.IsTrue(map.IsInZone(map.PlazaDeArmas.Value, new SettlementId(Cusco)));
        }

        [Test]
        public void Load_SinPlazaDeArmas_ElMapaCargaConPlazaNula() // decisión 22-10: la plaza es opcional
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            var withoutPlaza = new MapSpec(Width, Height, tiles, null, spec.Settlements);

            Assert.IsNull(MapLoader.Load(withoutPlaza, TestConfigBuilder.Resources()).PlazaDeArmas);
        }

        [Test]
        public void IsInZone_FueraDelMapa_EsFalso()
        {
            MapData map = MapLoader.Load(NewSpec(out _), TestConfigBuilder.Resources());
            Assert.IsFalse(map.IsInZone(new HexCoord(99, 99), new SettlementId(Cusco)));
        }

        [Test]
        public void Load_Pueblo_DerivaSuZonaEnOrdenDeIndice() // 11_TDD §5.4
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            PaintCusco(tiles, Index(3, 2), Index(2, 1), Index(4, 1)); // fuera de orden a propósito

            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            Settlement cusco = map.GetSettlement(new SettlementId(Cusco));
            CollectionAssert.AreEqual(new[] { Hex(2, 1), Hex(4, 1), Hex(3, 2) }, cusco.Zone);
            Assert.AreEqual(0, map.GetSettlement(new SettlementId(Tinta)).Zone.Count);
        }

        [Test]
        public void Load_Pueblo_ConservaIdNameKeyEIndestructibilidad()
        {
            MapData map = MapLoader.Load(NewSpec(out _), TestConfigBuilder.Resources());

            Settlement cusco = map.GetSettlement(new SettlementId(Cusco));
            Assert.AreEqual("settlement.cusco", cusco.NameKey);
            Assert.IsTrue(cusco.IsIndestructible);
            Assert.IsFalse(map.GetSettlement(new SettlementId(Tinta)).IsIndestructible);
            Assert.AreEqual(2, map.Settlements.Count);
        }

        [Test]
        public void Load_CasillaConPuebloInexistente_LanzaExcepcion()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(1, 1)].SettlementId = "fantasma";
            Assert.Throws<ArgumentException>(() => MapLoader.Load(spec, TestConfigBuilder.Resources()));
        }

        [Test]
        public void Load_PueblosConIdDuplicado_LanzaExcepcion()
        {
            var duplicated = new[]
            {
                new SettlementSpec { Id = Cusco, NameKey = "a" },
                new SettlementSpec { Id = Cusco, NameKey = "b" }
            };
            MapSpec spec = NewSpec(out _, settlements: duplicated);
            Assert.Throws<ArgumentException>(() => MapLoader.Load(spec, TestConfigBuilder.Resources()));
        }

        [Test]
        public void Load_StockDeMaderaYDefensa_SeCarganComoSePintaron() // TC-MAP-12
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(1, 1)].Cover = CoverType.Forest;
            tiles[Index(1, 1)].WoodStockQuarters = Fixed4.FromUnits(30).Quarters; // ejemplo de 12_QA TC-MAP-12
            PaintCusco(tiles, Index(2, 1));
            tiles[Index(2, 1)].DefenseBonus = 2;  // 01_GDD, Fortificación: Cusco +2 (DA-49)
            tiles[Index(4, 2)].Relief = Relief.Hill;
            tiles[Index(4, 2)].DefenseBonus = 3;  // 01_GDD, Fortificación: Sacsayhuamán +3 (DA-49)

            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            Assert.AreEqual(Fixed4.FromUnits(30), map.Grid.Get(Hex(1, 1)).WoodStock);
            Assert.AreEqual(2, map.Grid.Get(Hex(2, 1)).DefenseBonus);
            Assert.AreEqual(3, map.Grid.Get(Hex(4, 2)).DefenseBonus);
            Assert.AreEqual(0, map.Grid.Get(Hex(0, 0)).DefenseBonus);
        }

        [Test]
        public void Load_RecursoYEdificio_SeCargan()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(1, 0)].BuildingId = "tambo";

            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            Assert.AreEqual("tambo", map.Grid.Get(Hex(1, 0)).Building.DefinitionId);
            Assert.IsNull(map.Grid.Get(Hex(2, 0)).Building);
        }

        [Test]
        public void Load_RecursoSinLimite_ArmaElNodoConSuWorkKindYStockNulo() // 11_TDD §4.2
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(0, 0)].ResourceId = "ovejas";

            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            ResourceNode sheep = map.Grid.Get(Hex(0, 0)).Resource;
            Assert.AreEqual("ovejas", sheep.Id);
            Assert.AreEqual(WorkKind.Herd, sheep.WorkKind);
            Assert.IsTrue(sheep.IsUnlimited);
            Assert.IsNull(map.Grid.Get(Hex(1, 0)).Resource);
        }

        [Test]
        public void Load_Frutales_ArrancanConElStockDeLaDefinicion() // 03_Balance §7.5: 12
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 3)].ResourceId = "frutales";

            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            ResourceNode fruit = map.Grid.Get(Hex(4, 3)).Resource;
            Assert.AreEqual(WorkKind.Gather, fruit.WorkKind);
            Assert.AreEqual(Fixed4.FromUnits(12), fruit.RemainingStock);
        }

        [Test]
        public void Load_RecursoSinReglas_LanzaExcepcionConElIdYLaCasilla()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(2, 2)].ResourceId = "oro";

            var error = Assert.Throws<ArgumentException>(() => MapLoader.Load(spec, TestConfigBuilder.Resources()));

            StringAssert.Contains("oro", error.Message);
            StringAssert.Contains(Hex(2, 2).ToString(), error.Message);
        }

        [Test]
        public void Load_Caminos_RecalculaLasMascaras()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(1, 1)].Road = RoadLevel.RoyalRoad;
            tiles[Index(2, 1)].Road = RoadLevel.RoyalRoad;

            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            Assert.IsTrue(map.Grid.Get(Hex(1, 1)).RoadMask.Has(0));
            Assert.IsTrue(map.Grid.Get(Hex(2, 1)).RoadMask.Has(3));
        }

        [Test]
        public void Load_RioAsimetrico_ConservaLosBitsTalComoVienen() // base de TC-MAP-15 (validador en US-12)
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(1, 1)].RiverBits = 1; // bit 0 (E) sin su par en la vecina

            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            Assert.IsTrue(map.Grid.Get(Hex(1, 1)).RiverMask.Has(0));
            Assert.AreEqual(0, map.Grid.Get(Hex(2, 1)).RiverMask.Bits);
        }

        [Test]
        public void IsDestructible_ZonaDelCusco_EsFalso() // I1, TC-INV-01 (solo la zona del Cusco)
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            PaintCusco(tiles, Index(2, 1), Index(3, 1));

            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            Assert.IsFalse(map.Grid.Get(Hex(2, 1)).IsDestructible);
            Assert.IsFalse(map.Grid.Get(Hex(3, 1)).IsDestructible);
        }

        [Test]
        public void IsDestructible_PuebloNoIndestructibleOSinPueblo_EsVerdadero() // TC-INV-01
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(0, 3)].SettlementId = Tinta;
            tiles[Index(0, 3)].Zone = ZoneKind.City;

            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            Assert.IsTrue(map.Grid.Get(Hex(0, 3)).IsDestructible);
            Assert.IsTrue(map.Grid.Get(Hex(0, 0)).IsDestructible);
        }

        [Test]
        public void Load_CantidadDeCasillasIncorrecta_LanzaExcepcion()
        {
            var spec = new MapSpec(Width, Height, new TileSpec[3], OffsetCoord.FromHex(HexCoord.Zero), Settlements());
            Assert.Throws<ArgumentException>(() => MapLoader.Load(spec, TestConfigBuilder.Resources()));
        }

        [Test]
        public void Load_MapaSinTamano_LanzaExcepcion() // MapDefinition nace en 0 × 0
        {
            var spec = new MapSpec(0, 0, new TileSpec[0], new OffsetCoord(0, 0), Settlements());
            Assert.Throws<ArgumentException>(() => MapLoader.Load(spec, TestConfigBuilder.Resources()));
        }

        [Test]
        public void Load_PlazaFueraDelMapa_LanzaExcepcion()
        {
            MapSpec spec = NewSpec(out _, new OffsetCoord(Width, 0));
            Assert.Throws<ArgumentException>(() => MapLoader.Load(spec, TestConfigBuilder.Resources()));
        }

        [Test]
        public void Load_CasillaSinTerreno_LanzaExcepcion()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(3, 3)].Terrain = "";
            Assert.Throws<ArgumentException>(() => MapLoader.Load(spec, TestConfigBuilder.Resources()));
        }

        [Test]
        public void Load_StockNegativo_LanzaExcepcion()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(0, 0)].WoodStockQuarters = -1;
            Assert.Throws<ArgumentException>(() => MapLoader.Load(spec, TestConfigBuilder.Resources()));
        }
    }
}
