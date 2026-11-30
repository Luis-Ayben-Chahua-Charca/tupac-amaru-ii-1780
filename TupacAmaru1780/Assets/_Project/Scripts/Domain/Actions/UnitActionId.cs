namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Identificador de una acción de unidad del panel de órdenes (11_TDD §6.22). Hoy solo existe <see cref="Move"/>: cada acción nueva
    /// (Atacar, Forrajear, Montar, Ocultarse…) entra con el Issue de su historia, añade aquí su valor y ocupa su casilla fija en
    /// <see cref="CommandSlots"/> (decisión 31-10). Unity serializa el entero: no se reordenan ni se cambian los valores.
    /// </summary>
    public enum UnitActionId
    {
        Move = 1,

        /// <summary>Equipar material (casilla 7): equipar o desequipar en el Depósito propio (#32).</summary>
        Equip = 2,

        /// <summary>Trabajar en bucle ⇄ Dejar el trabajo (casilla 11; #9).</summary>
        Work = 3,
        /// <summary>Forrajear ⇄ Abastecerse (casilla 5; #30): Abastecerse cuando hay un Depósito propio a su alcance.</summary>
        Forage = 4,
        /// <summary>Marcha forzada (casilla 8; #30, decisión 28-11).</summary>
        ForcedMarch = 5,
        /// <summary>Montar ⇄ Desmontar (casilla 6; #34).</summary>
        Mount = 6
    }
}
