namespace TupacAmaru.Domain.Horses
{
    /// <summary>Dónde está un caballo (11_TDD §6.9, DA-34). Un caballo está en exactamente uno de estos lugares (I17).</summary>
    public enum HorseLocation
    {
        /// <summary>Guardado en un Establo (su casilla).</summary>
        InStable = 0,

        /// <summary>Lo monta una unidad.</summary>
        Mounted = 1,

        /// <summary>Suelto en una casilla: es un marcador, no ocupa la casilla (I23).</summary>
        Loose = 2,

        /// <summary>En la reata de un arriero (#35; en #34 sin reglas).</summary>
        Led = 3
    }
}
