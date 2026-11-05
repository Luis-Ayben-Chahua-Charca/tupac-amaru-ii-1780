using System;
using System.Collections.Generic;
using TupacAmaru.Core.Events;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Core.Turns
{
    /// <summary>
    /// Ejecuta el <see cref="TurnPipeline"/> paso a paso y publica cada <see cref="DomainEvent"/> en el <see cref="EventBus"/>
    /// apenas termina cada paso (11_TDD §3.3 y §6.1): el Dominio no publica, Core sí. Es la puerta de «Terminar turno» (botón y
    /// <c>Espacio</c>) y de la IA. <see cref="StartGame"/> deja la partida en la fase del jugador del turno 1; <see cref="EndTurn"/>
    /// corre los pasos 3, 4 y 5 y, si la partida no terminó, el inicio del turno siguiente (1a–1h) hasta su fase del jugador.
    /// Al terminar <c>EndTurn</c> publica <see cref="CalendarEnded"/> y la partida queda terminada. C# puro (sin UnityEngine).
    /// </summary>
    public sealed class TurnRunner
    {
        private readonly TurnPipeline _pipeline;
        private readonly UnitRoster _roster;
        private readonly EventBus _bus;

        public TurnRunner(TurnPipeline pipeline, UnitRoster roster, EventBus bus)
        {
            _pipeline = pipeline ?? throw new ArgumentNullException(nameof(pipeline));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
        }

        /// <summary>Turno en curso (lo que recibe <c>CommandRunner.Run</c>).</summary>
        public int Turn => _pipeline.Turn;

        /// <summary>La partida terminó: se acabó el calendario.</summary>
        public bool IsFinished => _pipeline.IsFinished;

        /// <summary>El jugador puede terminar el turno: está en su fase y la partida sigue. El botón se deshabilita si es falso.</summary>
        public bool CanEndTurn => _pipeline.IsPlayerPhase;

        /// <summary>Empieza la partida: el hito T0, el inicio del turno 1 y la fase del jugador.</summary>
        public void StartGame()
        {
            Publish(_pipeline.StartGame());
            BeginPlayerTurn();
        }

        /// <summary>El jugador termina su turno: pasos 3, 4 y 5 y, si no terminó el calendario, el turno siguiente hasta su fase del jugador.</summary>
        public void EndTurn()
        {
            if (!CanEndTurn)
                throw new InvalidOperationException("Solo se puede terminar el turno durante la fase del jugador.");

            Publish(_pipeline.EndPlayerTurn());
            Publish(_pipeline.RunRealistPhase());
            Publish(_pipeline.CheckEnding());
            if (!_pipeline.IsFinished) BeginPlayerTurn();
        }

        /// <summary>Cuántas unidades del bando aún no tienen órdenes este turno: el aviso de «Terminar turno» (TC-TURN-03; se puede confirmar igual).</summary>
        public int UnitsWithoutOrders(Faction side) => UnitCycle.CountWithoutOrders(_roster.Units, side);

        private void BeginPlayerTurn()
        {
            Publish(_pipeline.BeginTurn());
            Publish(_pipeline.EnterPlayerPhase());
        }

        private void Publish(IReadOnlyList<DomainEvent> events)
        {
            for (int i = 0; i < events.Count; i++) _bus.Publish(events[i]);
        }
    }
}
