using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Pathfinding
{
    /// <summary>Resultado de <see cref="RouteProbe.Measure"/>: si se puede llegar y en cuántos turnos de marcha.</summary>
    public readonly struct RouteProbeResult
    {
        /// <summary>Falso si no hay ruta o si, con ese movimiento, la unidad no puede avanzar por ella.</summary>
        public bool Found { get; }

        /// <summary>Turnos de marcha; cero si el origen es el destino o si no se encontró ruta.</summary>
        public int Turns { get; }

        /// <summary>Costo total de la ruta más barata (sin tener en cuenta el movimiento que se pierde cada turno).</summary>
        public Fixed4 TotalCost { get; }

        public RouteProbeResult(bool found, int turns, Fixed4 totalCost)
        {
            Found = found;
            Turns = turns;
            TotalCost = totalCost;
        }
    }
}
