namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Clase de trabajo que permite un recurso de casilla (11_TDD §4.1): Cosecha, Rebaño, Caza,
    /// Tala y Recolección. Los edificios piden una clase (Chacra = Cosecha, Corral = Rebaño).
    /// </summary>
    public enum WorkKind
    {
        Harvest,
        Herd,
        Hunt,
        Chop,
        Gather
    }
}
