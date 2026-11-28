using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Core.Events;
using TupacAmaru.Core.Hud;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Territory;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Ración, abandono y estados de Z4 (#30; 13_Wireframes §4, decisión 22-10): la barra mide la carga y su franja sale de los turnos de
    /// víveres; el abandono se dibuja con ⚑ un turno antes del límite; una enemiga o un líder no traen ración (13 §4). El estado se
    /// actualiza con <see cref="UnitSupplyChanged"/> y <see cref="UnitRetired"/>.
    /// </summary>
    public class HudSupplyTests
    {
        private static readonly HexCoord Tinta = new OffsetCoord(0, 0).ToHex();
        private static readonly HexCoord Field = new OffsetCoord(4, 2).ToHex();
        private static readonly HexCoord EnemyAt = new OffsetCoord(6, 2).ToHex();

        private EventBus _bus;
        private UnitRoster _roster;
        private SelectionState _selection;
        private HudState _hud;
        private AbandonmentSystem _abandonment;
        private int _changes;

        [SetUp]
        public void SetUp()
        {
            var tiles = new TileSpec[8 * 4];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            tiles[0] = new TileSpec { Terrain = TerrainIds.Ciudad, SettlementId = "tinta", Zone = ZoneKind.Town };
            var settlements = new[]
            {
                new SettlementSpec { Id = "tinta", NameKey = "place.tinta", InitialControl = SettlementControl.Rebel, IsSupplyBase = true }
            };
            MapData map = MapLoader.Load(new MapSpec(8, 4, tiles, null, settlements), TestConfigBuilder.Resources());

            UnitCatalog catalog = UnitTestCatalog.Build();
            _roster = new UnitRoster(catalog);
            _bus = new EventBus();
            _selection = new SelectionState();
            // 03_Balance §7.1–§7.2: consumo 0,5 / 1, carga 8, límite de abandono 4.
            var settings = new LogisticsSettings(Fixed4.Half, Fixed4.One, Fixed4.FromUnits(8), 1, 4, 1, Fixed4.FromUnits(2), 50, 1, 50);
            var supply = new SupplyRules(map, catalog, new SimulatedWorkAuras(), settings);
            _abandonment = new AbandonmentSystem(_roster, map, supply, new QuotaLedger(map));
            _hud = new HudState(TestCalendarBuilder.Calendar(20), _roster, _selection, _bus, Faction.Rebel, null, null, supply);
            _hud.Changed += () => _changes++;
        }

        private Unit Select(string definition, HexCoord at, int rations = 0)
        {
            Assert.IsTrue(_roster.TryAdd(definition, at, out Unit unit).IsValid);
            if (rations > 0) CommandSupply.ResupplyFromCommand(unit, Fixed4.FromUnits(rations), Fixed4.FromUnits(8));
            _selection.OnLeftClick(at, _roster);
            return unit;
        }

        [Test]
        public void OwnDeployedUnit_ShowsRationsTurnsAndState()
        {
            Select(UnitIds.Comunero, Field, 5);
            SupplyInfo supply = _hud.Selected.Supply;
            Assert.IsNotNull(supply);
            Assert.AreEqual(Fixed4.FromUnits(5), supply.Rations);
            Assert.AreEqual(Fixed4.FromUnits(8), supply.Capacity);
            Assert.AreEqual(5, supply.TurnsLeft);                                   // 5 ÷ 1
            Assert.AreEqual(SupplyState.Deployed, supply.State);
            Assert.AreEqual(4, supply.DesertionLimit);
        }

        [Test]
        public void OwnUnitInTinta_IsSupplied()
        {
            Select(UnitIds.Comunero, Tinta);
            Assert.AreEqual(SupplyState.Supplied, _hud.Selected.Supply.State);
        }

        [Test] // 13 §4: la enemiga visible, solo estadísticas
        public void EnemyUnit_HasNoSupply()
        {
            Select(UnitIds.Militia, EnemyAt, 3);
            Assert.IsNotNull(_hud.Selected);
            Assert.IsNull(_hud.Selected.Supply);
        }

        [Test]
        public void AbandonmentWarning_OneTurnBeforeLimit()
        {
            Unit unit = Select(UnitIds.Comunero, Field, 2);
            _abandonment.Raise(unit, 3);
            _bus.Publish(new UnitSupplyChanged(1, Domain.Turns.TurnStep.None, "prueba", unit.Id));
            Assert.AreEqual(3, _hud.Selected.Supply.Abandonment);
            Assert.IsTrue(_hud.Selected.Supply.AbandonmentWarning);
        }

        [Test] // TC-HUD-04: solo con eventos
        public void UnitSupplyChanged_OfSelectedUnit_RefreshesZ4()
        {
            Unit unit = Select(UnitIds.Comunero, Field, 5);
            int before = _changes;
            CommandSupply.ResupplyFromCommand(unit, Fixed4.One, Fixed4.FromUnits(8));
            Assert.AreEqual(Fixed4.FromUnits(5), _hud.Selected.Supply.Rations, "sin evento no cambia");
            _bus.Publish(new UnitSupplyChanged(1, Domain.Turns.TurnStep.None, "prueba", unit.Id));
            Assert.AreEqual(before + 1, _changes);
            Assert.AreEqual(Fixed4.FromUnits(6), _hud.Selected.Supply.Rations);
        }

        [Test]
        public void SelectedUnitRetired_Z4ShowsNoUnit()
        {
            Unit unit = Select(UnitIds.Comunero, Field);
            _roster.Remove(unit.Id);
            _bus.Publish(new UnitRetired(1, Domain.Turns.TurnStep.Abandonment, "prueba", unit.Id, unit.Side, unit.DefinitionId,
                Field, null, 0));
            Assert.IsNull(_hud.Selected);
        }

        [Test]
        public void RationGauge_TurnsAndBands() // 13 §4: > 4 amarillo, 3–4 naranja, 1–2 rojo, 0 vacía
        {
            Assert.AreEqual(5, RationGauge.TurnsLeft(Fixed4.FromUnits(5), Fixed4.One));
            Assert.AreEqual(0, RationGauge.TurnsLeft(Fixed4.Half, Fixed4.One));
            Assert.AreEqual(RationBand.Good, RationGauge.Band(Fixed4.FromUnits(5), 5, 4, 3));
            Assert.AreEqual(RationBand.Watch, RationGauge.Band(Fixed4.FromUnits(4), 4, 4, 3));
            Assert.AreEqual(RationBand.Watch, RationGauge.Band(Fixed4.FromUnits(3), 3, 4, 3));
            Assert.AreEqual(RationBand.Low, RationGauge.Band(Fixed4.FromUnits(2), 2, 4, 3));
            Assert.AreEqual(RationBand.Low, RationGauge.Band(Fixed4.Half, 0, 4, 3));
            Assert.AreEqual(RationBand.Empty, RationGauge.Band(Fixed4.Zero, 0, 4, 3));
        }
    }
}
