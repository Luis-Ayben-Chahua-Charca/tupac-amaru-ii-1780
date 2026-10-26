using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Vision
{
    /// <summary>
    /// Pregunta qué casillas ve un bando. Es el punto de extensión de la visión: el movimiento solo trata como obstáculo a
    /// los enemigos que el bando ve, y la previsualización no filtra información (11_TDD §5.6). Hasta US-06 todo se ve
    /// (<see cref="VisibilityQueries.AllVisible"/>); entonces <c>VisibilityMap</c> la implementa.
    /// </summary>
    public interface IVisibilityQuery
    {
        /// <summary>Verdadero si <paramref name="observer"/> ve lo que hay en la casilla.</summary>
        bool IsVisibleTo(Faction observer, HexCoord coord);
    }

    /// <summary>Consultas de visibilidad de uso común.</summary>
    public static class VisibilityQueries
    {
        /// <summary>Sin niebla: todo se ve. Valor por defecto hasta que existe <c>VisibilityMap</c> (US-06).</summary>
        public static readonly IVisibilityQuery AllVisible = new AllVisibleQuery();

        private sealed class AllVisibleQuery : IVisibilityQuery
        {
            public bool IsVisibleTo(Faction observer, HexCoord coord) => true;
        }
    }
}
