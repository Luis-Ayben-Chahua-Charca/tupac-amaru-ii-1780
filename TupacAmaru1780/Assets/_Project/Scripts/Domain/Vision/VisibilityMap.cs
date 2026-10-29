using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Vision
{
    /// <summary>
    /// Niebla de guerra de UN bando (11_TDD §5.7): el estado de cada casilla es <c>Unexplored → Explored ↔ Visible</c>.
    /// Cada casilla cuenta cuántos observadores la ven; con alguno es <c>Visible</c>, sin ninguno pero vista alguna vez es
    /// <c>Explored</c>. Aparte guarda «vista alguna vez por una unidad» (decisión 26-10): nunca se borra y es lo que cuenta
    /// <see cref="CountRevealed"/>, para que un objetivo como «descubrir 3 posiciones» no baje al alejarse ni se cumpla con la
    /// niebla inicial del escenario. Los métodos que cambian el estado devuelven en una lista solo las casillas cuyo estado cambió.
    /// </summary>
    public sealed class VisibilityMap
    {
        private readonly MapGrid _grid;
        private readonly int[] _observers;
        private readonly bool[] _explored;
        private readonly bool[] _seenByUnit;

        public VisibilityMap(MapGrid grid)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _observers = new int[grid.Count];
            _explored = new bool[grid.Count];
            _seenByUnit = new bool[grid.Count];
        }

        /// <summary>Estado de la casilla; fuera del mapa cuenta como no explorada.</summary>
        public VisibilityState StateOf(HexCoord coord)
        {
            if (!_grid.TryGetIndex(coord, out int index)) return VisibilityState.Unexplored;
            return StateAt(index);
        }

        public bool IsVisible(HexCoord coord) => StateOf(coord) == VisibilityState.Visible;

        /// <summary>Si alguna unidad del bando vio la casilla alguna vez (la niebla inicial del escenario no cuenta).</summary>
        public bool WasSeenByUnit(HexCoord coord) => _grid.TryGetIndex(coord, out int index) && _seenByUnit[index];

        /// <summary>Cuántas casillas de la región fueron vistas alguna vez por una unidad. No baja al alejarse (TC-FOG-04).</summary>
        public int CountRevealed(IEnumerable<HexCoord> region)
        {
            if (region == null) throw new ArgumentNullException(nameof(region));

            int count = 0;
            foreach (HexCoord coord in region)
                if (WasSeenByUnit(coord)) count++;
            return count;
        }

        /// <summary>
        /// Niebla inicial del escenario (decisión 26-10). <see cref="VisibilityState.Explored"/> marca la casilla como conocida;
        /// <see cref="VisibilityState.Visible"/> la deja visible de forma permanente. Ninguna cuenta como «vista por una unidad».
        /// No admite <see cref="VisibilityState.Unexplored"/>. Las casillas fuera del mapa se ignoran.
        /// </summary>
        public void Reveal(IEnumerable<HexCoord> coords, VisibilityState state, List<HexCoord> changed)
        {
            if (coords == null) throw new ArgumentNullException(nameof(coords));
            if (changed == null) throw new ArgumentNullException(nameof(changed));
            if (state == VisibilityState.Unexplored)
                throw new ArgumentException("Revelar no puede dejar una casilla sin explorar.", nameof(state));

            changed.Clear();
            foreach (HexCoord coord in coords)
            {
                if (!_grid.TryGetIndex(coord, out int index)) continue;

                VisibilityState before = StateAt(index);
                _explored[index] = true;
                if (state == VisibilityState.Visible) _observers[index]++;
                if (StateAt(index) != before) changed.Add(coord);
            }
        }

        /// <summary>Una unidad empieza a ver estas casillas. Las que pasan a <c>Visible</c> se añaden a <paramref name="changed"/>.</summary>
        public void AddObserver(IReadOnlyList<HexCoord> tiles, List<HexCoord> changed)
        {
            if (tiles == null) throw new ArgumentNullException(nameof(tiles));
            if (changed == null) throw new ArgumentNullException(nameof(changed));

            changed.Clear();
            for (int i = 0; i < tiles.Count; i++)
            {
                if (!_grid.TryGetIndex(tiles[i], out int index)) continue;

                VisibilityState before = StateAt(index);
                _observers[index]++;
                _explored[index] = true;
                _seenByUnit[index] = true;
                if (before != VisibilityState.Visible) changed.Add(tiles[i]);
            }
        }

        /// <summary>Una unidad deja de ver estas casillas. Las que se quedan sin observadores pasan a <c>Explored</c> y se añaden a <paramref name="changed"/>.</summary>
        public void RemoveObserver(IReadOnlyList<HexCoord> tiles, List<HexCoord> changed)
        {
            if (tiles == null) throw new ArgumentNullException(nameof(tiles));
            if (changed == null) throw new ArgumentNullException(nameof(changed));

            changed.Clear();
            for (int i = 0; i < tiles.Count; i++)
            {
                if (!_grid.TryGetIndex(tiles[i], out int index)) continue;
                if (_observers[index] <= 0)
                    throw new InvalidOperationException($"La casilla {tiles[i]} no tenía observadores que quitar.");

                _observers[index]--;
                if (_observers[index] == 0) changed.Add(tiles[i]);
            }
        }

        private VisibilityState StateAt(int index)
        {
            if (_observers[index] > 0) return VisibilityState.Visible;
            return _explored[index] ? VisibilityState.Explored : VisibilityState.Unexplored;
        }
    }
}
