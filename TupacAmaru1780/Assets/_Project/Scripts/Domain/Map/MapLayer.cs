namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Capa de una casilla que una casilla de agua no admite (decisión 22-10): una casilla de agua solo admite la capa
    /// de terreno. El río en las aristas tiene su propia regla (<see cref="RiverRules"/>).
    /// </summary>
    public enum MapLayer
    {
        Relief,
        Road,
        Resource,
        Cover,
        Building,
        Settlement,
        Plaza,
        Defense,
        Spawn
    }
}
