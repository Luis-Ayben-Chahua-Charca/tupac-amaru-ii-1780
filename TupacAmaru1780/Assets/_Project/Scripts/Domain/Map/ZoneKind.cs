namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Clase de zona de una casilla: ninguna, pueblo o ciudad. El pueblo concreto lo da
    /// <c>Tile.SettlementId</c>, no este enum (11_TDD §5.2).
    /// </summary>
    public enum ZoneKind
    {
        None,
        Town,
        City
    }
}
