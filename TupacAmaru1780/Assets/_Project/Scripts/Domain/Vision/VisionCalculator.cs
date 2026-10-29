using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Vision
{
    /// <summary>
    /// Qué casillas ve una unidad (11_TDD §5.7): <c>radio = visión + bono del relieve de su casilla</c> y una casilla es
    /// visible si está a distancia ≤ radio y la línea de visión está libre. La casilla del observador siempre es visible.
    /// Solo cuenta el relieve: la ocultación (bosque, explorador) es otro filtro posterior (S4). No es seguro entre hilos.
    /// </summary>
    public sealed class VisionCalculator
    {
        private readonly MapGrid _grid;
        private readonly VisionRules _rules;
        private readonly LineOfSight _lineOfSight;

        public VisionCalculator(MapGrid grid, VisionRules rules)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _lineOfSight = new LineOfSight(grid, rules);
        }

        /// <summary>Radio efectivo de quien observa desde <paramref name="observer"/> con <paramref name="baseVision"/>.</summary>
        public int RadiusAt(HexCoord observer, int baseVision)
        {
            if (baseVision < 0) throw new ArgumentOutOfRangeException(nameof(baseVision), "La visión no puede ser negativa.");
            return baseVision + _rules.BonusOf(_grid.Get(observer).Relief);
        }

        /// <summary>Si <paramref name="observer"/>, con esa visión base, ve la casilla <paramref name="target"/>.</summary>
        public bool CanSee(HexCoord observer, int baseVision, HexCoord target)
        {
            if (!_grid.Contains(observer) || !_grid.Contains(target)) return false;
            if (observer.DistanceTo(target) > RadiusAt(observer, baseVision)) return false;
            return observer == target || _lineOfSight.IsClear(observer, target);
        }

        /// <summary>Vacía <paramref name="result"/> y la llena con todas las casillas que ve el observador (sin asignar por consulta).</summary>
        public void Collect(HexCoord observer, int baseVision, List<HexCoord> result)
        {
            if (result == null) throw new ArgumentNullException(nameof(result));

            result.Clear();
            if (!_grid.Contains(observer)) return;

            int radius = RadiusAt(observer, baseVision);
            for (int dq = -radius; dq <= radius; dq++)
            {
                int rMin = Math.Max(-radius, -dq - radius);
                int rMax = Math.Min(radius, -dq + radius);
                for (int dr = rMin; dr <= rMax; dr++)
                {
                    var target = new HexCoord(observer.Q + dq, observer.R + dr);
                    if (!_grid.Contains(target)) continue;
                    if (target == observer || _lineOfSight.IsClear(observer, target)) result.Add(target);
                }
            }
        }
    }
}
