using System;
using System.Collections.Generic;
using TupacAmaru.Core.Events;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Core.Vision
{
    /// <summary>
    /// Mantiene la niebla al día y la anuncia (11_TDD §5.7): al empezar registra a todas las unidades, y cada vez que el
    /// Dominio publica <see cref="UnitMoved"/> recalcula la visión de esa unidad por su ruta y publica
    /// <see cref="VisibilityChanged"/> para su bando, solo si cambió algo. La Presentación solo escucha. C# puro (sin UnityEngine).
    /// Hay que liberarlo (<see cref="Dispose"/>) para dar de baja la suscripción.
    /// </summary>
    public sealed class VisionSystem : IDisposable
    {
        private const string StartCause = "Empezó la partida y cada unidad vio lo que tenía a su alrededor";
        private const string MoveCause = "Una unidad se movió y cambió lo que ve su bando";
        private const string TurnCause = "Empezó el turno y se rehízo la visión del bando";

        private readonly FactionVision _vision;
        private readonly UnitRoster _roster;
        private readonly EventBus _bus;
        private readonly List<HexCoord> _changed = new List<HexCoord>();
        private IDisposable _subscription;

        public VisionSystem(FactionVision vision, UnitRoster roster, EventBus bus)
        {
            _vision = vision ?? throw new ArgumentNullException(nameof(vision));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
        }

        /// <summary>La visión que consulta el movimiento y la vista.</summary>
        public FactionVision Vision => _vision;

        /// <summary>Registra a las unidades que ya existen, publica la niebla inicial y empieza a escuchar los movimientos.</summary>
        public void Start(int turn)
        {
            if (_subscription != null) throw new InvalidOperationException("El sistema de visión ya empezó.");

            foreach (Unit unit in _roster.Units)
            {
                _vision.AddUnit(unit, _changed);
                Publish(turn, StartCause, unit.Side);
            }
            _subscription = _bus.Subscribe<UnitMoved>(OnUnitMoved);
        }

        /// <summary>Rehace la visión de un bando desde las casillas actuales (paso 1h del turno, US-08) y la anuncia.</summary>
        public void Recalculate(Faction side, int turn)
        {
            VisibilityChanged changed = Rebuild(side, turn);
            if (changed != null) _bus.Publish(changed);
        }

        /// <summary>
        /// Igual que <see cref="Recalculate"/>, pero devuelve el hecho en vez de publicarlo (<c>null</c> si nada cambió). Lo usa el paso 1h
        /// (<c>VisionRefreshHandler</c>), cuyos hechos publica <c>TurnRunner</c> en orden, junto con los del resto del paso.
        /// </summary>
        public VisibilityChanged Rebuild(Faction side, int turn)
        {
            _vision.Recalculate(side, _changed);
            return _changed.Count == 0 ? null : new VisibilityChanged(turn, TurnCause, side, _changed.ToArray());
        }

        public void Dispose()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void OnUnitMoved(UnitMoved moved)
        {
            if (!_roster.TryGet(moved.Unit, out Unit unit)) return;

            _vision.MoveUnit(unit, moved.Path, _changed);
            Publish(moved.Turn, MoveCause, unit.Side);
        }

        private void Publish(int turn, string cause, Faction side)
        {
            if (_changed.Count == 0) return;
            _bus.Publish(new VisibilityChanged(turn, cause, side, _changed.ToArray()));
        }
    }
}
