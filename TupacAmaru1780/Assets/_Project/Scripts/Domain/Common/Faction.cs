namespace TupacAmaru.Domain.Common
{
    /// <summary>
    /// Bando de una unidad, un líder o una posición inicial. Es un concepto del Dominio que usan el combate, la
    /// visión y la IA (reemplaza a <c>SpawnSide</c>, decisión 23-10). Los marcadores (caballo, animal de carga)
    /// usan el bando del dueño. Unity serializa el entero: no se reordenan ni se cambian los valores.
    /// Ver 11_Arquitectura_Tecnica_TDD §2.
    /// </summary>
    public enum Faction
    {
        Rebel = 0,
        Realist = 1
    }
}
