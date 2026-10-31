using System;
using TupacAmaru.Core.Events;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Core.Hud
{
    /// <summary>
    /// El estado que dibuja el HUD (US-11; 13_Wireframes §3, §4 y §7; 11_TDD §6.23): el turno <c>n/total</c>, su fase, el próximo hito y la
    /// unidad seleccionada. Se actualiza <b>solo con eventos</b> (<see cref="TurnStarted"/>, el cambio de selección, <see cref="UnitMoved"/>
    /// y <see cref="VisibilityChanged"/>) y avisa con <see cref="Changed"/>; la vista no calcula nada por fotograma. Es estado de la
    /// interfaz, no de <c>GameState</c>. Una unidad enemiga que el jugador no ve no se expone. C# puro.
    /// </summary>
    public sealed class HudState : IDisposable
    {
        private readonly Calendar _calendar;
        private readonly UnitRoster _roster;
        private readonly SelectionState _selection;
        private readonly Faction _playerSide;
        private readonly IVisibilityQuery _visibility;
        private readonly IDisposable[] _subscriptions;

        public HudState(
            Calendar calendar, UnitRoster roster, SelectionState selection, EventBus bus, Faction playerSide,
            IVisibilityQuery visibility = null)
        {
            _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            if (bus == null) throw new ArgumentNullException(nameof(bus));
            _playerSide = playerSide;
            _visibility = visibility ?? VisibilityQueries.AllVisible;

            SetTurn(0);
            Selected = Describe();

            _selection.Changed += OnSelectionChanged;
            _subscriptions = new[]
            {
                bus.Subscribe<TurnStarted>(OnTurnStarted),
                bus.Subscribe<UnitMoved>(OnUnitMoved),
                bus.Subscribe<VisibilityChanged>(OnVisibilityChanged)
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

        private void OnVisibilityChanged(VisibilityChanged changed) => Refresh();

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
                isOwn ? unit.MovementLeft : (Fixed4?)null, isOwn ? stats.Vision : (int?)null);
        }
    }
}
