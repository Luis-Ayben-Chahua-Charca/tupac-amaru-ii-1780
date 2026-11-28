namespace TupacAmaru.Core.Hud
{
    /// <summary>
    /// Franja de la barra de ración de Z4 según los turnos de víveres (13_Wireframes §4, decisión 22-10): buen abastecimiento, conviene
    /// reabastecerse, faltan 1 o 2 turnos, o Sin víveres. Los umbrales son de presentación (<c>RationBarSettings</c>), no de 03_Balance.
    /// </summary>
    public enum RationBand
    {
        /// <summary>Carga 0: barra vacía con borde rojo.</summary>
        Empty = 0,

        /// <summary>Faltan 1 o 2 turnos (rojo).</summary>
        Low = 1,

        /// <summary>Conviene pensar en reabastecerse (naranja).</summary>
        Watch = 2,

        /// <summary>Buen abastecimiento (amarillo).</summary>
        Good = 3
    }
}
