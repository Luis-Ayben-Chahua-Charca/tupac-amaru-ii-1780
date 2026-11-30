using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Horses;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Territory;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Caballos como entidad (#34, US-16; 01 §10.4; 03 §4.3 y §7.6; 11 §6.9; decisiones del humano, 29-11): TC-HORSE-01…04 y 06…11.
    /// Mapa de 8 × 3 en valle: Tinta (base de abastecimiento rebelde) con su ciudad en (0,0) y su Establo en (1,0); Sicuani (rebelde) en la
    /// fila 2 con otro Establo; el resto es campo abierto.
    /// </summary>
    public class HorseTests
    {
        private const int Width = 8;
        private const int Height = 3;

        private static readonly HexCoord TintaCity = Hex(0, 0);    // zona de Tinta, sin Establo
        private static readonly HexCoord TintaStable = Hex(1, 0);  // Establo de Tinta (en su zona)
        private static readonly HexCoord NearStable = Hex(2, 0);   // fuera de la zona, a 1 del Establo
        private static readonly HexCoord FarFromStable = Hex(4, 0);
        private static readonly HexCoord Open = Hex(5, 1);
        private static readonly HexCoord NextToOpen = Hex(6, 1);
        private static readonly HexCoord TwoFromOpen = Hex(7, 1);
        private static readonly HexCoord SicuaniStable = Hex(6, 2);

        private const string Saddle = "montura";   // objeto del Depósito que se gasta al ensillar

        private static Fixed4 U(int units) => Fixed4.FromUnits(units);
        private static HexCoord Hex(int col, int row) => new OffsetCoord(col, row).ToHex();

        private static int Index(HexCoord at)
        {
            OffsetCoord offset = OffsetCoord.FromHex(at);
            return offset.Row * Width + offset.Col;
        }

        // 03 §7.6: cría cada 4 turnos, 3 Comida, tope 6; horseGuardRange 1; equipRange 1 (Q3); iniciales 2 y 1 ensillado (Q2).
        private static HorseSettings Settings() =>
            new HorseSettings(4, U(3), 6, 1, 1, 2, 1, UnitTestCatalog.Horse, Saddle);

        // 03 §7.1: consumo Abastecido 0,5 y Desplegado 1, carga 8 (para TC-HORSE-09).
        private static LogisticsSettings LogisticsSettings() =>
            new LogisticsSettings(Fixed4.Half, Fixed4.One, U(8), 1, 4, 1, U(2), 50, 1, 50);

        private static BuildingRules[] Buildings() => new[]
        {
            new BuildingRules("establo", new[] { TerrainIds.Valle }, new[] { Relief.Flat }, null,
                new[] { BuildingAbility.Of(BuildingAbilityKind.Stable) })
        };

        private MapData _map;
        private UnitRoster _roster;
        private FactionStockpiles _stockpiles;
        private HorseRegistry _horses;
        private StableLocator _stables;
        private HorseRiding _riding;
        private StableSystem _breeding;
        private HorseCaptureRule _capture;

        [SetUp]
        public void SetUp()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = TerrainIds.Valle };
            tiles[Index(TintaCity)] = new TileSpec { Terrain = TerrainIds.Ciudad, SettlementId = "tinta", Zone = ZoneKind.Town };
            tiles[Index(TintaStable)] = new TileSpec
                { Terrain = TerrainIds.Valle, SettlementId = "tinta", Zone = ZoneKind.Town, BuildingId = "establo" };
            tiles[Index(SicuaniStable)] = new TileSpec
                { Terrain = TerrainIds.Valle, SettlementId = "sicuani", Zone = ZoneKind.Town, BuildingId = "establo" };
            var settlements = new[]
            {
                new SettlementSpec
                    { Id = "tinta", NameKey = "place.tinta", NeutralQuota = 4, InitialControl = SettlementControl.Rebel, IsSupplyBase = true },
                new SettlementSpec { Id = "sicuani", NameKey = "place.sicuani", NeutralQuota = 3, InitialControl = SettlementControl.Rebel }
            };
            _map = MapLoader.Load(new MapSpec(Width, Height, tiles, null, settlements), new ResourceRules[0]);

            _roster = new UnitRoster(UnitTestCatalog.Build());
            _stockpiles = new FactionStockpiles(EconomyFixture.Caps());
            _horses = new HorseRegistry();
            _stables = new StableLocator(_map, Buildings());
            _riding = new HorseRiding(_horses, _stables, Settings());
            _breeding = new StableSystem(_horses, _stables, _stockpiles, Settings());
            _capture = new HorseCaptureRule(_horses, _roster, Settings());
        }

        private Unit Add(HexCoord at, string definition = UnitIds.Comunero, string equipment = null)
        {
            Assert.IsTrue(_roster.TryAdd(definition, at, out Unit unit).IsValid);
            if (equipment != null) Assert.IsTrue(unit.TryEquip(equipment).IsValid);
            return unit;
        }

        private Horse LooseSaddled(HexCoord at, Faction side = Faction.Rebel)
        {
            Horse horse = _horses.AddInStable(side, TintaStable, true);
            _horses.MoveTo(horse, HorseLocation.Loose, at, null);
            return horse;
        }

        private Depot RebelDepot => _stockpiles.Get(Faction.Rebel).Depot;

        private ResourcePool RebelReserve => _stockpiles.Get(Faction.Rebel).Resources;

        // Cada caballo en exactamente un lugar, con los datos de ese lugar y de ningún otro (I17).
        private void AssertOnePlaceEach()
        {
            var riders = new HashSet<UnitId>();
            foreach (Horse horse in _horses.Horses)
            {
                switch (horse.Location)
                {
                    case HorseLocation.InStable:
                    case HorseLocation.Loose:
                        Assert.IsTrue(horse.Tile.HasValue, $"{horse.Id} sin casilla");
                        Assert.IsNull(horse.Rider);
                        Assert.IsNull(horse.LeaderArriero);
                        break;
                    case HorseLocation.Mounted:
                        Assert.IsNull(horse.Tile);
                        Assert.IsTrue(horse.Rider.HasValue);
                        Assert.IsNull(horse.LeaderArriero);
                        Assert.IsTrue(riders.Add(horse.Rider.Value), $"{horse.Rider} monta dos caballos");
                        break;
                    case HorseLocation.Led:
                        Assert.IsNull(horse.Tile);
                        Assert.IsNull(horse.Rider);
                        Assert.IsTrue(horse.LeaderArriero.HasValue);
                        break;
                }
            }
        }

        // ── Caballos iniciales (Q2) ────────────────────────────────────────────────────────────

        [Test]
        public void PlaceInitial_PutsTwoInSupplyBaseStable_OneSaddled()
        {
            Assert.IsTrue(HorseSetup.PlaceInitial(_horses, _stables, Faction.Rebel, Settings()));

            Assert.AreEqual(2, _horses.CountInStable(TintaStable));
            Assert.AreEqual(0, _horses.CountInStable(SicuaniStable));
            Assert.IsTrue(_horses.Horses[0].Saddled);
            Assert.IsFalse(_horses.Horses[1].Saddled);
        }

        [Test]
        public void PlaceInitial_FactionWithoutStableInBase_PlacesNone()
        {
            Assert.IsFalse(HorseSetup.PlaceInitial(_horses, _stables, Faction.Realist, Settings()));
            Assert.AreEqual(0, _horses.Count);
        }

        // ── TC-HORSE-01 · Ensillar ────────────────────────────────────────────────────────────

        [Test]
        public void TrySaddle_WithSaddleInDepot_SpendsOneAndSaddlesForever()
        {
            Horse horse = _horses.AddInStable(Faction.Rebel, TintaStable, false);
            RebelDepot.Add(Saddle, 2);

            Assert.IsTrue(_riding.TrySaddle(Faction.Rebel, TintaStable, RebelDepot, out Horse saddled).IsValid);

            Assert.AreSame(horse, saddled);
            Assert.IsTrue(horse.Saddled);
            Assert.AreEqual(1, RebelDepot.Count(Saddle));
        }

        [Test]
        public void TrySaddle_NoSaddleInDepot_Fails()
        {
            Horse horse = _horses.AddInStable(Faction.Rebel, TintaStable, false);

            Assert.AreEqual(HorseRiding.NoSaddle, _riding.TrySaddle(Faction.Rebel, TintaStable, RebelDepot, out _).ReasonKey);
            Assert.IsFalse(horse.Saddled);
        }

        [Test]
        public void TrySaddle_AllSaddled_FailsWithoutSpending()
        {
            _horses.AddInStable(Faction.Rebel, TintaStable, true);
            RebelDepot.Add(Saddle, 1);

            Assert.AreEqual(HorseRiding.AllSaddled, _riding.TrySaddle(Faction.Rebel, TintaStable, RebelDepot, out _).ReasonKey);
            Assert.AreEqual(1, RebelDepot.Count(Saddle));
        }

        [Test]
        public void TrySaddle_OtherFactionsStable_Fails()
        {
            _horses.AddInStable(Faction.Rebel, TintaStable, false);
            RebelDepot.Add(Saddle, 1);

            Assert.AreEqual(HorseRiding.NoneNear, _riding.TrySaddle(Faction.Realist, TintaStable, RebelDepot, out _).ReasonKey);
        }

        // ── TC-HORSE-02 · Montar ──────────────────────────────────────────────────────────────

        [Test]
        public void TryMount_FromStableInRange_MountsAndSpendsMovement()
        {
            Horse horse = _horses.AddInStable(Faction.Rebel, TintaStable, true);
            Unit unit = Add(NearStable);

            Assert.IsTrue(_riding.TryMount(unit).IsValid);

            Assert.AreEqual(HorseLocation.Mounted, horse.Location);
            Assert.AreEqual(unit.Id, horse.Rider);
            Assert.AreEqual(UnitTestCatalog.Horse, unit.Loadout.MountId);
            Assert.AreEqual(U(2), unit.MovementLeft);           // 03 §4.3: consume lo que queda y deja mountMoveBonus (29-11)
            Assert.AreEqual(0, _horses.CountInStable(TintaStable));
        }

        [Test]
        public void TryMount_NextTurn_MovesAsRider()
        {
            _horses.AddInStable(Faction.Rebel, TintaStable, true);
            Unit unit = Add(NearStable);
            Assert.IsTrue(_riding.TryMount(unit).IsValid);

            unit.ResetTurnState();

            Assert.AreEqual(U(5), unit.MovementLeft);           // 03 §4.1 y §4.3: 3 a pie + 2 del caballo
        }

        [Test]
        public void TryMount_StableOutOfRange_FailsNoneNear()
        {
            _horses.AddInStable(Faction.Rebel, TintaStable, true);
            Unit unit = Add(FarFromStable);

            Assert.AreEqual(HorseRiding.NoneNear, _riding.TryMount(unit).ReasonKey);
            Assert.AreEqual(U(3), unit.MovementLeft);
        }

        [Test]
        public void TryMount_OnlyUnsaddledNear_FailsNotSaddled()
        {
            _horses.AddInStable(Faction.Rebel, TintaStable, false);
            Unit unit = Add(NearStable);

            Assert.AreEqual(HorseRiding.NotSaddled, _riding.TryMount(unit).ReasonKey);
        }

        [Test]
        public void TryMount_LooseSaddledAdjacent_Mounts()
        {
            Horse horse = LooseSaddled(NextToOpen);
            Unit unit = Add(Open);

            Assert.IsTrue(_riding.TryMount(unit).IsValid);
            Assert.AreEqual(unit.Id, horse.Rider);
        }

        [Test]
        public void TryMount_LooseOnOwnTile_PreferredOverAdjacent()
        {
            LooseSaddled(NextToOpen);
            Horse here = LooseSaddled(Open);
            Unit unit = Add(Open);

            Assert.IsTrue(_riding.TryMount(unit).IsValid);
            Assert.AreEqual(unit.Id, here.Rider);
        }

        [Test]
        public void TryMount_LooseTwoTilesAway_FailsNoneNear()
        {
            LooseSaddled(TwoFromOpen);
            Assert.AreEqual(1, Open.DistanceTo(NextToOpen));
            Assert.AreEqual(2, Open.DistanceTo(TwoFromOpen));

            Assert.AreEqual(HorseRiding.NoneNear, _riding.TryMount(Add(Open)).ReasonKey);
        }

        [Test]
        public void TryMount_EnemyLooseHorse_FailsNoneNear()
        {
            LooseSaddled(Open, Faction.Realist);

            Assert.AreEqual(HorseRiding.NoneNear, _riding.TryMount(Add(Open)).ReasonKey);
        }

        [Test]
        public void TryMount_AlreadyMounted_Fails()
        {
            LooseSaddled(Open);
            LooseSaddled(NextToOpen);
            Unit unit = Add(Open);
            Assert.IsTrue(_riding.TryMount(unit).IsValid);

            Assert.AreEqual(HorseRiding.AlreadyMounted, _riding.TryMount(unit).ReasonKey);
        }

        [Test]
        public void TryMount_WithPackAnimal_Fails()
        {
            LooseSaddled(Open);
            Unit unit = Add(Open);
            Assert.IsTrue(unit.TryEquip(UnitTestCatalog.PackAnimal).IsValid);

            Assert.AreEqual(HorseRiding.PackAnimal, _riding.TryMount(unit).ReasonKey);
        }

        [Test]
        public void TryMount_Busy_Fails()
        {
            LooseSaddled(Open);
            Unit unit = Add(Open);
            unit.IsBusy = true;

            Assert.AreEqual(Unit.BusyReason, _riding.TryMount(unit).ReasonKey);
        }

        // ── TC-HORSE-03 y TC-HORSE-10 · Desmontar ─────────────────────────────────────────────

        [Test]
        public void TryDismount_OutsideStableZone_LeavesHorseLoose_AndCostsNothing()
        {
            Horse horse = LooseSaddled(Open);
            Unit unit = Add(Open);
            Assert.IsTrue(_riding.TryMount(unit).IsValid);
            unit.ResetTurnState();

            Assert.IsTrue(_riding.TryDismount(unit, out Horse released).IsValid);

            Assert.AreSame(horse, released);
            Assert.AreEqual(HorseLocation.Loose, horse.Location);
            Assert.AreEqual(Open, horse.Tile);
            Assert.IsNull(unit.Loadout.MountId);
            Assert.AreEqual(U(3), unit.MovementLeft);           // no cuesta; se limita al movimiento a pie (3)
        }

        [Test]
        public void TryDismount_InZoneWithOwnStable_StoresHorse()
        {
            Horse horse = LooseSaddled(TintaCity);
            Unit unit = Add(TintaCity);
            Assert.IsTrue(_riding.TryMount(unit).IsValid);
            unit.ResetTurnState();

            Assert.IsTrue(_riding.TryDismount(unit, out _).IsValid);

            Assert.AreEqual(HorseLocation.InStable, horse.Location);
            Assert.AreEqual(TintaStable, horse.Tile);
            Assert.IsTrue(horse.Saddled);
        }

        // ── TC-HORSE-13 · Sin bucle montar y desmontar (Q16, decisión del humano, 29-11) ────────

        [Test]
        public void TryDismount_SameTurnAsMount_RejectedJustMounted()
        {
            Horse horse = LooseSaddled(Open);
            Unit unit = Add(Open);
            Assert.IsTrue(_riding.TryMount(unit).IsValid);

            Assert.AreEqual(HorseRiding.JustMounted, _riding.TryDismount(unit, out _).ReasonKey);
            Assert.AreEqual(unit.Id, horse.Rider);
        }

        [Test]
        public void TryMount_AfterDismountWithNoMovement_RejectedNoMovement()
        {
            LooseSaddled(Open);
            Unit unit = Add(Open);
            Assert.IsTrue(_riding.TryMount(unit).IsValid);
            unit.ResetTurnState();
            Walk(unit, Hex(0, 1));                               // gasta los 5 a caballo
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft);

            Assert.IsTrue(_riding.TryDismount(unit, out _).IsValid);

            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft);    // desmontar no da movimiento
            Assert.AreEqual(HorseRiding.NoMovement, _riding.TryMount(unit).ReasonKey);
        }

        [Test]
        public void TryMount_AfterDismountWithMovementLeft_Allowed()
        {
            LooseSaddled(Open);
            Unit unit = Add(Open);
            Assert.IsTrue(_riding.TryMount(unit).IsValid);
            unit.ResetTurnState();
            Assert.IsTrue(_riding.TryDismount(unit, out _).IsValid);   // le quedan 3 (a pie)

            Assert.IsTrue(_riding.TryMount(unit).IsValid);
            Assert.AreEqual(U(2), unit.MovementLeft);           // mountMoveBonus
        }

        [Test] // TC-HORSE-13 (29-11): 3 a pie, avanza 2, monta → quedan 2; mueve 2 y no puede desmontar
        public void TryMount_AfterWalkingTwo_LeavesMountBonus_ThenMovesTwo()
        {
            LooseSaddled(NextToOpen);
            Unit unit = Add(Hex(3, 1));
            Walk(unit, Open);                                    // 2 casillas: le queda 1
            Assert.AreEqual(U(1), unit.MovementLeft);

            Assert.IsTrue(_riding.TryMount(unit).IsValid);

            Assert.AreEqual(U(2), unit.MovementLeft);
            Walk(unit, Hex(3, 1));                               // huye 2 casillas
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft);
            Assert.AreEqual(HorseRiding.JustMounted, _riding.TryDismount(unit, out _).ReasonKey);
        }

        [Test]
        public void MountAt_NoMovement_RejectedAndRightClickResolvesMove()
        {
            LooseSaddled(NextToOpen);
            Unit unit = Add(Hex(2, 1));
            Walk(unit, Open);                                    // gasta los 3 a pie
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft);

            Assert.AreEqual(HorseRiding.NoMovement, _riding.CanMountAt(unit, NextToOpen).ReasonKey);
            Assert.AreNotEqual(UnitActionId.Mount, Resolver().Resolve(unit, NextToOpen, Context()).Action);
        }

        [Test]
        public void TryDismount_NotMounted_Fails()
        {
            Assert.AreEqual(HorseRiding.NotMounted, _riding.TryDismount(Add(Open), out Horse horse).ReasonKey);
            Assert.IsNull(horse);
        }

        [Test]
        public void OnRiderRetired_LeavesHorseLooseWhereItWas()
        {
            Horse horse = LooseSaddled(Open);
            Unit unit = Add(Open);
            Assert.IsTrue(_riding.TryMount(unit).IsValid);

            _riding.OnRiderRetired(unit.Id, Open);

            Assert.AreEqual(HorseLocation.Loose, horse.Location);
            Assert.AreEqual(Open, horse.Tile);
        }

        // ── TC-HORSE-04 · Relevo ──────────────────────────────────────────────────────────────

        [Test]
        public void Relay_SpearmanDismounts_MusketeerMountsSameHorse()
        {
            Horse horse = LooseSaddled(Open);
            Unit spearman = Add(Open, equipment: UnitTestCatalog.Spear);
            Unit musketeer = Add(NextToOpen, equipment: UnitTestCatalog.Musket);
            Assert.IsTrue(_riding.TryMount(spearman).IsValid);
            spearman.ResetTurnState();                           // montó el turno anterior

            Assert.IsTrue(_riding.TryDismount(spearman, out _).IsValid);
            Assert.IsTrue(_riding.TryMount(musketeer).IsValid);  // TC-HORSE-13: el relevo en el mismo turno sigue valiendo
            Assert.AreEqual(HorseRiding.JustMounted, _riding.TryDismount(musketeer, out _).ReasonKey);

            Assert.AreEqual(musketeer.Id, horse.Rider);
            Assert.IsFalse(_riding.IsMounted(spearman));
            AssertOnePlaceEach();
        }

        // ── Orden 6 (MountAction) ─────────────────────────────────────────────────────────────

        [Test]
        public void MountAction_TogglesAndNamesTheSlot()
        {
            LooseSaddled(Open);
            Unit unit = Add(Open);
            var action = new MountAction(_riding);

            Assert.AreEqual(ActionTextKeys.NameOf(UnitActionId.Mount), action.NameKeyFor(unit));
            Assert.IsTrue(action.Toggle(unit).IsValid);
            Assert.AreEqual(ActionTextKeys.Dismount, action.NameKeyFor(unit));
            Assert.AreEqual(HorseRiding.JustMounted, action.Toggle(unit).ReasonKey);   // Q16
            unit.ResetTurnState();
            Assert.IsTrue(action.Toggle(unit).IsValid);
            Assert.IsFalse(_riding.IsMounted(unit));
        }

        [Test]
        public void MountAction_CanExecute_UsesMountRule()
        {
            var action = new MountAction(_riding);

            Assert.AreEqual(HorseRiding.NoneNear, action.CanExecute(Add(Open), null).ReasonKey);
        }

        // ── TC-HORSE-06 · Captura ─────────────────────────────────────────────────────────────

        [Test]
        public void Capture_RealistOnUnguardedLooseHorse_RemovesIt()
        {
            Horse horse = LooseSaddled(Open);
            Unit realist = Add(Open, UnitIds.Militia);
            var output = new List<DomainEvent>();

            Assert.AreEqual(1, _capture.Apply(realist, 3, TurnStep.PlayerPhase, output));

            Assert.IsFalse(_horses.TryGet(horse.Id, out _));
            Assert.AreEqual(1, output.Count);
            var changed = (HorsesChanged)output[0];
            Assert.AreEqual(Faction.Rebel, changed.Faction);
            Assert.AreEqual(HorseCaptureRule.Captured, changed.NoticeKey);
        }

        [Test]
        public void Capture_RebelWithinGuardRange_KeepsHorse()
        {
            Horse horse = LooseSaddled(Open);
            Add(NextToOpen);
            Unit realist = Add(Open, UnitIds.Militia);

            Assert.AreEqual(0, _capture.Apply(realist, 3, TurnStep.PlayerPhase, new List<DomainEvent>()));
            Assert.IsTrue(_horses.TryGet(horse.Id, out _));
        }

        [Test]
        public void Capture_RebelTwoTilesAway_DoesNotGuard()
        {
            LooseSaddled(Open);
            Add(TwoFromOpen);
            Unit realist = Add(Open, UnitIds.Militia);

            Assert.AreEqual(1, _capture.Apply(realist, 3, TurnStep.PlayerPhase, new List<DomainEvent>()));
        }

        [Test]
        public void Capture_HorseInStable_NeverCaptured()
        {
            _horses.AddInStable(Faction.Rebel, TintaStable, true);
            Unit realist = Add(TintaStable, UnitIds.Militia);

            Assert.AreEqual(0, _capture.Apply(realist, 3, TurnStep.PlayerPhase, new List<DomainEvent>()));
            Assert.AreEqual(1, _horses.CountInStable(TintaStable));
        }

        [Test]
        public void Capture_OwnFactionEntering_DoesNothing()
        {
            LooseSaddled(Open);

            Assert.AreEqual(0, _capture.Apply(Add(Open), 3, TurnStep.PlayerPhase, new List<DomainEvent>()));
        }

        [Test] // Q15: el marcador va en ámbar sin unidad propia a ≤ horseGuardRange
        public void IsAtRisk_LooseUnguarded_True_GuardedOrStored_False()
        {
            Horse loose = LooseSaddled(Open);
            Horse stored = _horses.AddInStable(Faction.Rebel, TintaStable, true);
            Assert.IsTrue(_capture.IsAtRisk(loose));
            Assert.IsFalse(_capture.IsAtRisk(stored));

            Add(NextToOpen);

            Assert.IsFalse(_capture.IsAtRisk(loose));
        }

        // ── TC-CMD-06 · Clic derecho sobre un caballo suelto (#34, Q14) ──────────────────────

        private void Walk(Unit unit, HexCoord to)
        {
            var executor = new CommandExecutor(_roster, new CommandValidator(_roster, Context().Planner));
            CommandResult result = executor.Execute(new MoveCommand(unit.Id, to), 1);
            Assert.IsTrue(result.IsValid, result.ReasonKey);
        }

        private DefaultActionResolver Resolver() =>
            new DefaultActionResolver(new ActionCatalog(new IUnitAction[] { new MoveAction(), new MountAction(_riding) }));

        private ActionContext Context()
        {
            var cost = new MovementCost(new[] { new TerrainRules(TerrainIds.Valle, false, false, U(1), false),
                new TerrainRules(TerrainIds.Ciudad, false, false, U(1), true) },
                new[] { new ReliefRules(Relief.Flat, true, true, MoveMode.Add, Fixed4.Zero, 0, false, false) },
                new[] { new CoverRules(CoverType.None, Fixed4.Zero) }, TestConfigBuilder.Roads(), TestConfigBuilder.Movement());
            var planner = new MovePlanner(_map.Grid, cost, _roster);
            return new ActionContext(_roster, _map.Grid, planner, null, _map);
        }

        [Test]
        public void RightClick_OwnSaddledLooseHorseNextToUnit_ResolvesMount()
        {
            LooseSaddled(NextToOpen);
            Unit unit = Add(Open);

            ActionResolution resolution = Resolver().Resolve(unit, NextToOpen, Context());

            Assert.AreEqual(UnitActionId.Mount, resolution.Action);
            Assert.IsInstanceOf<MountCommand>(resolution.Command);
        }

        [Test]
        public void RightClick_UnsaddledOrFarHorse_ResolvesMove()
        {
            Horse unsaddled = _horses.AddInStable(Faction.Rebel, TintaStable, false);
            _horses.MoveTo(unsaddled, HorseLocation.Loose, NextToOpen, null);
            LooseSaddled(TwoFromOpen);
            Unit unit = Add(Open);

            Assert.AreEqual(UnitActionId.Move, Resolver().Resolve(unit, NextToOpen, Context()).Action);
            Assert.AreEqual(UnitActionId.Move, Resolver().Resolve(unit, TwoFromOpen, Context()).Action);
        }

        [Test]
        public void MountCommand_Executed_MountsThatHorse_AndReportsEvents()
        {
            LooseSaddled(Open);
            Horse target = LooseSaddled(NextToOpen);
            Unit unit = Add(Open);
            var executor = new CommandExecutor(_roster, new CommandValidator(_roster, Context().Planner), _riding);

            CommandResult result = executor.Execute(new MountCommand(unit.Id, NextToOpen), 1);

            Assert.IsTrue(result.IsValid, result.ReasonKey);
            Assert.AreEqual(unit.Id, target.Rider);                     // el de la casilla elegida, no el de su casilla
            Assert.IsTrue(unit.HasOrders);
            Assert.IsTrue(result.Events[0] is UnitLoadoutChanged);
            Assert.IsTrue(result.Events[1] is HorsesChanged);
        }

        [Test]
        public void MountCommand_HorseGone_Rejected()
        {
            Unit unit = Add(Open);
            var executor = new CommandExecutor(_roster, new CommandValidator(_roster, Context().Planner), _riding);

            CommandResult result = executor.Execute(new MountCommand(unit.Id, NextToOpen), 1);

            Assert.AreEqual(HorseRiding.NoneNear, result.ReasonKey);
        }

        // ── TC-HORSE-07 y TC-HORSE-11 · Cría ──────────────────────────────────────────────────

        [Test]
        public void Breeding_PaysAtStart_AndBreedsUnsaddledAfterFourTurns()
        {
            RebelReserve.Restore(ResourceType.Food, U(10));
            var output = new List<DomainEvent>();

            _breeding.Run(1, output);                              // inicia el ciclo en los dos Establos: 2 × 3 Comida
            Assert.AreEqual(U(4), RebelReserve.Get(ResourceType.Food));
            for (int turn = 2; turn <= 4; turn++) _breeding.Run(turn, output);
            Assert.AreEqual(0, _horses.CountInStable(TintaStable));

            _breeding.Run(5, output);                              // 4 turnos después: nace en cada Establo

            Assert.AreEqual(1, _horses.CountInStable(TintaStable));
            Assert.IsFalse(_horses.Horses[0].Saddled);
            Assert.IsTrue(output.Exists(e => e is HorsesChanged h && h.NoticeKey == StableSystem.Bred));
        }

        [Test]
        public void Breeding_NoFood_DoesNotStart_AndWarnsOnce()
        {
            var output = new List<DomainEvent>();

            _breeding.Run(1, output);
            _breeding.Run(2, output);

            Assert.IsNull(_breeding.ProgressOf(TintaStable));
            int warnings = output.FindAll(e => e is HorsesChanged h && h.NoticeKey == StableSystem.NoFood).Count;
            Assert.AreEqual(2, warnings);                          // una vez por Establo, no una por turno
        }

        [Test]
        public void Breeding_StableWithSixStored_DoesNotStartNorPay()
        {
            for (int i = 0; i < 6; i++) _horses.AddInStable(Faction.Rebel, TintaStable, false);
            for (int i = 0; i < 6; i++) _horses.AddInStable(Faction.Rebel, SicuaniStable, false);
            RebelReserve.Restore(ResourceType.Food, U(10));

            _breeding.Run(1, new List<DomainEvent>());

            Assert.IsNull(_breeding.ProgressOf(TintaStable));
            Assert.AreEqual(U(10), RebelReserve.Get(ResourceType.Food));
        }

        [Test] // horse.stableFull [D] del Planificador (29-11): una vez por Establo, no una por turno
        public void Breeding_StableFull_WarnsOnce()
        {
            for (int i = 0; i < 6; i++) _horses.AddInStable(Faction.Rebel, TintaStable, false);
            for (int i = 0; i < 6; i++) _horses.AddInStable(Faction.Rebel, SicuaniStable, false);
            var output = new List<DomainEvent>();

            _breeding.Run(1, output);
            _breeding.Run(2, output);

            int warnings = output.FindAll(e => e is HorsesChanged h && h.NoticeKey == StableSystem.StableFull).Count;
            Assert.AreEqual(2, warnings);
        }

        [Test]
        public void Breeding_SixHorsesOutsideStable_StillBreeds()
        {
            for (int i = 0; i < 6; i++)
            {
                Horse horse = _horses.AddInStable(Faction.Rebel, TintaStable, true);
                _horses.MoveTo(horse, HorseLocation.Loose, Open, null);
            }
            RebelReserve.Restore(ResourceType.Food, U(10));

            _breeding.Run(1, new List<DomainEvent>());

            Assert.AreEqual(0, _breeding.ProgressOf(TintaStable));
        }

        // ── TC-HORSE-08 · Un solo lugar (I17) ─────────────────────────────────────────────────

        [Test]
        public void AfterEveryOperation_EachHorseInExactlyOnePlace()
        {
            HorseSetup.PlaceInitial(_horses, _stables, Faction.Rebel, Settings());
            RebelDepot.Add(Saddle, 1);
            Unit rider = Add(NearStable);
            AssertOnePlaceEach();

            Assert.IsTrue(_riding.TrySaddle(Faction.Rebel, TintaStable, RebelDepot, out _).IsValid);
            AssertOnePlaceEach();
            Assert.IsTrue(_riding.TryMount(rider).IsValid);
            AssertOnePlaceEach();
            rider.ResetTurnState();
            Assert.IsTrue(_riding.TryDismount(rider, out _).IsValid);
            AssertOnePlaceEach();
            _horses.MoveTo(_horses.Horses[0], HorseLocation.Led, null, rider.Id);
            AssertOnePlaceEach();
        }

        [Test]
        public void MoveTo_RiderAlreadyOnAnotherHorse_Throws()
        {
            Horse first = LooseSaddled(Open);
            Horse second = LooseSaddled(NextToOpen);
            Unit unit = Add(Open);
            _horses.MoveTo(first, HorseLocation.Mounted, null, unit.Id);

            Assert.Throws<System.InvalidOperationException>(() => _horses.MoveTo(second, HorseLocation.Mounted, null, unit.Id));
            Assert.AreEqual(HorseLocation.Loose, second.Location);
        }

        // ── TC-HORSE-09 · Paso 1e ─────────────────────────────────────────────────────────────

        [Test]
        public void Rations_MountedUnit_ConsumesSameAsOnFoot()
        {
            var supply = new SupplyRules(_map, UnitTestCatalog.Build(), new SimulatedWorkAuras(), LogisticsSettings());
            var rations = new RationSystem(_roster, _stockpiles, supply);
            LooseSaddled(Open);
            Unit rider = Add(Open);
            Unit walker = Add(TwoFromOpen);
            CommandSupply.ResupplyFromCommand(rider, U(2), U(8));
            CommandSupply.ResupplyFromCommand(walker, U(2), U(8));
            Assert.IsTrue(_riding.TryMount(rider).IsValid);

            rations.Run(2, new List<DomainEvent>());

            Assert.AreEqual(walker.Rations, rider.Rations);
            Assert.AreEqual(U(1), rider.Rations);                     // 2 − 1 Desplegado (03 §7.1)
        }
    }
}
