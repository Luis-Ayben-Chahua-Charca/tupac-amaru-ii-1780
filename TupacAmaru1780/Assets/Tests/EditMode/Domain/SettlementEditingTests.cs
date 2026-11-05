using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Map.Authoring;
using TupacAmaru.Domain.Territory;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Pincel de pueblo y zona y pincel de DefenseBonus (decisión 23-10): TC-MAP-13 (pintar y deshacer lo cubre la
    /// ventana), TC-MAP-21 (a: la zona no se solapa; c: DefenseBonus no va en agua) y TC-MAP-22 (renombrar el id, #146).
    /// </summary>
    public class SettlementEditingTests
    {
        private const int Width = 8;
        private const int Height = 6;
        private const string Cusco = "cusco";
        private const string Sacsayhuaman = "sacsayhuaman";

        private static readonly TerrainLayerRules Rules = TestLayerRules.New();

        private static int Index(int col, int row) => row * Width + col;

        private static TileSpec[] NewTiles()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            return tiles;
        }

        private static SettlementSpec[] TwoTowns() => new[]
        {
            new SettlementSpec { Id = Cusco, NameKey = "place.cusco" },
            new SettlementSpec { Id = Sacsayhuaman, NameKey = "place.sacsayhuaman" }
        };

        // ---------- alta y baja de pueblos ----------

        [Test]
        public void TryAdd_IdNuevo_AgregaElPuebloNeutralConSuNameKey() // decisión 23-10: nameKey = place.<id>
        {
            ValidationResult result = SettlementEditing.TryAdd(new SettlementSpec[0], "pomacanchi", out SettlementSpec[] list);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(1, list.Length);
            Assert.AreEqual("pomacanchi", list[0].Id);
            Assert.AreEqual("place.pomacanchi", list[0].NameKey);
            Assert.AreEqual(SettlementControl.Neutral, list[0].InitialControl);
            Assert.AreEqual(0, list[0].NeutralQuota);
            Assert.IsFalse(list[0].IsIndestructible);
        }

        [Test]
        public void TryAdd_ConservaLosPueblosQueYaEstaban()
        {
            SettlementEditing.TryAdd(TwoTowns(), "urcos", out SettlementSpec[] list);

            Assert.AreEqual(3, list.Length);
            Assert.AreEqual(Cusco, list[0].Id);
            Assert.AreEqual("urcos", list[2].Id);
        }

        [TestCase("")]
        [TestCase(null)]
        public void TryAdd_IdVacio_EsRechazado(string id)
        {
            ValidationResult result = SettlementEditing.TryAdd(TwoTowns(), id, out SettlementSpec[] list);

            Assert.AreEqual(SettlementEditing.IdEmpty, result.ReasonKey);
            Assert.AreEqual(2, list.Length);
        }

        [Test]
        public void TryAdd_IdRepetido_EsRechazado()
        {
            ValidationResult result = SettlementEditing.TryAdd(TwoTowns(), Cusco, out SettlementSpec[] list);

            Assert.AreEqual(SettlementEditing.IdDuplicated, result.ReasonKey);
            Assert.AreEqual(2, list.Length);
        }

        [Test]
        public void TryRemove_QuitaElPuebloYLimpiaSusCasillas()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = Cusco, Zone = ZoneKind.City };
            tiles[Index(2, 1)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = Cusco, Zone = ZoneKind.City };
            tiles[Index(5, 4)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = Sacsayhuaman, Zone = ZoneKind.Town };

            ValidationResult result = SettlementEditing.TryRemove(tiles, TwoTowns(), Cusco, out SettlementSpec[] list, out int cleared);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(1, list.Length);
            Assert.AreEqual(Sacsayhuaman, list[0].Id);
            Assert.AreEqual(2, cleared);
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Index(1, 1)].SettlementId));
            Assert.AreEqual(ZoneKind.None, tiles[Index(2, 1)].Zone);
            Assert.AreEqual(Sacsayhuaman, tiles[Index(5, 4)].SettlementId, "las casillas de otro pueblo no se tocan");
        }

        [Test]
        public void TryRemove_PuebloInexistente_EsRechazado()
        {
            ValidationResult result = SettlementEditing.TryRemove(NewTiles(), TwoTowns(), "nada", out SettlementSpec[] list, out int cleared);

            Assert.AreEqual(SettlementEditing.Unknown, result.ReasonKey);
            Assert.AreEqual(2, list.Length);
            Assert.AreEqual(0, cleared);
        }

        // ---------- renombrar (TC-MAP-22, #146) ----------

        private static SettlementSpec[] TownsWithData() => new[]
        {
            new SettlementSpec
            {
                Id = "Tungasua", NameKey = "place.Tungasua", IsIndestructible = true, NeutralQuota = 3, InitialControl = SettlementControl.Rebel
            },
            new SettlementSpec { Id = Cusco, NameKey = "place.cusco", InitialControl = SettlementControl.Realist }
        };

        private static TileSpec[] TilesOfTwoTowns()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = "Tungasua", Zone = ZoneKind.City, DefenseBonus = 2 };
            tiles[Index(2, 1)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = "Tungasua", Zone = ZoneKind.Town };
            tiles[Index(5, 4)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = Cusco, Zone = ZoneKind.City };
            return tiles;
        }

        [Test]
        public void TryRename_IdNuevo_MueveLasCasillasDelPuebloYSoloEsas() // TC-MAP-22 (a)
        {
            TileSpec[] tiles = TilesOfTwoTowns();

            ValidationResult result = SettlementEditing.TryRename(
                tiles, TownsWithData(), "Tungasua", "tungasuca", out SettlementSpec[] list, out int renamed);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(2, renamed);
            Assert.AreEqual("tungasuca", tiles[Index(1, 1)].SettlementId);
            Assert.AreEqual("tungasuca", tiles[Index(2, 1)].SettlementId);
            Assert.AreEqual(Cusco, tiles[Index(5, 4)].SettlementId, "las casillas de otro pueblo no se tocan");
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Index(3, 3)].SettlementId), "las casillas sin pueblo siguen sin pueblo");
            Assert.AreEqual(2, list.Length);
        }

        [Test]
        public void TryRename_ConservaLaZonaYLosDemasCamposDeLaCasilla() // TC-MAP-22 (a)
        {
            TileSpec[] tiles = TilesOfTwoTowns();

            SettlementEditing.TryRename(tiles, TownsWithData(), "Tungasua", "tungasuca", out _, out _);

            Assert.AreEqual(ZoneKind.City, tiles[Index(1, 1)].Zone);
            Assert.AreEqual(ZoneKind.Town, tiles[Index(2, 1)].Zone);
            Assert.AreEqual(2, tiles[Index(1, 1)].DefenseBonus);
            Assert.AreEqual(TerrainIds.Valle, tiles[Index(1, 1)].Terrain);
        }

        [Test]
        public void TryRename_ConservaCupoIndestructibleYControlInicial() // TC-MAP-22 (a); isSupplyBase llega con US-13 y viaja en el struct
        {
            SettlementEditing.TryRename(
                TilesOfTwoTowns(), TownsWithData(), "Tungasua", "tungasuca", out SettlementSpec[] list, out _);

            Assert.IsTrue(list[0].IsIndestructible);
            Assert.AreEqual(3, list[0].NeutralQuota);
            Assert.AreEqual(SettlementControl.Rebel, list[0].InitialControl);
        }

        [Test]
        public void TryRename_GeneraElNameKeyPlacePuntoNuevoId() // TC-MAP-22 (b), decisión 01-11
        {
            SettlementEditing.TryRename(
                TilesOfTwoTowns(), TownsWithData(), "Tungasua", "tungasuca", out SettlementSpec[] list, out _);

            Assert.AreEqual("tungasuca", list[0].Id);
            Assert.AreEqual("place.tungasuca", list[0].NameKey);
        }

        [Test]
        public void TryRename_RegeneraElNameKeyAunqueSeHubieraEditado() // 01-11: id y clave coinciden siempre
        {
            SettlementSpec[] towns = TownsWithData();
            towns[0].NameKey = "place.otra_cosa";

            SettlementEditing.TryRename(TilesOfTwoTowns(), towns, "Tungasua", "tungasuca", out SettlementSpec[] list, out _);

            Assert.AreEqual("place.tungasuca", list[0].NameKey);
        }

        [Test]
        public void TryRename_ConservaElOrdenYLosOtrosPueblos() // TC-MAP-22 (b)
        {
            SettlementEditing.TryRename(
                TilesOfTwoTowns(), TownsWithData(), "Tungasua", "tungasuca", out SettlementSpec[] list, out _);

            Assert.AreEqual("tungasuca", list[0].Id, "sigue en la misma posición de la lista");
            Assert.AreEqual(Cusco, list[1].Id);
            Assert.AreEqual("place.cusco", list[1].NameKey);
            Assert.AreEqual(SettlementControl.Realist, list[1].InitialControl);
        }

        [Test]
        public void TryRename_NoModificaLaListaOriginal()
        {
            SettlementSpec[] towns = TownsWithData();

            SettlementEditing.TryRename(TilesOfTwoTowns(), towns, "Tungasua", "tungasuca", out SettlementSpec[] list, out _);

            Assert.AreNotSame(towns, list);
            Assert.AreEqual("Tungasua", towns[0].Id);
        }

        [Test]
        public void TryRename_IdRepetido_EsRechazadoYNadaCambia() // TC-MAP-22 (c)
        {
            TileSpec[] tiles = TilesOfTwoTowns();
            SettlementSpec[] towns = TownsWithData();

            ValidationResult result = SettlementEditing.TryRename(tiles, towns, "Tungasua", Cusco, out SettlementSpec[] list, out int renamed);

            Assert.AreEqual(SettlementEditing.IdDuplicated, result.ReasonKey);
            Assert.AreSame(towns, list);
            Assert.AreEqual(0, renamed);
            Assert.AreEqual("Tungasua", tiles[Index(1, 1)].SettlementId);
        }

        [TestCase("")]
        [TestCase(null)]
        public void TryRename_IdVacio_EsRechazado(string newId) // TC-MAP-22 (c)
        {
            TileSpec[] tiles = TilesOfTwoTowns();

            ValidationResult result = SettlementEditing.TryRename(tiles, TownsWithData(), "Tungasua", newId, out SettlementSpec[] list, out int renamed);

            Assert.AreEqual(SettlementEditing.IdEmpty, result.ReasonKey);
            Assert.AreEqual("Tungasua", list[0].Id);
            Assert.AreEqual(0, renamed);
            Assert.AreEqual("Tungasua", tiles[Index(1, 1)].SettlementId);
        }

        [Test]
        public void TryRename_PuebloInexistente_EsRechazado() // TC-MAP-22 (c)
        {
            TileSpec[] tiles = TilesOfTwoTowns();

            ValidationResult result = SettlementEditing.TryRename(tiles, TownsWithData(), "nada", "otro", out SettlementSpec[] list, out int renamed);

            Assert.AreEqual(SettlementEditing.Unknown, result.ReasonKey);
            Assert.AreEqual(2, list.Length);
            Assert.AreEqual(0, renamed);
            Assert.AreEqual("Tungasua", tiles[Index(1, 1)].SettlementId);
        }

        [TestCase("Tungasuca")]
        [TestCase("tungasuca ")]
        [TestCase("san jeronimo")]
        [TestCase("san-jeronimo")]
        [TestCase("jerónimo")]
        [TestCase("ñandú")]
        public void TryRename_FormatoNoValido_EsRechazado(string newId) // TC-MAP-22 (c); solo [a-z0-9_]
        {
            TileSpec[] tiles = TilesOfTwoTowns();

            ValidationResult result = SettlementEditing.TryRename(tiles, TownsWithData(), "Tungasua", newId, out SettlementSpec[] list, out int renamed);

            Assert.AreEqual(SettlementEditing.IdInvalid, result.ReasonKey);
            Assert.AreEqual("Tungasua", list[0].Id);
            Assert.AreEqual(0, renamed);
            Assert.AreEqual("Tungasua", tiles[Index(1, 1)].SettlementId);
        }

        [TestCase("san_jeronimo", "place.san_jeronimo")] // decisión 02-11
        [TestCase("san_sebastian", "place.san_sebastian")]
        [TestCase("lucre_oropesa", "place.lucre_oropesa")]
        [TestCase("pueblo2", "place.pueblo2")]
        public void TryRename_IdCompuestoConGuionBajo_EsValido(string newId, string nameKey) // TC-MAP-22 (a, b)
        {
            ValidationResult result = SettlementEditing.TryRename(
                TilesOfTwoTowns(), TownsWithData(), "Tungasua", newId, out SettlementSpec[] list, out int renamed);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(nameKey, list[0].NameKey);
            Assert.AreEqual(2, renamed);
        }

        [Test]
        public void TryRename_MismoId_NoCambiaNada() // TC-MAP-22 (d)
        {
            TileSpec[] tiles = TilesOfTwoTowns();
            SettlementSpec[] towns = TownsWithData();

            ValidationResult result = SettlementEditing.TryRename(tiles, towns, "Tungasua", "Tungasua", out SettlementSpec[] list, out int renamed);

            Assert.IsTrue(result.IsValid, "renombrar a su propio id no es duplicado ni formato inválido");
            Assert.AreSame(towns, list);
            Assert.AreEqual(0, renamed);
            Assert.AreEqual("Tungasua", tiles[Index(1, 1)].SettlementId);
            Assert.AreEqual("place.Tungasua", list[0].NameKey, "no se regenera nada");
        }

        [Test]
        public void TryRename_SoloCambiaMayusculas_EsPermitido() // TC-MAP-22 (e): comparación ordinal
        {
            TileSpec[] tiles = TilesOfTwoTowns();
            tiles[Index(6, 4)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = "Cusco", Zone = ZoneKind.City };
            SettlementSpec[] towns = { new SettlementSpec { Id = "Cusco", NameKey = "place.Cusco" } };

            ValidationResult result = SettlementEditing.TryRename(tiles, towns, "Cusco", "cusco", out SettlementSpec[] list, out int renamed);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual("cusco", list[0].Id);
            Assert.AreEqual("place.cusco", list[0].NameKey);
            Assert.AreEqual(1, renamed);
            Assert.AreEqual("cusco", tiles[Index(6, 4)].SettlementId);
        }

        [Test]
        public void TryRename_PuebloSinCasillas_RenombraSoloLaEntrada()
        {
            ValidationResult result = SettlementEditing.TryRename(
                NewTiles(), TownsWithData(), "Tungasua", "tungasuca", out SettlementSpec[] list, out int renamed);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual("tungasuca", list[0].Id);
            Assert.AreEqual(0, renamed);
        }

        // ---------- pincel de zona ----------

        [Test]
        public void PaintZone_PintaPuebloYClaseEnLasCasillas()
        {
            TileSpec[] tiles = NewTiles();

            BrushResult result = SettlementEditing.PaintZone(
                tiles, TwoTowns(), new[] { Index(1, 1), Index(2, 1) }, Cusco, ZoneKind.City, Rules);

            Assert.AreEqual(2, result.Painted);
            Assert.AreEqual(0, result.Rejected);
            Assert.AreEqual(Cusco, tiles[Index(1, 1)].SettlementId);
            Assert.AreEqual(ZoneKind.City, tiles[Index(2, 1)].Zone);
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Index(3, 1)].SettlementId), "solo cambian las casillas del pincel");
        }

        [Test]
        public void PaintZone_SobreCasillaDeOtroPueblo_LaRechazaPorSolapamiento() // TC-MAP-21 (a)
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = Sacsayhuaman, Zone = ZoneKind.Town };

            BrushResult result = SettlementEditing.PaintZone(
                tiles, TwoTowns(), new[] { Index(1, 1), Index(2, 1) }, Cusco, ZoneKind.City, Rules);

            Assert.AreEqual(1, result.Painted);
            Assert.AreEqual(1, result.Rejected);
            Assert.AreEqual(SettlementEditing.Overlap, result.RejectedReason);
            Assert.AreEqual(Sacsayhuaman, tiles[Index(1, 1)].SettlementId, "la casilla ajena no se pisa");
            Assert.AreEqual(Cusco, tiles[Index(2, 1)].SettlementId);
        }

        [Test]
        public void PaintZone_SobreCasillaDelMismoPueblo_CambiaLaClaseDeZona()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = Cusco, Zone = ZoneKind.Town };

            BrushResult result = SettlementEditing.PaintZone(tiles, TwoTowns(), new[] { Index(1, 1) }, Cusco, ZoneKind.City, Rules);

            Assert.AreEqual(1, result.Painted);
            Assert.AreEqual(ZoneKind.City, tiles[Index(1, 1)].Zone);
        }

        [Test]
        public void PaintZone_SobreAgua_LaRechazaPorAgua() // decisión 22-10: el agua solo admite terreno
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)].Terrain = TerrainIds.Laguna;

            BrushResult result = SettlementEditing.PaintZone(tiles, TwoTowns(), new[] { Index(1, 1) }, Cusco, ZoneKind.City, Rules);

            Assert.AreEqual(0, result.Painted);
            Assert.AreEqual(TerrainLayerRules.Water, result.RejectedReason);
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Index(1, 1)].SettlementId));
        }

        [Test]
        public void PaintZone_PuebloInexistente_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() =>
                SettlementEditing.PaintZone(NewTiles(), TwoTowns(), new[] { 0 }, "nada", ZoneKind.Town, Rules));
        }

        [Test]
        public void PaintZone_ClaseNinguna_LanzaExcepcion() // para quitar una zona se usa EraseZone
        {
            Assert.Throws<ArgumentException>(() =>
                SettlementEditing.PaintZone(NewTiles(), TwoTowns(), new[] { 0 }, Cusco, ZoneKind.None, Rules));
        }

        [Test]
        public void EraseZone_QuitaPuebloYClaseDeLasCasillas()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = Cusco, Zone = ZoneKind.City };
            tiles[Index(2, 1)] = new TileSpec { Terrain = TerrainIds.Valle, SettlementId = Sacsayhuaman, Zone = ZoneKind.Town };

            int cleared = SettlementEditing.EraseZone(tiles, new[] { Index(1, 1), Index(2, 1), Index(3, 1) });

            Assert.AreEqual(2, cleared, "la tercera casilla no tenía zona");
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Index(1, 1)].SettlementId));
            Assert.AreEqual(ZoneKind.None, tiles[Index(2, 1)].Zone);
        }

        // ---------- pincel de DefenseBonus ----------

        [Test]
        public void ForDefenseBonus_PintaElValorEnLasCasillas() // 03_Balance §9: Cusco +2, Sacsayhuamán +3
        {
            TileSpec[] tiles = NewTiles();
            OffsetCoord? plaza = null;

            BrushResult cusco = MapSpecEditing.Apply(
                tiles, Width, Height, new[] { Index(1, 1) }, TileBrush.ForDefenseBonus(2), Rules, ref plaza);
            BrushResult sacsayhuaman = MapSpecEditing.Apply(
                tiles, Width, Height, new[] { Index(5, 4) }, TileBrush.ForDefenseBonus(3), Rules, ref plaza);

            Assert.AreEqual(1, cusco.Painted);
            Assert.AreEqual(1, sacsayhuaman.Painted);
            Assert.AreEqual(2, tiles[Index(1, 1)].DefenseBonus);
            Assert.AreEqual(3, tiles[Index(5, 4)].DefenseBonus);
            Assert.AreEqual(0, tiles[Index(2, 1)].DefenseBonus, "solo cambia la capa y las casillas del pincel");
        }

        [Test]
        public void ForDefenseBonus_CeroBorraLaFortificacion()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)].DefenseBonus = 2;
            OffsetCoord? plaza = null;

            BrushResult result = MapSpecEditing.Apply(
                tiles, Width, Height, new[] { Index(1, 1) }, TileBrush.ForDefenseBonus(0), Rules, ref plaza);

            Assert.AreEqual(1, result.Painted);
            Assert.AreEqual(0, tiles[Index(1, 1)].DefenseBonus);
        }

        [Test]
        public void ForDefenseBonus_NoTocaLasDemasCapas()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)] = new TileSpec
            {
                Terrain = TerrainIds.Valle, Relief = Relief.Hill, Road = RoadLevel.Trail, SettlementId = Cusco, Zone = ZoneKind.City
            };
            OffsetCoord? plaza = null;

            MapSpecEditing.Apply(tiles, Width, Height, new[] { Index(1, 1) }, TileBrush.ForDefenseBonus(3), Rules, ref plaza);

            Assert.AreEqual(Relief.Hill, tiles[Index(1, 1)].Relief);
            Assert.AreEqual(RoadLevel.Trail, tiles[Index(1, 1)].Road);
            Assert.AreEqual(Cusco, tiles[Index(1, 1)].SettlementId);
        }

        [Test]
        public void ForDefenseBonus_ValorNegativo_LanzaExcepcion()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => TileBrush.ForDefenseBonus(-1));
        }

        [Test]
        public void ForDefenseBonus_SobreAgua_SeRechazaConRazon() // TC-MAP-21 (c)
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)].Terrain = TerrainIds.Laguna;
            OffsetCoord? plaza = null;

            BrushResult result = MapSpecEditing.Apply(
                tiles, Width, Height, new[] { Index(1, 1) }, TileBrush.ForDefenseBonus(2), Rules, ref plaza);

            Assert.AreEqual(0, result.Painted);
            Assert.AreEqual(1, result.Rejected);
            Assert.AreEqual(TerrainLayerRules.Water, result.RejectedReason);
            Assert.AreEqual(0, tiles[Index(1, 1)].DefenseBonus);
        }

        [Test]
        public void ForDefenseBonus_CeroSobreAgua_SiempreSePuedeBorrar()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)].Terrain = TerrainIds.Laguna;
            OffsetCoord? plaza = null;

            BrushResult result = MapSpecEditing.Apply(
                tiles, Width, Height, new[] { Index(1, 1) }, TileBrush.ForDefenseBonus(0), Rules, ref plaza);

            Assert.AreEqual(1, result.Painted);
            Assert.AreEqual(0, result.Rejected);
        }

        [Test]
        public void PaintTerrain_AguaSobreCasillaFortificada_LaLimpiaYLoDice() // decisión 22-10: pintar agua limpia
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(1, 1)].DefenseBonus = 2;
            tiles[Index(1, 1)].SettlementId = Cusco;
            tiles[Index(1, 1)].Zone = ZoneKind.City;
            OffsetCoord? plaza = null;

            BrushResult result = MapSpecEditing.Apply(
                tiles, Width, Height, new[] { Index(1, 1) }, TileBrush.ForTerrain(TerrainIds.Laguna), Rules, ref plaza);

            Assert.AreEqual(0, tiles[Index(1, 1)].DefenseBonus);
            Assert.IsTrue(string.IsNullOrEmpty(tiles[Index(1, 1)].SettlementId));
            Assert.AreEqual(1, result.RemovedDefenses);
            Assert.AreEqual("pueblo o zona y fortificación", result.DescribeCleanup());
        }

        [Test]
        public void Describe_Fortificacion_TieneNombreEnEspanol()
        {
            Assert.AreEqual("fortificación", TerrainLayerRules.Describe(MapLayer.Defense));
        }
    }
}
