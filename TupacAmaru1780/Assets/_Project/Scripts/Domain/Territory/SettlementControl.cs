namespace TupacAmaru.Domain.Territory
{
    /// <summary>
    /// Quién controla un pueblo. En US-12 es solo el dato del control inicial que pinta el editor de mapa;
    /// el sistema de territorio (<c>TerritorySystem</c>) llega en el Sprint 4 (11_TDD §2, §6.16).
    /// <see cref="Neutral"/> vale 0 a propósito: un pueblo recién creado, o un asset guardado antes de que existiera
    /// este campo, nace neutral y no rebelde.
    /// </summary>
    public enum SettlementControl
    {
        Neutral = 0,
        Rebel = 1,
        Realist = 2,
        NeutralAllied = 3
    }
}
