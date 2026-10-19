namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Ids fijos de los 5 terrenos (<c>TerrainDefinition.id</c>, 11_TDD §4.1). El río no es terreno:
    /// es una máscara de aristas.
    /// </summary>
    public static class TerrainIds
    {
        public const string Valle = "valle";
        public const string Pradera = "pradera";
        public const string Puna = "puna";
        public const string Laguna = "laguna";
        public const string Ciudad = "ciudad";
    }
}
