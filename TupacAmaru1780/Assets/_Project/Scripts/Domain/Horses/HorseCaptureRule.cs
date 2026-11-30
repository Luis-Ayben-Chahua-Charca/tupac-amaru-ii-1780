using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Horses
{
    /// <summary>
    /// Captura de caballos (03 §7.6; 11 §6.9; TC-HORSE-06; decisiones del humano, 29-11). Cuando una unidad termina de moverse en una
    /// casilla con caballos sueltos de otro bando, y ninguna unidad de ese bando está a ≤ <c>horseGuardRange</c>, los caballos salen del
    /// mapa. Un caballo guardado en el Establo nunca se captura (no está suelto). Se aplica tras cada movimiento (Q8).
    /// </summary>
    public sealed class HorseCaptureRule
    {
        public const string Captured = "horse.captured";
        private const string Cause = "Captura de caballos";

        private readonly HorseRegistry _horses;
        private readonly UnitRoster _roster;
        private readonly HorseSettings _settings;
        private readonly List<Horse> _taken = new List<Horse>();

        public HorseCaptureRule(HorseRegistry horses, UnitRoster roster, HorseSettings settings)
        {
            _horses = horses ?? throw new ArgumentNullException(nameof(horses));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>La unidad terminó de moverse en su casilla: captura lo que corresponda y lo informa. Devuelve cuántos capturó.</summary>
        public int Apply(Unit mover, int turn, TurnStep step, List<DomainEvent> output)
        {
            if (mover == null) throw new ArgumentNullException(nameof(mover));
            if (output == null) throw new ArgumentNullException(nameof(output));

            _taken.Clear();
            foreach (Horse horse in _horses.LooseAt(mover.Position))
                if (horse.Side != mover.Side && !IsGuarded(horse.Side, mover.Position)) _taken.Add(horse);

            foreach (Horse horse in _taken)
            {
                _horses.Remove(horse);
                output.Add(new HorsesChanged(turn, step, Cause, horse.Side, Captured));
            }
            return _taken.Count;
        }

        /// <summary>
        /// Riesgo de captura (07 §6.3.3, 13 §256; #34, Q15): suelto y sin ninguna unidad de su bando a ≤ <c>horseGuardRange</c>. El marcador
        /// del mapa lo dibuja en ámbar. Un caballo guardado, montado o en reata no corre riesgo.
        /// </summary>
        public bool IsAtRisk(Horse horse)
        {
            if (horse == null) throw new ArgumentNullException(nameof(horse));
            return horse.Location == HorseLocation.Loose && horse.Tile.HasValue && !IsGuarded(horse.Side, horse.Tile.Value);
        }

        private bool IsGuarded(Faction owner, HexCoord at)
        {
            foreach (Unit unit in _roster.Units)
                if (unit.Side == owner && unit.Position.DistanceTo(at) <= _settings.GuardRange) return true;
            return false;
        }
    }
}
