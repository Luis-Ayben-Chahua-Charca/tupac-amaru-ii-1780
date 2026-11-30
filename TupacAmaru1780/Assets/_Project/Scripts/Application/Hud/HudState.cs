using System;
using TupacAmaru.Core.Events;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Horses;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Core.Hud
{
    /// <summary>
    /// El estado que dibuja el HUD (US-11; 13_Wireframes §3, §4 y §7; 11_TDD §6.23): el turno <c>n/total</c>, su fase, el próximo hito y la
    /// unidad seleccionada. Se actualiza <b>solo con eventos</b> (<see cref="TurnStarted"/>, el cambio de selección, <see cref="UnitMoved"/>
    /// <see cref="VisibilityChanged"/> y <see cref="ResourcesChanged"/> del bando del jugador) y avisa con <see cref="Changed"/>; la vista no calcula nada por fotograma. Es estado de la
    /// interfaz, no de <c>GameState</c>. Una unidad enemiga que el jugador no ve no se expone. C# puro.
    /// </summary>
    public sealed class HudState : IDisposable
    {
        private readonly Calendar _calendar;
        private readonly UnitRoster _roster;
        private readonly SelectionState _selection;
        private readonly Faction _playerSide;
        private readonly IVisibilityQuery _visibility;
        private readonly FactionStockpiles _stockpiles;
        private readonly SupplyRules _supply;
        private readonly HorseRiding _riding;
        private readonly IDisposable[] _subscriptions;

        public HudState(
            Calendar calendar, UnitRoster roster, SelectionState selection, EventBus bus, Faction playerSide,
            IVisibilityQuery visibility = null, FactionStockpiles stockpiles = null, SupplyRules supply = null, HorseRiding riding = null)
        {
            _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            if (bus == null) throw new ArgumentNullException(nameof(bus));
            _playerSide = playerSide;
            _visibility = visibility ?? VisibilityQueries.AllVisible;
            _stockpiles = stockpiles;
            _supply = supply;
            _riding = riding;

            SetTurn(0);
            Selected = Describe();

            _selection.Changed += OnSelectionChanged;
            _subscriptions = new[]
            {
                bus.Subscribe<TurnStarted>(OnTurnStarted),
                bus.Subscribe<UnitMoved>(OnUnitMoved),
                bus.Subscribe<UnitLoadoutChanged>(OnUnitLoadoutChanged),
                bus.Subscribe<VisibilityChanged>(OnVisibilityChanged),
                bus.Subscribe<ResourcesChanged>(OnResourcesChanged),
                bus.Subscribe<UnitSupplyChanged>(OnUnitSupplyChanged),
                bus.Subscribe<UnitRetired>(OnUnitRetired),
                bus.Subscribe<HorsesChanged>(OnHorsesChanged)
            };
        }

        /// <summary>Algo del HUD cambió: la vista vuelve a leer el estado.</summary>
        public event Action Changed;

        /// <summary>Turno en curso; 0 hasta que empieza el primero.</summary>
        public int Turn { get; private set; }

        /// <summary>Último turno de la partida (el «60» de «Turno n / 60»).</summary>
        public int TotalTurns => _calendar.EndTurn;

        /// <summary>Fase del turno en curso (1 a 3), con el contrato de <see cref="Calendar.PhaseOf"/>.</summary>
        public int Phase { get; private set; }

        /// <summary>Queda algún hito por delante.</summary>
        public bool HasNextMilestone { get; private set; }

        /// <summary>Turno del próximo hito; solo vale si <see cref="HasNextMilestone"/>.</summary>
        public int NextMilestoneTurn { get; private set; }

        /// <summary>Turnos que faltan para el próximo hito; solo vale si <see cref="HasNextMilestone"/>.</summary>
        public int TurnsToNextMilestone => NextMilestoneTurn - Turn;

        /// <summary>Hay una reserva que mostrar (Z1). Sin economía las cifras del HUD son «—» (decisión 31-10).</summary>
        public bool HasResources => _stockpiles != null;

        /// <summary>Cantidad que tiene el bando del jugador de un recurso; solo vale si <see cref="HasResources"/>.</summary>
        public Fixed4 Resource(ResourceType type)
        {
            if (_stockpiles == null) throw new InvalidOperationException("El HUD no tiene una reserva que leer.");
            return _stockpiles.Get(_playerSide).Resources.Get(type);
        }

        /// <summary>La unidad seleccionada; <c>null</c> si no hay ninguna o si es un enemigo que el jugador no ve.</summary>
        public SelectedUnitInfo Selected { get; private set; }

        public void Dispose()
        {
            _selection.Changed -= OnSelectionChanged;
            foreach (IDisposable subscription in _subscriptions) subscription.Dispose();
        }

        private void OnTurnStarted(TurnStarted started)
        {
            SetTurn(started.Turn);
            Selected = Describe();
            Changed?.Invoke();
        }

        private void OnSelectionChanged(UnitId? id) => Refresh();

        private void OnUnitMoved(UnitMoved moved)
        {
            if (_selection.Selected == moved.Unit) Refresh();
        }

        private void OnUnitLoadoutChanged(UnitLoadoutChanged changed)
        {
            if (_selection.Selected == changed.Unit) Refresh();
        }

        private void OnVisibilityChanged(VisibilityChanged changed) => Refresh();

        // Ración, abandono o estado de la unidad seleccionada (#30).
        private void OnUnitSupplyChanged(UnitSupplyChanged changed)
        {
            if (_selection.Selected == changed.Unit) Refresh();
        }

        // Montó o desmontó un caballo (#34): el estado «A caballo» puede cambiar.
        private void OnHorsesChanged(HorsesChanged changed)
        {
            if (_selection.Selected.HasValue) Refresh();
        }

        // La unidad seleccionada se retiró: Z4 vuelve al aviso de «sin selección» (Describe ya no la encuentra).
        private void OnUnitRetired(UnitRetired retired)
        {
            if (_selection.Selected == retired.Unit) Refresh();
        }

        // Solo importa la reserva del bando del jugador; la del otro bando no cambia nada en Z1.
        private void OnResourcesChanged(ResourcesChanged changed)
        {
            if (changed.Faction == _playerSide) Changed?.Invoke();
        }

        private void Refresh()
        {
            Selected = Describe();
            Changed?.Invoke();
        }

        private void SetTurn(int turn)
        {
            Turn = turn;
            Phase = _calendar.PhaseOf(turn);
            HasNextMilestone = _calendar.TryGetNextMilestone(turn, out _, out int milestoneTurn);
            NextMilestoneTurn = HasNextMilestone ? milestoneTurn : 0;
        }

        private SelectedUnitInfo Describe()
        {
            if (!_selection.Selected.HasValue || !_roster.TryGet(_selection.Selected.Value, out Unit unit)) return null;

            bool isOwn = unit.Side == _playerSide;
            if (!isOwn && !_visibility.IsVisibleTo(_playerSide, unit.Position)) return null;

            UnitStats stats = unit.Stats;
            return new SelectedUnitInfo(
                unit.Id, unit.DefinitionId, unit.Side, isOwn, unit.Hp, stats.Hp, stats.Attack, stats.Defense, stats.Movement, stats.Range,
                isOwn ? unit.MovementLeft : (Fixed4?)null, isOwn ? stats.Vision : (int?)null,
                isOwn ? unit.Loadout.EquipmentId : null, isOwn ? unit.Loadout.MountId : null, isOwn ? unit.Loadout.ProfessionId : null,
                isOwn ? DescribeSupply(unit) : null);
        }

        // Solo de una unidad propia que consume raciones (13 §4: la enemiga, sin ración, abandono ni estados internos).
        private SupplyInfo DescribeSupply(Unit unit)
        {
            if (_supply == null || !_supply.Consumes(unit)) return null;
            LogisticsSettings settings = _supply.Settings;
            return new SupplyInfo(
                unit.Rations, settings.RationCapacity, settings.DeployedConsumption, unit.Abandonment, settings.DesertionLimit,
                _supply.StateOf(unit), unit.IsForaging, unit.IsBusy, _riding != null && _riding.IsMounted(unit));
        }
    }
}
