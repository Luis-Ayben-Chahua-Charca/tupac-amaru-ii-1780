namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Clase de trabajo (11_TDD §4.1 y §6.7): Cosecha, Rebaño, Caza, Tala, Recolección y Desmantelar. Los edificios piden una clase
    /// (Chacra = Cosecha, Corral = Rebaño) y las herramientas la conceden (<c>grantsWork</c>: taclla → Cosecha, lazo → Rebaño,
    /// hacha → Tala, pico y martillo → Desmantelar). Caza y Recolección no piden herramienta. Unity serializa el entero: no se
    /// reordenan ni se cambian los valores.
    /// </summary>
    public enum WorkKind
    {
        Harvest = 0,
        Herd = 1,
        Hunt = 2,
        Chop = 3,
        Gather = 4,

        /// <summary>Desmantelar la Casa del corregidor por lotes (pico o martillo; #9).</summary>
        Dismantle = 5
    }
}
