using System;
using NUnit.Framework;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Territory;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Equipar y desequipar en el Depósito (TC-UNIT-03, TC-UNIT-05; 03_Balance §4; decisión 26-11): a ≤ equipRange de un Depósito
    /// propio, 1 cambio por unidad y turno, sin gastar movimiento; una unidad Ocupada no equipa.
    /// </summary>
    public class DepotEquippingTests
    {
        private const int Width = 10;
        private const int Height = 5;
        private const int EquipRange = 1;      // 03_Balance §4 (equipRange)
        private const int ChangesPerTurn = 1;  // 03_Balance §4 (equipChangesPerTurn, decisión 26-11)

        private static readonly BuildingRules[] Buildings =
        {
            new BuildingRules("deposito", new[] { TerrainIds.Ciudad, TerrainIds.Valle }, new[] { Relief.Flat, Relief.Hill }, null,
                new[] { BuildingAbility.Of(BuildingAbilityKind.Equip), BuildingAbility.Of(BuildingAbilityKind.Resupply) })
        };

        private MapData _map;
        private UnitRoster _roster;
        private Depot _depot;
        private DepotEquipping _equipping;

        private static int Index(int col, int row) => row * Width + col;

        private static HexCoord Hex(int col, int row) => new OffsetCoord(col, row).ToHex();

        /// <summary>Tinta (rebelde) en las columnas 1–3 de la fila 2, con el Depósito en (2, 2); Cusco (realista) con otro en (8, 2).</summary>
        [SetUp]
        public void SetUp()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            foreach (int col in new[] { 1, 2, 3 }) InZone(tiles, col, "tinta");
            foreach (int col in new[] { 7, 8 }) InZone(tiles, col, "cusco");
            tiles[Index(2, 2)].BuildingId = "deposito";
            tiles[Index(8, 2)].BuildingId = "deposito";
            var settlements = new[]
            {
                new SettlementSpec { Id = "tinta", NameKey = "place.tinta", InitialControl = SettlementControl.Rebel },
                new SettlementSpec { Id = "cusco", NameKey = "place.cusco", IsIndestructible = true, InitialControl = SettlementControl.Realist }
            };
            _map = MapLoader.Load(new MapSpec(Width, Height, tiles, null, settlements), TestConfigBuilder.Resources());

            UnitCatalog catalog = UnitTestCatalog.Build();
            _roster = new UnitRoster(catalog);
            _depot = new Depot();
            _depot.Add(UnitTestCatalog.Spear, 1);
            _depot.Add(UnitTestCatalog.Musket, 1);
            _equipping = new DepotEquipping(catalog, new BuildingLocator(Buildings), EquipRange, ChangesPerTurn);
        }

        private static void InZone(TileSpec[] tiles, int col, string settlement)
        {
            tiles[Index(col, 2)].SettlementId = settlement;
            tiles[Index(col, 2)].Zone = ZoneKind.Town;
        }

        private Unit Comunero(int col, int row)
        {
            Assert.IsTrue(_roster.TryAdd(UnitIds.Comunero, Hex(col, row), out Unit unit).IsValid);
            return unit;
        }

        // ---------- TC-UNIT-03: dónde se equipa ----------

        [Test]
        public void Equip_AUnaCasillaDelDepositoPropio_ElObjetoSaleDelInventario() // TC-UNIT-03
        {
            Unit unit = Comunero(2, 3);

            ValidationResult result = _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Spear);

            Assert.IsTrue(result.IsValid, result.ReasonKey);
            Assert.AreEqual(UnitTestCatalog.Spear, unit.Loadout.EquipmentId);
            Assert.AreEqual(0, _depot.Count(UnitTestCatalog.Spear), "era la última lanza");
        }

        [Test]
        public void Unequip_JuntoAlDeposito_ElObjetoVuelve() // TC-UNIT-03
        {
            Unit unit = Comunero(2, 3);
            _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Spear);
            unit.ResetTurnState(); // nuevo turno: el límite de 1 cambio vuelve a 0

            ValidationResult result = _equipping.Unequip(unit, _map, _depot, EquipmentSlot.Equipment);

            Assert.IsTrue(result.IsValid, result.ReasonKey);
            Assert.IsNull(unit.Loadout.EquipmentId);
            Assert.AreEqual(1, _depot.Count(UnitTestCatalog.Spear));
        }

        [Test]
        public void Equip_ADosCasillas_SeRechazaYNadaCambia() // TC-UNIT-03
        {
            Unit unit = Comunero(2, 4);
            Assume.That(Hex(2, 4).DistanceTo(Hex(2, 2)), Is.EqualTo(2));

            ValidationResult result = _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Spear);

            Assert.AreEqual(BuildingLocator.OutOfRange, result.ReasonKey);
            Assert.IsNull(unit.Loadout.EquipmentId);
            Assert.AreEqual(1, _depot.Count(UnitTestCatalog.Spear));
            Assert.AreEqual(0, unit.EquipChangesThisTurn);
        }

        [Test]
        public void Equip_JuntoAlDepositoDeOtroBando_SeRechaza() // TC-UNIT-03, TC-BLD-01
        {
            Unit unit = Comunero(8, 3);

            Assert.AreEqual(BuildingLocator.NotOwned, _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Spear).ReasonKey);
        }

        [Test]
        public void Equip_ObjetoQueNoEstaEnElDeposito_SeRechaza()
        {
            Unit unit = Comunero(2, 3);

            Assert.AreEqual(DepotEquipping.NotInDepot, _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Taclla).ReasonKey);
        }

        [Test]
        public void Equip_IdQueNoEsEquipamiento_SeRechaza()
        {
            Unit unit = Comunero(2, 3);
            _depot.Add("montura", 1); // la silla del inventario no se equipa (03 §7.4)

            Assert.AreEqual(LoadoutValidator.UnknownItem, _equipping.Equip(unit, _map, _depot, "montura").ReasonKey);
            Assert.AreEqual(1, _depot.Count("montura"));
        }

        [Test]
        public void Equip_ConLaRanuraOcupada_CambiaUnObjetoPorOtroYCuentaUnCambio() // TC-UNIT-05
        {
            Unit unit = Comunero(2, 3);
            _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Spear);
            unit.ResetTurnState();

            ValidationResult result = _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Musket);

            Assert.IsTrue(result.IsValid, result.ReasonKey);
            Assert.AreEqual(UnitTestCatalog.Musket, unit.Loadout.EquipmentId);
            Assert.AreEqual(1, _depot.Count(UnitTestCatalog.Spear), "la lanza vuelve");
            Assert.AreEqual(0, _depot.Count(UnitTestCatalog.Musket));
            Assert.AreEqual(1, unit.EquipChangesThisTurn);
        }

        [Test]
        public void Equip_ElMismoObjetoQueYaLleva_SeRechaza()
        {
            Unit unit = Comunero(2, 3);
            _depot.Add(UnitTestCatalog.Spear, 1);
            _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Spear);
            unit.ResetTurnState();

            Assert.AreEqual(DepotEquipping.AlreadyEquipped, _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Spear).ReasonKey);
        }

        [Test]
        public void Unequip_RanuraVacia_SeRechaza()
        {
            Unit unit = Comunero(2, 3);

            Assert.AreEqual(DepotEquipping.SlotEmpty, _equipping.Unequip(unit, _map, _depot, EquipmentSlot.Equipment).ReasonKey);
            Assert.AreEqual(DepotEquipping.SlotEmpty, _equipping.Unequip(unit, _map, _depot, EquipmentSlot.Mount).ReasonKey);
        }

        [Test]
        public void EquipYUnequip_AnimalDeCarga_UsaLaRanuraDeMontura()
        {
            Unit unit = Comunero(2, 3);
            _depot.Add(UnitTestCatalog.PackAnimal, 1);

            Assert.IsTrue(_equipping.Equip(unit, _map, _depot, UnitTestCatalog.PackAnimal).IsValid);
            Assert.AreEqual(UnitTestCatalog.PackAnimal, unit.Loadout.MountId);
            Assert.IsNull(unit.Loadout.EquipmentId);
        }

        // ---------- TC-UNIT-05: 1 cambio por turno, sin gasto de movimiento; Ocupada ----------

        [Test]
        public void Equip_SegundoCambioDelTurno_SeRechazaConRazon() // TC-UNIT-05
        {
            Unit unit = Comunero(2, 3);
            Assert.IsTrue(_equipping.Equip(unit, _map, _depot, UnitTestCatalog.Spear).IsValid);

            ValidationResult unequip = _equipping.Unequip(unit, _map, _depot, EquipmentSlot.Equipment);

            Assert.AreEqual(DepotEquipping.ChangeLimitReached, unequip.ReasonKey);
            Assert.AreEqual(UnitTestCatalog.Spear, unit.Loadout.EquipmentId, "nada cambia");
        }

        [Test]
        public void Equip_NoGastaMovimientoNiTerminaElTurno() // TC-UNIT-05
        {
            Unit unit = Comunero(2, 3);
            Fixed4 before = unit.MovementLeft;

            _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Spear);

            Assert.AreEqual(before, unit.MovementLeft);
            Assert.IsFalse(unit.HasOrders);
        }

        [Test]
        public void ResetTurnState_PermiteUnNuevoCambio() // TC-UNIT-05
        {
            Unit unit = Comunero(2, 3);
            _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Spear);

            unit.ResetTurnState();

            Assert.AreEqual(0, unit.EquipChangesThisTurn);
            Assert.IsTrue(_equipping.CanUnequip(unit, _map, EquipmentSlot.Equipment).IsValid);
        }

        [Test]
        public void Equip_UnidadOcupada_SeRechazaConRazon() // TC-UNIT-05
        {
            Unit unit = Comunero(2, 3);
            unit.IsBusy = true;

            Assert.AreEqual(DepotEquipping.Busy, _equipping.Equip(unit, _map, _depot, UnitTestCatalog.Spear).ReasonKey);
            Assert.AreEqual(1, _depot.Count(UnitTestCatalog.Spear));
        }

        [Test]
        public void Constructor_ValoresFueraDeRango_Lanza()
        {
            UnitCatalog catalog = UnitTestCatalog.Build();
            var locator = new BuildingLocator(Buildings);
            Assert.Throws<ArgumentOutOfRangeException>(() => new DepotEquipping(catalog, locator, -1, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new DepotEquipping(catalog, locator, 1, 0));
        }

        // ---------- casilla 7 del panel ----------

        [Test]
        public void EquipAction_HabilitadaJuntoAlDepositoYDeshabilitadaConRazonLejos()
        {
            Unit near = Comunero(2, 3);
            Unit far = Comunero(5, 0);
            var context = new ActionContext(_roster, _map.Grid, new MovePlanner(_map.Grid, TestConfigBuilder.NewMovementCost(), _roster), null, _map);
            var action = new EquipAction(_equipping);

            Assert.AreEqual(UnitActionId.Equip, action.Id);
            Assert.IsTrue(action.CanExecute(near, context).IsValid);
            Assert.AreEqual(BuildingLocator.OutOfRange, action.CanExecute(far, context).ReasonKey);
        }
    }
}
