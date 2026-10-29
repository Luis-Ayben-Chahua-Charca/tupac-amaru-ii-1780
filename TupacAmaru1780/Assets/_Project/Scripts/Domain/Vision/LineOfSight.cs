using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Vision
{
    /// <summary>
    /// Línea de visión por relieve (11_TDD §5.7): se traza <see cref="HexLine"/> del observador al objetivo y la línea queda
    /// bloqueada si una casilla intermedia (sin contar los extremos) bloquea y el observador no ve por encima. La casilla que
    /// bloquea sí se ve: solo tapa lo que hay detrás. El río no entra en la cuenta. Una casilla intermedia fuera del mapa no
    /// bloquea. Reutiliza una lista interna: no es seguro usarlo desde varios hilos.
    /// </summary>
    public sealed class LineOfSight
    {
        private readonly MapGrid _grid;
        private readonly VisionRules _rules;
        private readonly List<HexCoord> _line = new List<HexCoord>();

        public LineOfSight(MapGrid grid, VisionRules rules)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        }

        /// <summary>Verdadero si nada entre <paramref name="observer"/> y <paramref name="target"/> tapa la vista. No mira el radio.</summary>
        public bool IsClear(HexCoord observer, HexCoord target)
        {
            if (!_grid.TryGet(observer, out Tile origin)) return false;
            if (_rules.SeesOver(origin.Relief)) return true;

            HexLine.Fill(observer, target, _line);
            for (int i = 1; i < _line.Count - 1; i++)
            {
                if (_grid.TryGet(_line[i], out Tile between) && _rules.Blocks(between.Relief)) return false;
            }
            return true;
        }
    }
}
