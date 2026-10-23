using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Territory;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// MapValidator sobre pueblos, posiciones iniciales y fortificación (decisión 23-10): TC-MAP-11 (cada error con su
    /// casilla), TC-MAP-20 (a: dos unidades en una casilla; b: los marcadores no cuentan; c: agua) y TC-MAP-21 (c).
    /// </summary>
    public class MapValidatorSpawnsTests
    {
        private const int Width = 10;
        private const int Height = 6;
        private const string Cusco = "cusco";
        private const string Tungasuca = "tungasuca";

        private static int Index(int col, int row) => row * Width + col;

        private static HexCoord Hex(int col, int row) => new OffsetCoord(col, row).ToHex();

        private static SpawnSpec Rebel(string unitId, int col, int row) => new SpawnSpec(SpawnSide.Rebel, unitId, col, row);

        private static SpawnSpec Realist(string unitId, int col, int row) => new SpawnSpec(SpawnSide.Realist, unitId, col, row);

        // Mapa válido: Cusco al oeste con la Plaza, Tungasuca al este, todo valle llano.
        private static TileSpec[] NewTiles()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            foreach (int col in new[] { 1, 2, 3 })
            {
                tiles[Index(col, 2)].SettlementId = Cusco;
                tiles[Index(col, 2)].Zone = ZoneKind.City;
            }
            foreach (int col in new[] { 7, 8 })
            {
                tiles[Index(col, 3)].SettlementId = Tungasuca;
                tiles[Index(col, 3)].Zone = ZoneKind.Town;
            }
            return tiles;
        }

        private static SettlementSpec[] Towns(int tungasucaQuota = 2) => new[]
        {
            new SettlementSpec { Id = Cusco, NameKey = "place.cusco", IsIndestructible = true, InitialControl = SettlementControl.Realist },
            new SettlementSpec { Id = Tungasuca, NameKey = "place.tungasuca", NeutralQuota = tungasucaQuota, InitialControl = SettlementControl.Rebel }
        };

        private static IReadOnlyList<MapIssue> Validate(TileSpec[] tiles, SettlementSpec[] towns, params SpawnSpec[] spawns)
        {
            var spec = new MapSpec(Width, Height, tiles, new OffsetCoord(2, 2), towns, spawns);
            var validator = new MapValidator(
                new PlacementValidator(TestConfigBuilder.Terrains(), TestConfigBuilder.Reliefs()),
                TestConfigBuilder.Buildings(),
                TestConfigBuilder.Terrains(),
                TestConfigBuilder.NewRiverRules(),
                TestConfigBuilder.SpawnSides());
            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());
            return validator.Validate(map, new SettlementId(Tungasuca), new SettlementId(Cusco), new SettlementId(Cusco));
        }

        private static IReadOnlyList<MapIssue> Validate(params SpawnSpec[] spawns) => Validate(NewTiles(), Towns(), spawns);

        private static MapIssue Single(IReadOnlyList<MapIssue> issues, MapIssueKind kind)
        {
            MapIssue[] matches = issues.Where(issue => issue.Kind == kind).ToArray();
            Assert.AreEqual(1, matches.Length, $"Se esperaba un error {kind}; hay: {string.Join(" | ", issues)}");
            return matches[0];
        }

        [Test]
        public void Validate_MapaConPueblosYPosiciones_NoInformaErrores() // TC-MAP-11
        {
            IReadOnlyList<MapIssue> issues = Validate(
                Rebel(UnitIds.TupacAmaru, 7, 3), Rebel(UnitIds.Comunero, 8, 3), Realist(UnitIds.Militia, 2, 2));

            Assert.AreEqual(0, issues.Count);
        }

        [Test]
        public void Validate_CupoNegativo_InformaElPueblo() // TC-MAP-11
        {
            IReadOnlyList<MapIssue> issues = Validate(NewTiles(), Towns(-1));

            MapIssue issue = Single(issues, MapIssueKind.NegativeQuota);
            StringAssert.Contains(Tungasuca, issue.Message);
        }

        [Test]
        public void Validate_CupoCero_NoEsError() // 03_Balance §8.1: Saylla, Oropesa… tienen cupo 0
        {
            Assert.AreEqual(0, Validate(NewTiles(), Towns(0)).Count);
        }

        [Test]
        public void Validate_DosUnidadesEnLaMismaCasilla_InformaLaCasilla() // TC-MAP-20 (a); I23
        {
            IReadOnlyList<MapIssue> issues = Validate(Rebel(UnitIds.Comunero, 7, 3), Realist(UnitIds.LineSoldier, 7, 3));

            MapIssue issue = Single(issues, MapIssueKind.SpawnOverlap);
            Assert.AreEqual(Hex(7, 3), issue.Coord);
        }

        [Test]
        public void Validate_TresUnidadesEnLaMismaCasilla_InformaUnSoloError()
        {
            IReadOnlyList<MapIssue> issues = Validate(
                Rebel(UnitIds.Comunero, 7, 3), Rebel(UnitIds.Comunero, 7, 3), Rebel(UnitIds.Comunero, 7, 3));

            Single(issues, MapIssueKind.SpawnOverlap);
        }

        [Test]
        public void Validate_CaballoYAnimalDeCargaJuntoAUnaUnidad_NoEsError() // TC-MAP-20 (b); 02_LDD §5.1
        {
            IReadOnlyList<MapIssue> issues = Validate(
                Rebel(UnitIds.Comunero, 7, 3), Rebel(UnitIds.Horse, 7, 3), Rebel(UnitIds.PackAnimal, 7, 3), Rebel(UnitIds.Horse, 7, 3));

            Assert.AreEqual(0, issues.Count);
        }

        [Test]
        public void Validate_PosicionSobreAgua_InformaLaCasillaYLaCapa() // TC-MAP-20 (c)
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(5, 1)].Terrain = TerrainIds.Laguna;

            IReadOnlyList<MapIssue> issues = Validate(tiles, Towns(), Rebel(UnitIds.Comunero, 5, 1));

            MapIssue issue = Single(issues, MapIssueKind.LayerNotAllowedOnWater);
            Assert.AreEqual(Hex(5, 1), issue.Coord);
            Assert.AreEqual(MapLayer.Spawn, issue.Layer);
        }

        [Test]
        public void Validate_PosicionFueraDelMapa_InformaConSuCasilla() // TC-MAP-11
        {
            IReadOnlyList<MapIssue> issues = Validate(Realist(UnitIds.LineSoldier, 40, 40));

            MapIssue issue = Single(issues, MapIssueKind.SpawnOutsideMap);
            Assert.AreEqual(Hex(40, 40), issue.Coord);
        }

        [Test]
        public void Validate_DragonRebelde_InformaLaCasillaYElBando() // decisión 23-10
        {
            IReadOnlyList<MapIssue> issues = Validate(Rebel(UnitIds.Dragoon, 7, 3));

            MapIssue issue = Single(issues, MapIssueKind.SpawnNotAllowed);
            Assert.AreEqual(Hex(7, 3), issue.Coord);
            StringAssert.Contains("rebelde", issue.Message);
        }

        [Test]
        public void Validate_ComuneroRealista_Informa()
        {
            Single(Validate(Realist(UnitIds.Comunero, 7, 3)), MapIssueKind.SpawnNotAllowed);
        }

        [Test]
        public void Validate_CaballoRealista_Informa() // caballo y animal_carga: solo rebeldes
        {
            Single(Validate(Realist(UnitIds.Horse, 7, 3)), MapIssueKind.SpawnNotAllowed);
        }

        [Test]
        public void Validate_AvilesComoPosicionInicial_Informa() // llega por evento, 03_Balance §10.4
        {
            MapIssue issue = Single(Validate(Realist(UnitIds.Aviles, 2, 2)), MapIssueKind.SpawnNotAllowed);

            StringAssert.Contains("evento", issue.Message);
        }

        [Test]
        public void Validate_IdFueraDeLaTabla_Informa()
        {
            Single(Validate(Rebel("castillo", 7, 3)), MapIssueKind.SpawnNotAllowed);
        }

        [Test]
        public void Validate_SinTablaDeBandos_NoComprueba() // el validador acepta no recibir la tabla
        {
            var spec = new MapSpec(Width, Height, NewTiles(), new OffsetCoord(2, 2), Towns(), new[] { Rebel(UnitIds.Dragoon, 7, 3) });
            var validator = new MapValidator(
                new PlacementValidator(TestConfigBuilder.Terrains(), TestConfigBuilder.Reliefs()),
                TestConfigBuilder.Buildings(), TestConfigBuilder.Terrains(), TestConfigBuilder.NewRiverRules());
            MapData map = MapLoader.Load(spec, TestConfigBuilder.Resources());

            IReadOnlyList<MapIssue> issues = validator.Validate(map, new SettlementId(Tungasuca), new SettlementId(Cusco), new SettlementId(Cusco));

            Assert.AreEqual(0, issues.Count);
        }

        [Test]
        public void Validate_PosicionSinId_Informa()
        {
            IReadOnlyList<MapIssue> issues = Validate(Rebel(string.Empty, 7, 3));

            Single(issues, MapIssueKind.SpawnWithoutId);
        }

        [Test]
        public void Validate_FortificacionSobreAgua_InformaLaCasillaYLaCapa() // TC-MAP-21 (c): mapa editado a mano
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(5, 1)].Terrain = TerrainIds.Laguna;
            tiles[Index(5, 1)].DefenseBonus = 2;

            IReadOnlyList<MapIssue> issues = Validate(tiles, Towns());

            MapIssue issue = Single(issues, MapIssueKind.LayerNotAllowedOnWater);
            Assert.AreEqual(Hex(5, 1), issue.Coord);
            Assert.AreEqual(MapLayer.Defense, issue.Layer);
        }

        [Test]
        public void Validate_FortificacionEnTierra_NoEsError() // 03_Balance §9: Cusco +2
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(2, 2)].DefenseBonus = 2;

            Assert.AreEqual(0, Validate(tiles, Towns()).Count);
        }
    }
}
