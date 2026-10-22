using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Factor de costo de los caminos como porcentaje entero (camino real 50, sendero 75), que se aplica con
    /// <c>Fixed4.ScalePercent</c>. Ver 03_Balance §6.1 y 11_TDD §5.6.
    /// </summary>
    public sealed class RoadRules
    {
        private const int NoRoadPercent = 100;

        public int RoyalRoadPercent { get; }
        public int TrailPercent { get; }

        public RoadRules(int royalRoadPercent, int trailPercent)
        {
            if (royalRoadPercent < 1 || royalRoadPercent > NoRoadPercent)
                throw new ArgumentOutOfRangeException(nameof(royalRoadPercent), "El porcentaje debe estar entre 1 y 100.");
            if (trailPercent < 1 || trailPercent > NoRoadPercent)
                throw new ArgumentOutOfRangeException(nameof(trailPercent), "El porcentaje debe estar entre 1 y 100.");
            RoyalRoadPercent = royalRoadPercent;
            TrailPercent = trailPercent;
        }

        /// <summary>Porcentaje del costo que se paga en una casilla con ese nivel de camino (100 si no hay camino).</summary>
        public int PercentFor(RoadLevel level)
        {
            switch (level)
            {
                case RoadLevel.RoyalRoad: return RoyalRoadPercent;
                case RoadLevel.Trail: return TrailPercent;
                default: return NoRoadPercent;
            }
        }
    }
}
