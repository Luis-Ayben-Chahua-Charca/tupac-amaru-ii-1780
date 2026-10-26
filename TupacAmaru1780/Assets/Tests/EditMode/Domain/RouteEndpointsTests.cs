using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Extremos de la prueba de recorrido del editor de mapa (TC-MAP-14, US-05): de la primera casilla del pueblo de origen a la
    /// Plaza de Armas si está en la zona de destino, o a la primera casilla de esa zona.
    /// </summary>
    public class RouteEndpointsTests
    {
        private const int Width = 10;
        private const int Height = 6;
        private const string Tungasuca = "tungasuca";
        private const string Cusco = "cusco";

        private static int Index(int col, int row) => row * Width + col;

        private static HexCoord Hex(int col, int row) => new OffsetCoord(col, row).ToHex();

        private static MapData NewMap(OffsetCoord? plaza)
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            foreach (int col in new[] { 7, 8 })
            {
                tiles[Index(col, 3)].SettlementId = Tungasuca;
                tiles[Index(col, 3)].Zone = ZoneKind.Town;
            }
            foreach (int col in new[] { 1, 2, 3 })
            {
                tiles[Index(col, 2)].SettlementId = Cusco;
                tiles[Index(col, 2)].Zone = ZoneKind.City;
            }
            var settlements = new[]
            {
                new SettlementSpec { Id = Tungasuca, NameKey = "place.tungasuca" },
                new SettlementSpec { Id = Cusco, NameKey = "place.cusco" }
            };
            return MapLoader.Load(new MapSpec(Width, Height, tiles, plaza, settlements), TestConfigBuilder.Resources());
        }

        [Test]
        public void Resolve_PlazaDentroDeLaZonaDeDestino_VaALaPlaza()
        {
            MapData map = NewMap(new OffsetCoord(2, 2));

            RouteEndpoints.Resolve(map, new SettlementId(Tungasuca), new SettlementId(Cusco), out HexCoord start, out HexCoord goal);

            Assert.AreEqual(Hex(7, 3), start);   // primera casilla de Tungasuca (orden de índice)
            Assert.AreEqual(Hex(2, 2), goal);    // la Plaza de Armas
        }

        [Test]
        public void Resolve_PlazaFueraDeLaZonaDeDestino_VaALaPrimeraCasillaDeLaZona()
        {
            MapData map = NewMap(new OffsetCoord(5, 0));

            RouteEndpoints.Resolve(map, new SettlementId(Tungasuca), new SettlementId(Cusco), out _, out HexCoord goal);

            Assert.AreEqual(Hex(1, 2), goal);
        }

        [Test]
        public void Resolve_SinPlaza_VaALaPrimeraCasillaDeLaZona()
        {
            MapData map = NewMap(null);

            RouteEndpoints.Resolve(map, new SettlementId(Tungasuca), new SettlementId(Cusco), out _, out HexCoord goal);

            Assert.AreEqual(Hex(1, 2), goal);
        }

        [Test]
        public void Resolve_PuebloInexistente_LanzaExcepcionConSuId()
        {
            MapData map = NewMap(null);

            var exception = Assert.Throws<ArgumentException>(() =>
                RouteEndpoints.Resolve(map, new SettlementId("nada"), new SettlementId(Cusco), out _, out _));

            StringAssert.Contains("nada", exception.Message);
        }

        [Test]
        public void Resolve_PuebloSinCasillas_LanzaExcepcion()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            var settlements = new[]
            {
                new SettlementSpec { Id = Tungasuca, NameKey = "place.tungasuca" },
                new SettlementSpec { Id = Cusco, NameKey = "place.cusco" }
            };
            MapData map = MapLoader.Load(new MapSpec(Width, Height, tiles, null, settlements), TestConfigBuilder.Resources());

            var exception = Assert.Throws<ArgumentException>(() =>
                RouteEndpoints.Resolve(map, new SettlementId(Tungasuca), new SettlementId(Cusco), out _, out _));

            StringAssert.Contains("no tiene casillas", exception.Message);
        }
    }
}
