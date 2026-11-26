using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;

namespace TupacAmaru.Tests.EditMode
{
    public class MapValidatorTests
    {
        private const int Width = 10;
        private const int Height = 6;
        private const string Cusco = "cusco";
        private const string Tungasuca = "tungasuca";

        private static readonly SettlementId CuscoId = new SettlementId(Cusco);
        private static readonly SettlementId TungasucaId = new SettlementId(Tungasuca);

        private static int Index(int col, int row) => row * Width + col;

        private static HexCoord Hex(int col, int row) => new OffsetCoord(col, row).ToHex();

        /// <summary>Mapa de prueba válido: Cusco al oeste (con la Plaza), Tungasuca al este, todo valle llano.</summary>
        private static MapSpec NewSpec(out TileSpec[] tiles)
        {
            tiles = new TileSpec[Width * Height];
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

            var settlements = new[]
            {
                new SettlementSpec { Id = Cusco, NameKey = "settlement.cusco", IsIndestructible = true },
                new SettlementSpec { Id = Tungasuca, NameKey = "settlement.tungasuca", IsIndestructible = false }
            };
            return new MapSpec(Width, Height, tiles, new OffsetCoord(2, 2), settlements);
        }

        private static MapData Load(MapSpec spec) => MapLoader.Load(spec, TestConfigBuilder.Resources());

        private static MapValidator NewValidator() => new MapValidator(
            new PlacementValidator(TestConfigBuilder.Terrains(), TestConfigBuilder.Reliefs()),
            TestConfigBuilder.Buildings(),
            TestConfigBuilder.Terrains(),
            TestConfigBuilder.NewRiverRules());

        // Ruta de prueba Tungasuca → Cusco; la plaza debe estar en el Cusco (dato aparte de la ruta).
        private static IReadOnlyList<MapIssue> Validate(MapSpec spec) =>
            NewValidator().Validate(Load(spec), TungasucaId, CuscoId, CuscoId);

        private static MapIssue Single(IReadOnlyList<MapIssue> issues, MapIssueKind kind)
        {
            MapIssue[] matches = issues.Where(issue => issue.Kind == kind).ToArray();
            Assert.AreEqual(1, matches.Length, $"Se esperaba un error {kind}; hay: {string.Join(" | ", issues)}");
            return matches[0];
        }

        [Test]
        public void Validate_MapaValido_NoInformaErrores() // TC-MAP-11: el mapa del escenario pasa sin errores
        {
            Assert.AreEqual(0, Validate(NewSpec(out _)).Count);
        }

        [Test]
        public void Validate_PlazaFueraDeLaZonaDelCusco_Informa() // TC-MAP-11 y TC-MAP-21 (b)
        {
            MapSpec spec = NewSpec(out _);
            var moved = new MapSpec(Width, Height, spec.Tiles, new OffsetCoord(5, 0), spec.Settlements);

            MapIssue issue = Single(Validate(moved), MapIssueKind.PlazaOutsideCuscoZone);

            Assert.AreEqual(Hex(5, 0), issue.Coord);
        }

        [Test]
        public void Validate_SinPlazaDeArmas_Informa() // TC-MAP-11
        {
            MapSpec spec = NewSpec(out _);
            var withoutPlaza = new MapSpec(Width, Height, spec.Tiles, null, spec.Settlements);

            MapIssue issue = Single(Validate(withoutPlaza), MapIssueKind.PlazaMissing);

            Assert.IsNull(issue.Coord);
        }

        [Test]
        public void Validate_LaPlazaNoDependeDeLaRutaDePrueba() // decisión 22-10: son dos datos distintos
        {
            MapData map = Load(NewSpec(out _));

            // Ruta invertida (Cusco → Tungasuca): la plaza se sigue comprobando contra el Cusco.
            IReadOnlyList<MapIssue> issues = NewValidator().Validate(map, CuscoId, TungasucaId, CuscoId);

            Assert.AreEqual(0, issues.Count);
        }

        [Test]
        public void Validate_PlazaEnOtroPueblo_Informa() // TC-MAP-11
        {
            MapSpec spec = NewSpec(out _);
            var moved = new MapSpec(Width, Height, spec.Tiles, new OffsetCoord(7, 3), spec.Settlements);

            Single(Validate(moved), MapIssueKind.PlazaOutsideCuscoZone);
        }

        [Test]
        public void Validate_SinCaminoTransitable_Informa() // TC-MAP-11: sin ruta Tungasuca → Cusco
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            for (int row = 0; row < Height; row++) tiles[Index(5, row)].Terrain = TerrainIds.Laguna; // muro de laguna

            Single(Validate(spec), MapIssueKind.NoRoute);
        }

        [Test]
        public void Validate_LagunaQueNoCortaElPaso_NoInformaRutaCortada()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            for (int row = 0; row < Height - 1; row++) tiles[Index(5, row)].Terrain = TerrainIds.Laguna; // deja pasar por la fila 5

            Assert.AreEqual(0, Validate(spec).Count(issue => issue.Kind == MapIssueKind.NoRoute));
        }

        [Test]
        public void Validate_PuebloInexistente_Informa()
        {
            MapData map = Load(NewSpec(out _));
            IReadOnlyList<MapIssue> issues = NewValidator().Validate(map, new SettlementId("fantasma"), CuscoId, CuscoId);
            Single(issues, MapIssueKind.SettlementMissing);
        }

        [Test]
        public void Validate_EdificioEnMontana_InformaConSuCasilla() // TC-MAP-11, I16
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].BuildingId = "tambo";
            tiles[Index(4, 4)].Relief = Relief.Mountain;

            MapIssue issue = Single(Validate(spec), MapIssueKind.BuildingNotAllowed);

            Assert.AreEqual(Hex(4, 4), issue.Coord);
            StringAssert.Contains(PlacementValidator.ReliefForbidsBuilding, issue.Message);
        }

        [Test]
        public void Validate_EdificioValido_NoSeConfundeConCasillaOcupada() // el edificio ya está puesto: no es "ocupada"
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].BuildingId = "tambo";

            Assert.AreEqual(0, Validate(spec).Count);
        }

        [Test]
        public void Validate_ChacraSinMaiz_Informa() // 03_Balance §7.8
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].BuildingId = "chacra";

            MapIssue issue = Single(Validate(spec), MapIssueKind.BuildingNotAllowed);

            StringAssert.Contains(PlacementValidator.MissingResource, issue.Message);
        }

        [Test]
        public void Validate_ChacraEnValleConMaiz_Pasa() // TC-MAP-07
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].BuildingId = "chacra";
            tiles[Index(4, 4)].ResourceId = "maiz";

            Assert.AreEqual(0, Validate(spec).Count);
        }

        [Test]
        public void Validate_RecursoEnTerrenoCiudad_InformaConSuCasilla() // TC-MAP-24 (b), decisión 26-11
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].Terrain = TerrainIds.Ciudad;
            tiles[Index(4, 4)].ResourceId = "maiz";

            MapIssue issue = Single(Validate(spec), MapIssueKind.ResourceNotAllowedOnTerrain);

            Assert.AreEqual(Hex(4, 4), issue.Coord);
            Assert.AreEqual(MapLayer.Resource, issue.Layer);
        }

        [Test]
        public void Validate_CiudadSinRecursoYValleConRecurso_NoInforman()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].Terrain = TerrainIds.Ciudad;
            tiles[Index(5, 4)].ResourceId = "maiz";

            Assert.AreEqual(0, Validate(spec).Count);
        }

        [Test]
        public void Validate_EdificioSinDefinicion_Informa()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].BuildingId = "castillo";

            MapIssue issue = Single(Validate(spec), MapIssueKind.BuildingWithoutDefinition);

            Assert.AreEqual(Hex(4, 4), issue.Coord);
        }

        [Test]
        public void Validate_RioAsimetrico_InformaConLasDosCasillas() // TC-MAP-15
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].RiverBits = 1; // bit 0 (E) sin su par en la casilla vecina

            MapIssue issue = Single(Validate(spec), MapIssueKind.RiverAsymmetric);

            Assert.AreEqual(Hex(4, 4), issue.Coord);
            Assert.AreEqual(Hex(4, 4).Neighbor(0), issue.OtherCoord);
            Assert.AreEqual(TerrainIds.Valle, Load(spec).Grid.Get(Hex(4, 4)).Terrain); // las casillas conservan su terreno
        }

        [Test]
        public void Validate_RioSimetrico_NoInforma() // TC-MAP-15
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].RiverBits = 1;                 // bit 0 (E)
            tiles[Index(5, 4)].RiverBits = 1 << 3;            // bit 3 (W): el par de la casilla vecina

            Assert.AreEqual(0, Validate(spec).Count);
        }

        [Test]
        public void Validate_RioEntrePlanos_NoInforma() // TC-MAP-17: plano–plano sí
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].RiverBits = 1;
            tiles[Index(5, 4)].RiverBits = 1 << 3;

            Assert.AreEqual(0, Validate(spec).Count(issue => issue.Kind == MapIssueKind.RiverNotAllowed));
        }

        [TestCase(Relief.Hill)]
        [TestCase(Relief.Mountain)]
        public void Validate_RioJuntoAColinaOMontana_InformaConLasDosCasillas(Relief relief) // TC-MAP-17
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(5, 4)].Relief = relief;
            tiles[Index(4, 4)].RiverBits = 1;           // E
            tiles[Index(5, 4)].RiverBits = 1 << 3;      // W: arista simétrica

            MapIssue issue = Single(Validate(spec), MapIssueKind.RiverNotAllowed); // una sola vez, no una por cada lado

            Assert.AreEqual(Hex(4, 4), issue.Coord);
            Assert.AreEqual(Hex(5, 4), issue.OtherCoord);
            StringAssert.Contains(RiverRules.ReliefNotAllowed, issue.Message);
        }

        [Test]
        public void Validate_RioJuntoALaguna_Informa() // TC-MAP-17: la laguna nunca
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(5, 4)].Terrain = TerrainIds.Laguna;
            tiles[Index(4, 4)].RiverBits = 1;
            tiles[Index(5, 4)].RiverBits = 1 << 3;

            MapIssue issue = Single(Validate(spec), MapIssueKind.RiverNotAllowed);

            StringAssert.Contains(RiverRules.Water, issue.Message);
        }

        [Test]
        public void Validate_RioAsimetricoJuntoAColina_InformaAsimetriaYTambienNoPermitido() // TC-MAP-15 y TC-MAP-17
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(5, 4)].Relief = Relief.Hill;
            tiles[Index(4, 4)].RiverBits = 1; // sin su par

            IReadOnlyList<MapIssue> issues = Validate(spec);

            Single(issues, MapIssueKind.RiverAsymmetric);
            Single(issues, MapIssueKind.RiverNotAllowed);
        }

        [Test]
        public void Validate_RioHaciaFueraDelMapa_Informa()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(0, 0)].RiverBits = 1 << 3; // W de la esquina: no hay vecina

            MapIssue issue = Single(Validate(spec), MapIssueKind.RiverOutsideMap);

            Assert.AreEqual(Hex(0, 0), issue.Coord);
        }

        [Test]
        public void Validate_PuebloSinTipoDeZona_Informa()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(8, 3)].Zone = ZoneKind.None; // pertenece a Tungasuca pero sin zona

            Single(Validate(spec), MapIssueKind.ZoneInconsistent);
        }

        [Test]
        public void Validate_ZonaSinPueblo_Informa()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].Zone = ZoneKind.Town; // zona de pueblo en una casilla sin pueblo

            MapIssue issue = Single(Validate(spec), MapIssueKind.ZoneInconsistent);

            Assert.AreEqual(Hex(4, 4), issue.Coord);
        }

        [Test]
        public void Validate_VariosErrores_LosInformaTodosALaVez()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].BuildingId = "castillo";
            tiles[Index(0, 0)].RiverBits = 1 << 3;
            var moved = new MapSpec(Width, Height, tiles, new OffsetCoord(5, 0), spec.Settlements);

            IReadOnlyList<MapIssue> issues = Validate(moved);

            Assert.AreEqual(3, issues.Count);
        }

        [Test]
        public void Issue_ToString_UsaColumnaYFila()
        {
            MapSpec spec = NewSpec(out TileSpec[] tiles);
            tiles[Index(4, 4)].BuildingId = "castillo";

            MapIssue issue = Single(Validate(spec), MapIssueKind.BuildingWithoutDefinition);

            StringAssert.Contains("(4, 4)", issue.Message);
        }
    }
}
