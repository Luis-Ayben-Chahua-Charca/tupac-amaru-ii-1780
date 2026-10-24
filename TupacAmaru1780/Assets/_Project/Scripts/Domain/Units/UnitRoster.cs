using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Units
{
    /// <summary>
    /// Las unidades de la partida y su índice por casilla. Hace cumplir I23: una casilla tiene como máximo una unidad
    /// (los caballos sueltos y los animales no son unidades y no cuentan). Mantiene el orden de creación, que es el
    /// orden de <c>Tab</c>. No sabe si la casilla existe en el mapa: eso lo comprueba quien llama. Ver 11_TDD §6.3 y §9.
    /// </summary>
    public sealed class UnitRoster
    {
        /// <summary>I23: la casilla ya tiene una unidad.</summary>
        public const string Occupied = "roster.occupied";

        private readonly UnitCatalog _catalog;
        private readonly List<Unit> _units = new List<Unit>();
        private readonly Dictionary<UnitId, Unit> _byId = new Dictionary<UnitId, Unit>();
        private readonly Dictionary<HexCoord, Unit> _byPosition = new Dictionary<HexCoord, Unit>();
        private int _lastId;

        public UnitRoster(UnitCatalog catalog)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        }

        /// <summary>Las unidades en orden de creación.</summary>
        public IReadOnlyList<Unit> Units => _units;

        public int Count => _units.Count;

        /// <summary>
        /// Crea una unidad con la composición dada (la de su definición si es <c>null</c>). Falla sin crear nada si la
        /// casilla está ocupada o la composición no es coherente. Una definición inexistente es un error de datos y lanza.
        /// </summary>
        public ValidationResult TryAdd(string definitionId, HexCoord position, out Unit unit, UnitLoadout? loadout = null)
        {
            UnitRules rules = _catalog.GetUnit(definitionId);
            UnitLoadout composition = loadout ?? UnitLoadout.FromDefaults(rules);
            unit = null;

            if (_byPosition.ContainsKey(position)) return ValidationResult.Fail(Occupied);
            ValidationResult valid = LoadoutValidator.Validate(rules, composition, _catalog);
            if (!valid.IsValid) return valid;

            unit = new Unit(new UnitId(++_lastId), rules, position, composition, _catalog);
            _units.Add(unit);
            _byId.Add(unit.Id, unit);
            _byPosition.Add(position, unit);
            return ValidationResult.Ok;
        }

        public bool TryGetAt(HexCoord position, out Unit unit) => _byPosition.TryGetValue(position, out unit);

        public bool TryGet(UnitId id, out Unit unit) => _byId.TryGetValue(id, out unit);

        /// <summary>Cambia la casilla de la unidad si está libre (I23); si no, la unidad se queda donde estaba.</summary>
        public ValidationResult TryMove(UnitId id, HexCoord destination)
        {
            Unit unit = Require(id);
            if (unit.Position == destination) return ValidationResult.Ok;
            if (_byPosition.ContainsKey(destination)) return ValidationResult.Fail(Occupied);

            _byPosition.Remove(unit.Position);
            unit.Position = destination;
            _byPosition.Add(destination, unit);
            return ValidationResult.Ok;
        }

        /// <summary>Saca la unidad de la partida (se retira) y libera su casilla.</summary>
        public void Remove(UnitId id)
        {
            Unit unit = Require(id);
            _units.Remove(unit);
            _byId.Remove(id);
            _byPosition.Remove(unit.Position);
        }

        private Unit Require(UnitId id)
        {
            if (!_byId.TryGetValue(id, out Unit unit))
                throw new ArgumentException($"No existe la unidad {id}.", nameof(id));
            return unit;
        }
    }
}
