using System;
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
    /// Edificio propio con la habilidad a ≤ rango (TC-BLD-01; #31). Propio = su bando controla el pueblo de la casilla
    /// (decisión 26-11). Rango 1: equipRange (03 §4) y resupplyRange (03 §7.1).
    /// </summary>
    public class BuildingLocatorTests
    {
        private const int Width = 10;
        private const int Height = 5;
        private const int Range = 1; // 03_Balance §4 (equipRange) y §7.1 (resupplyRange)

        private static readonly BuildingRules[] Buildings =
        {
            new BuildingRules("deposito", new[] { TerrainIds.Ciudad, TerrainIds.Valle }, new[] { Relief.Flat, Relief.Hill }, null,
                new[] { BuildingAbility.Of(BuildingAbilityKind.Equip), BuildingAbility.Of(BuildingAbilityKind.Resupply) }),
            new BuildingRules("iglesia", new[] { TerrainIds.Ciudad, TerrainIds.Valle }, new[] { Relief.Flat, Relief.Hill })
        };

        private static int Index(int col, int row) => row * Width + col;

        private static HexCoord Hex(int col, int row) => new OffsetCoord(col, row).ToHex();

        /// <summary>
        /// Tinta (rebelde) en las columnas 1–3 de la fila 2, con el Depósito en (2, 2); Cusco (realista) en las columnas 7–8
        /// con otro Depósito en (8, 2). Lo demás es valle sin pueblo.
        /// </summary>
        private static TileSpec[] NewTiles()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            foreach (int col in new[] { 1, 2, 3 }) InZone(tiles, col, 2, "tinta");
            foreach (int col in new[] { 7, 8 }) InZone(tiles, col, 2, "cusco");
            tiles[Index(2, 2)].BuildingId = "deposito";
            tiles[Index(8, 2)].BuildingId = "deposito";
            return tiles;
        }

        private static void InZone(TileSpec[] tiles, int col, int row, string settlement)
        {
            tiles[Index(col, row)].SettlementId = settlement;
            tiles[Index(col, row)].Zone = ZoneKind.Town;
        }

        private static MapData Load(TileSpec[] tiles, SettlementControl tinta = SettlementControl.Rebel)
        {
            var settlements = new[]
            {
                new SettlementSpec { Id = "tinta", NameKey = "place.tinta", InitialControl = tinta },
                new SettlementSpec { Id = "cusco", NameKey = "place.cusco", IsIndestructible = true, InitialControl = SettlementControl.Realist }
            };
            return MapLoader.Load(new MapSpec(Width, Height, tiles, null, settlements), TestConfigBuilder.Resources());
        }

        private static BuildingLocator NewLocator() => new BuildingLocator(Buildings);

        [TestCase(BuildingAbilityKind.Equip)]
        [TestCase(BuildingAbilityKind.Resupply)]
        public void CanUse_AUnaCasillaDelDepositoPropio_SeAcepta(BuildingAbilityKind ability) // TC-BLD-01
        {
            MapData map = Load(NewTiles());

            Assert.IsTrue(NewLocator().CanUse(map, Faction.Rebel, ability, Hex(2, 3), Range).IsValid);
        }

        [Test]
        public void CanUse_EnLaCasillaDelDeposito_SeAcepta()
        {
            MapData map = Load(NewTiles());

            Assert.IsTrue(NewLocator().CanUse(map, Faction.Rebel, BuildingAbilityKind.Equip, Hex(2, 2), Range).IsValid);
        }

        [Test]
        public void CanUse_ADosCasillasDelDepositoPropio_SeRechazaConRazon() // TC-BLD-01
        {
            MapData map = Load(NewTiles());
            Assume.That(Hex(2, 4).DistanceTo(Hex(2, 2)), Is.EqualTo(2));

            ValidationResult result = NewLocator().CanUse(map, Faction.Rebel, BuildingAbilityKind.Equip, Hex(2, 4), Range);

            Assert.AreEqual(BuildingLocator.OutOfRange, result.ReasonKey);
        }

        [Test]
        public void CanUse_AUnaCasillaDeUnDepositoDeOtroBando_SeRechazaConRazon() // TC-BLD-01
        {
            MapData map = Load(NewTiles());

            ValidationResult result = NewLocator().CanUse(map, Faction.Rebel, BuildingAbilityKind.Resupply, Hex(8, 3), Range);

            Assert.AreEqual(BuildingLocator.NotOwned, result.ReasonKey);
        }

        [Test]
        public void CanUse_ElOtroBandoUsaSuPropioDeposito()
        {
            MapData map = Load(NewTiles());

            Assert.IsTrue(NewLocator().CanUse(map, Faction.Realist, BuildingAbilityKind.Equip, Hex(8, 3), Range).IsValid);
            Assert.AreEqual(BuildingLocator.NotOwned,
                NewLocator().CanUse(map, Faction.Realist, BuildingAbilityKind.Equip, Hex(2, 3), Range).ReasonKey);
        }

        [Test]
        public void CanUse_EdificioSinLaHabilidad_NoCuenta()
        {
            // Sin ids en el código: la iglesia no equipa porque su lista de habilidades está vacía.
            TileSpec[] tiles = NewTiles();
            tiles[Index(2, 2)].BuildingId = "iglesia";

            ValidationResult result = NewLocator().CanUse(Load(tiles), Faction.Rebel, BuildingAbilityKind.Equip, Hex(2, 3), Range);

            Assert.AreEqual(BuildingLocator.OutOfRange, result.ReasonKey);
        }

        [Test]
        public void CanUse_DepositoFueraDeTodaZona_NoTieneDueno()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(5, 0)].BuildingId = "deposito";

            ValidationResult result = NewLocator().CanUse(Load(tiles), Faction.Rebel, BuildingAbilityKind.Equip, Hex(5, 1), Range);

            Assert.AreEqual(BuildingLocator.NotOwned, result.ReasonKey);
        }

        [TestCase(SettlementControl.Neutral)]
        [TestCase(SettlementControl.NeutralAllied)]
        public void CanUse_DepositoDeUnPuebloNeutral_NoEsPropio(SettlementControl control)
        {
            MapData map = Load(NewTiles(), control);

            ValidationResult result = NewLocator().CanUse(map, Faction.Rebel, BuildingAbilityKind.Equip, Hex(2, 3), Range);

            Assert.AreEqual(BuildingLocator.NotOwned, result.ReasonKey);
        }

        [Test]
        public void TryFindOwned_DevuelveElMasCercano()
        {
            TileSpec[] tiles = NewTiles();
            tiles[Index(3, 2)].BuildingId = "deposito"; // dos depósitos propios: (2, 2) y (3, 2)

            bool found = NewLocator().TryFindOwned(Load(tiles), Faction.Rebel, BuildingAbilityKind.Equip, Hex(3, 2), Range, out HexCoord at);

            Assert.IsTrue(found);
            Assert.AreEqual(Hex(3, 2), at);
        }

        [Test]
        public void TryFindOwned_SinNinguno_DevuelveFalso()
        {
            bool found = NewLocator().TryFindOwned(Load(NewTiles()), Faction.Rebel, BuildingAbilityKind.Stable, Hex(2, 3), Range, out _);

            Assert.IsFalse(found);
        }

        [Test]
        public void CanUse_RangoCero_SoloLaMismaCasilla()
        {
            MapData map = Load(NewTiles());

            Assert.IsTrue(NewLocator().CanUse(map, Faction.Rebel, BuildingAbilityKind.Equip, Hex(2, 2), 0).IsValid);
            Assert.IsFalse(NewLocator().CanUse(map, Faction.Rebel, BuildingAbilityKind.Equip, Hex(2, 3), 0).IsValid);
        }

        [Test]
        public void CanUse_RangoNegativo_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                NewLocator().CanUse(Load(NewTiles()), Faction.Rebel, BuildingAbilityKind.Equip, Hex(2, 2), -1));
        }

        [Test]
        public void OwnerOf_SigueElControlDelPueblo()
        {
            MapData map = Load(NewTiles());

            Assert.AreEqual(Faction.Rebel, BuildingLocator.OwnerOf(map, map.Grid.Get(Hex(2, 2))));
            Assert.AreEqual(Faction.Realist, BuildingLocator.OwnerOf(map, map.Grid.Get(Hex(8, 2))));
            Assert.IsNull(BuildingLocator.OwnerOf(map, map.Grid.Get(Hex(5, 0))));
        }
    }
}
