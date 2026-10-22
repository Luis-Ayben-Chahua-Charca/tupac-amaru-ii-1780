using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Pathfinding
{
    /// <summary>
    /// Restricciones de paso que el llamador impone al buscador: es el punto de extensión de la regla de una
    /// unidad por casilla (I23), que implementa US-05 (los aliados se atraviesan pero no se termina en ellos;
    /// los enemigos visibles son intransitables). Por defecto todo es transitable (<see cref="PathConstraints.None"/>).
    /// Ver 11_TDD §5.6.
    /// </summary>
    public interface IPathConstraints
    {
        /// <summary>Falso si la ruta no puede pasar por la casilla (ni terminar en ella).</summary>
        bool CanEnter(HexCoord coord);

        /// <summary>Falso si la casilla no puede ser el final de la ruta, aunque se pueda atravesar.</summary>
        bool CanEndAt(HexCoord coord);
    }
}
