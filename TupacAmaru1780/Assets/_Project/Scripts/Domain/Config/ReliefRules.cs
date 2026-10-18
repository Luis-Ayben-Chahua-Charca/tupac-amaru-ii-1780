using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de un relieve (11_TDD §4.1). Por ahora solo <see cref="AllowsBuilding"/>;
    /// costo, defensa y visión se agregan con el A* y la visión (US-03, US-06).
    /// </summary>
    public sealed class ReliefRules
    {
        public Relief Relief { get; }

        /// <summary>Montaña = <c>false</c>: nada se construye en montaña (I16).</summary>
        public bool AllowsBuilding { get; }

        public ReliefRules(Relief relief, bool allowsBuilding)
        {
            Relief = relief;
            AllowsBuilding = allowsBuilding;
        }
    }
}
