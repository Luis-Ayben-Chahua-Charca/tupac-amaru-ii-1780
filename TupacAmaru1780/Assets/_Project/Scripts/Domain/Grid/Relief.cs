namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Capa de relieve de una casilla. El enum es fijo porque el algoritmo de visión lo usa;
    /// sus valores (costo, defensa, visión) son datos en <c>ReliefRules</c>.
    /// </summary>
    public enum Relief
    {
        Flat,
        Hill,
        Mountain
    }
}
