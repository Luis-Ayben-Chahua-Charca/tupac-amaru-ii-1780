namespace TupacAmaru.Domain.Logistics
{
    /// <summary>
    /// Estado de suministro de una unidad (11_TDD §6.3 y §6.4). Se calcula, no se guarda: lo da <see cref="SupplyRules.StateOf"/>.
    /// </summary>
    public enum SupplyState
    {
        /// <summary>No consume raciones (líderes y realistas en el MVP, decisión del humano, 28-11).</summary>
        None = 0,

        /// <summary>En la zona de una base de abastecimiento propia o en el aura de la Maestra de suministros: come de la reserva.</summary>
        Supplied = 1,

        /// <summary>Fuera, con carga mayor que 0: come de su carga.</summary>
        Deployed = 2,

        /// <summary>Carga 0 fuera de la base (o la reserva no alcanzó): 1 casilla por turno y el abandono sube.</summary>
        Starving = 3
    }
}
