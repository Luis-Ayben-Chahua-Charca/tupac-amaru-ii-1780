using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Horses
{
    /// <summary>
    /// Todos los caballos de la partida (#34), en el orden de su id. Cada caballo está en exactamente un lugar (I17, TC-HORSE-08): el lugar
    /// se fija solo con <see cref="MoveTo"/>, que limpia los datos del lugar anterior, y una unidad monta como máximo un caballo.
    /// </summary>
    public sealed class HorseRegistry
    {
        private readonly List<Horse> _horses = new List<Horse>();
        private readonly Dictionary<HorseId, Horse> _byId = new Dictionary<HorseId, Horse>();
        private int _lastId;

        public IReadOnlyList<Horse> Horses => _horses;

        public int Count => _horses.Count;

        public bool TryGet(HorseId id, out Horse horse) => _byId.TryGetValue(id, out horse);

        /// <summary>Agrega un caballo guardado en el Establo de <paramref name="stable"/>.</summary>
        public Horse AddInStable(Faction side, HexCoord stable, bool saddled)
        {
            var horse = new Horse(new HorseId(++_lastId), side, saddled);
            _horses.Add(horse);
            _byId.Add(horse.Id, horse);
            MoveTo(horse, HorseLocation.InStable, stable, null);
            return horse;
        }

        /// <summary>
        /// Única forma de cambiar el lugar de un caballo (I17). <see cref="HorseLocation.InStable"/> y <see cref="HorseLocation.Loose"/> piden
        /// la casilla; <see cref="HorseLocation.Mounted"/> y <see cref="HorseLocation.Led"/>, la unidad. Falla si la unidad ya monta otro.
        /// </summary>
        public void MoveTo(Horse horse, HorseLocation location, HexCoord? tile, UnitId? unit)
        {
            if (horse == null) throw new ArgumentNullException(nameof(horse));
            if (!_byId.ContainsKey(horse.Id)) throw new ArgumentException($"El caballo {horse.Id} no está en el registro.", nameof(horse));
            bool needsTile = location == HorseLocation.InStable || location == HorseLocation.Loose;
            if (needsTile && !tile.HasValue) throw new ArgumentException($"El lugar {location} necesita una casilla.", nameof(tile));
            if (!needsTile && !unit.HasValue) throw new ArgumentException($"El lugar {location} necesita una unidad.", nameof(unit));
            if (location == HorseLocation.Mounted && TryGetMountedBy(unit.Value, out Horse other) && other != horse)
                throw new InvalidOperationException($"La unidad {unit.Value} ya monta el caballo {other.Id}.");

            horse.Location = location;
            horse.Tile = needsTile ? tile : null;
            horse.Rider = location == HorseLocation.Mounted ? unit : null;
            horse.LeaderArriero = location == HorseLocation.Led ? unit : null;
        }

        /// <summary>Saca al caballo de la partida (captura: sale del mapa, decisión del humano, 29-11).</summary>
        public void Remove(Horse horse)
        {
            if (horse == null) throw new ArgumentNullException(nameof(horse));
            if (_byId.Remove(horse.Id)) _horses.Remove(horse);
        }

        /// <summary>El caballo que monta la unidad.</summary>
        public bool TryGetMountedBy(UnitId unit, out Horse horse)
        {
            foreach (Horse candidate in _horses)
            {
                if (candidate.Location != HorseLocation.Mounted || candidate.Rider != unit) continue;
                horse = candidate;
                return true;
            }
            horse = null;
            return false;
        }

        /// <summary>Caballos sueltos en la casilla, por id.</summary>
        public IEnumerable<Horse> LooseAt(HexCoord tile)
        {
            foreach (Horse horse in _horses)
                if (horse.Location == HorseLocation.Loose && horse.Tile == tile) yield return horse;
        }

        /// <summary>Caballos guardados en el Establo de esa casilla.</summary>
        public int CountInStable(HexCoord stable)
        {
            int count = 0;
            foreach (Horse horse in _horses)
                if (horse.Location == HorseLocation.InStable && horse.Tile == stable) count++;
            return count;
        }
    }
}
