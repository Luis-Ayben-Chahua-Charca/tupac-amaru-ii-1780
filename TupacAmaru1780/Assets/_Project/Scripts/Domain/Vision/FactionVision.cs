using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Vision
{
    /// <summary>
    /// La niebla de los dos bandos (11_TDD §5.7): un <see cref="VisibilityMap"/> por bando y lo que ve cada unidad. Recalcula
    /// solo la unidad que cambió, <b>paso a paso</b>: al mover, cada casilla de la ruta deja explorado lo que vio desde ella y la
    /// visión final es la de la última casilla (TC-FOG-02 y TC-FOG-05). Implementa <see cref="IVisibilityQuery"/> para que el
    /// movimiento trate como obstáculo solo a los enemigos que el bando ve. Cada método devuelve las casillas del bando cuyo estado
    /// cambió de verdad al terminar (no los vaivenes intermedios). Las unidades hay que registrarlas con <see cref="AddUnit"/>.
    /// No es seguro entre hilos.
    /// </summary>
    public sealed class FactionVision : IVisibilityQuery
    {
        private sealed class Tracked
        {
            public Faction Side;
            public readonly List<HexCoord> Visible = new List<HexCoord>();
        }

        private readonly VisionCalculator _calculator;
        private readonly UnitRoster _roster;
        private readonly Dictionary<Faction, VisibilityMap> _maps = new Dictionary<Faction, VisibilityMap>();
        private readonly Dictionary<UnitId, Tracked> _tracked = new Dictionary<UnitId, Tracked>();

        // Reutilizadas en cada operación: la visión no asigna por consulta.
        private readonly List<HexCoord> _newSet = new List<HexCoord>();
        private readonly List<HexCoord> _scratch = new List<HexCoord>();
        private readonly Dictionary<HexCoord, VisibilityState> _startState = new Dictionary<HexCoord, VisibilityState>();
        private readonly List<HexCoord> _touched = new List<HexCoord>();
        private readonly List<UnitId> _stale = new List<UnitId>();

        public FactionVision(MapGrid grid, VisionRules rules, UnitRoster roster)
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));
            _calculator = new VisionCalculator(grid, rules ?? throw new ArgumentNullException(nameof(rules)));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            foreach (Faction side in (Faction[])Enum.GetValues(typeof(Faction)))
                _maps.Add(side, new VisibilityMap(grid));
        }

        /// <summary>La niebla del bando.</summary>
        public VisibilityMap MapOf(Faction side) => _maps[side];

        /// <summary>Verdadero si el bando ve ahora la casilla (estado <c>Visible</c>).</summary>
        public bool IsVisibleTo(Faction observer, HexCoord coord) => _maps[observer].IsVisible(coord);

        /// <summary>Empieza a seguir a la unidad y revela lo que ve desde su casilla.</summary>
        public void AddUnit(Unit unit, List<HexCoord> changed)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (_tracked.ContainsKey(unit.Id))
                throw new InvalidOperationException($"La unidad {unit.Id} ya está registrada en la visión.");

            var tracked = new Tracked { Side = unit.Side };
            _tracked.Add(unit.Id, tracked);
            BeginChange(changed);
            Relocate(tracked, unit.Stats.Vision, unit.Position);
            EndChange(unit.Side, changed);
        }

        /// <summary>Deja de seguir a la unidad (se retiró): lo que veía pasa a explorado. Devuelve su bando.</summary>
        public Faction RemoveUnit(UnitId id, List<HexCoord> changed)
        {
            if (!_tracked.TryGetValue(id, out Tracked tracked))
                throw new InvalidOperationException($"La unidad {id} no está registrada en la visión.");

            BeginChange(changed);
            Snapshot(tracked.Side, tracked.Visible);
            _maps[tracked.Side].RemoveObserver(tracked.Visible, _scratch);
            _tracked.Remove(id);
            EndChange(tracked.Side, changed);
            return tracked.Side;
        }

        /// <summary>
        /// La unidad recorrió <paramref name="path"/> (del origen al destino, la ruta de <c>UnitMoved</c>): recalcula la visión en
        /// cada casilla nueva de la ruta. Una ruta de una sola casilla recalcula desde ella.
        /// </summary>
        public void MoveUnit(Unit unit, IReadOnlyList<HexCoord> path, List<HexCoord> changed)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (path == null || path.Count == 0) throw new ArgumentException("La ruta no puede estar vacía.", nameof(path));
            if (!_tracked.TryGetValue(unit.Id, out Tracked tracked))
                throw new InvalidOperationException($"La unidad {unit.Id} no está registrada en la visión.");

            int vision = unit.Stats.Vision;
            BeginChange(changed);
            if (path.Count == 1)
            {
                Relocate(tracked, vision, path[0]);
            }
            else
            {
                for (int i = 1; i < path.Count; i++) Relocate(tracked, vision, path[i]);
            }
            EndChange(tracked.Side, changed);
        }

        /// <summary>Rehace la visión de todas las unidades del bando desde sus casillas actuales (inicio del turno, paso 1h).</summary>
        public void Recalculate(Faction side, List<HexCoord> changed)
        {
            BeginChange(changed);

            _stale.Clear();
            foreach (KeyValuePair<UnitId, Tracked> pair in _tracked)
            {
                if (pair.Value.Side != side) continue;
                Snapshot(side, pair.Value.Visible);
                _maps[side].RemoveObserver(pair.Value.Visible, _scratch);
                pair.Value.Visible.Clear();
                _stale.Add(pair.Key);
            }
            foreach (UnitId id in _stale) _tracked.Remove(id);

            foreach (Unit unit in _roster.Units)
            {
                if (unit.Side != side) continue;
                var tracked = new Tracked { Side = side };
                _tracked.Add(unit.Id, tracked);
                Relocate(tracked, unit.Stats.Vision, unit.Position);
            }
            EndChange(side, changed);
        }

        // Mueve lo que ve la unidad a la casilla dada, anotando el estado inicial de cada casilla tocada.
        private void Relocate(Tracked tracked, int baseVision, HexCoord position)
        {
            VisibilityMap map = _maps[tracked.Side];
            _calculator.Collect(position, baseVision, _newSet);

            Snapshot(tracked.Side, tracked.Visible);
            Snapshot(tracked.Side, _newSet);
            map.RemoveObserver(tracked.Visible, _scratch);
            map.AddObserver(_newSet, _scratch);

            tracked.Visible.Clear();
            tracked.Visible.AddRange(_newSet);
        }

        private void BeginChange(List<HexCoord> changed)
        {
            if (changed == null) throw new ArgumentNullException(nameof(changed));
            changed.Clear();
            _startState.Clear();
            _touched.Clear();
        }

        private void Snapshot(Faction side, List<HexCoord> tiles)
        {
            VisibilityMap map = _maps[side];
            for (int i = 0; i < tiles.Count; i++)
            {
                if (_startState.ContainsKey(tiles[i])) continue;
                _startState.Add(tiles[i], map.StateOf(tiles[i]));
                _touched.Add(tiles[i]);
            }
        }

        // Solo las casillas cuyo estado final difiere del inicial, en el orden en que se tocaron (determinista).
        private void EndChange(Faction side, List<HexCoord> changed)
        {
            VisibilityMap map = _maps[side];
            for (int i = 0; i < _touched.Count; i++)
                if (map.StateOf(_touched[i]) != _startState[_touched[i]]) changed.Add(_touched[i]);
        }
    }
}
