using NUnit.Framework;
using TupacAmaru.Core.Events;
using TupacAmaru.Core.Hud;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Horses;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Estado «A caballo» de Z4 (#34; 13_Wireframes §4; 04 §12.21 <c>status.mounted</c>): el HUD lo lee del <see cref="HorseRiding"/> y se
    /// actualiza con <see cref="HorsesChanged"/>.
    /// </summary>
    public class HudHorseTests
    {
        private static readonly HexCoord Field = new OffsetCoord(4, 2).ToHex();

        private EventBus _bus;
        private UnitRoster _roster;
        private SelectionState _selection;
        private HorseRegistry _horses;
        private HorseRiding _riding;
        private HudState _hud;

        [SetUp]
        public void SetUp()
        {
            var tiles = new TileSpec[8 * 4];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            MapData map = MapLoader.Load(new MapSpec(8, 4, tiles, null, new SettlementSpec[0]), TestConfigBuilder.Resources());

            UnitCatalog catalog = UnitTestCatalog.Build();
            _roster = new UnitRoster(catalog);
            _bus = new EventBus();
            _selection = new SelectionState();
            // 03_Balance §7.1–§7.2: consumo 0,5 / 1, carga 8, límite de abandono 4.
            var settings = new LogisticsSettings(Fixed4.Half, Fixed4.One, Fixed4.FromUnits(8), 1, 4, 1, Fixed4.FromUnits(2), 50, 1, 50);
            var supply = new SupplyRules(map, catalog, new SimulatedWorkAuras(), settings);
            _horses = new HorseRegistry();
            // 03 §7.6: cría 4 / 3 / tope 6, guardia 1; equipRange 1; iniciales 2 y 1.
            var horseSettings = new HorseSettings(4, Fixed4.FromUnits(3), 6, 1, 1, 2, 1, UnitTestCatalog.Horse, "montura");
            _riding = new HorseRiding(_horses, new StableLocator(map, new BuildingRules[0]), horseSettings);
            _hud = new HudState(TestCalendarBuilder.Calendar(20), _roster, _selection, _bus, Faction.Rebel, null, null, supply, _riding);
        }

        [Test]
        public void MountedUnit_ShowsMounted_AfterHorsesChanged()
        {
            Horse horse = _horses.AddInStable(Faction.Rebel, Field, true);
            _horses.MoveTo(horse, HorseLocation.Loose, Field, null);
            Assert.IsTrue(_roster.TryAdd(UnitIds.Comunero, Field, out Unit unit).IsValid);
            _selection.OnLeftClick(Field, _roster);
            Assert.IsFalse(_hud.Selected.Supply.IsMounted);

            Assert.IsTrue(_riding.TryMount(unit).IsValid);
            _bus.Publish(new HorsesChanged(1, TurnStep.PlayerPhase, "prueba", Faction.Rebel));

            Assert.IsTrue(_hud.Selected.Supply.IsMounted);
        }
    }
}
