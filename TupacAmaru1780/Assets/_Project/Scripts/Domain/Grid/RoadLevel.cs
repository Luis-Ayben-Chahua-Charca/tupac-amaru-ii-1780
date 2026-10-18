namespace TupacAmaru.Domain.Grid
{
    /// <summary>Nivel del camino de una casilla; afecta el costo de movimiento (11_TDD §5.3, §5.6).</summary>
    public enum RoadLevel
    {
        None,
        Trail,
        RoyalRoad
    }
}
