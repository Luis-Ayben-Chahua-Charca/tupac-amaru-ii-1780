namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Los 5 recursos de la reserva general (03_Balance §7.4; 11_TDD §6.5). Unity serializa el entero: no se reordenan
    /// ni se cambian los valores. El id de texto de cada uno (<c>comida</c>, <c>madera</c>…) vive en
    /// <c>ResourceDefinition</c> (decisión 05-11, #10), no en el Dominio.
    /// </summary>
    public enum ResourceType
    {
        Food = 0,
        Wood = 1,
        Metal = 2,
        Powder = 3,
        Textiles = 4
    }
}
