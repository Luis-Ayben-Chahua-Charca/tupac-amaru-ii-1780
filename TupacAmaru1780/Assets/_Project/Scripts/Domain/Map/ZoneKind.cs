namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Zona de una casilla: pueblo o ciudad (11_TDD §5.2, §5.4). Las zonas de ciudad son
    /// Tinta (raciones) y el Cusco (objetivo final, indestructible, I1).
    /// </summary>
    public enum ZoneKind
    {
        None,
        Town,
        CityTinta,
        CityCusco
    }
}
