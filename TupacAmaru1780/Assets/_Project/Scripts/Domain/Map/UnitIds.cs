namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Ids fijos de las unidades, los líderes y los marcadores que el mapa coloca como posiciones iniciales
    /// (decisión 23-10). Las <c>UnitDefinition</c> de US-04 los heredan. Los tipos salen de <c>03_Balance</c> §4.6;
    /// los líderes, de §5. <see cref="Horse"/> y <see cref="PackAnimal"/> son marcadores, no unidades: no cuentan
    /// para I23 (una unidad por casilla).
    /// </summary>
    public static class UnitIds
    {
        // Tipos de unidad
        public const string Comunero = "comunero";
        public const string LineSoldier = "soldado_linea";
        public const string Dragoon = "dragon";
        public const string SpearAuxiliary = "auxiliar_lanza";
        public const string Militia = "milicia";
        public const string Lookout = "vigia";

        // Líderes
        public const string TupacAmaru = "tupac_amaru";
        public const string Micaela = "micaela";
        public const string Tomasa = "tomasa";
        public const string Pumacahua = "pumacahua";
        public const string Aviles = "aviles";

        // Marcadores
        public const string Horse = "caballo";
        public const string PackAnimal = "animal_carga";

        /// <summary>Todos los ids, en el orden de arriba: unidades, líderes y marcadores. El editor de mapa los ofrece en una lista.</summary>
        public static readonly string[] All =
        {
            Comunero, LineSoldier, Dragoon, SpearAuxiliary, Militia, Lookout,
            TupacAmaru, Micaela, Tomasa, Pumacahua, Aviles,
            Horse, PackAnimal
        };

        /// <summary>Verdadero si el id es un marcador (caballo o animal de carga) y no una unidad.</summary>
        public static bool IsMarker(string unitId) => unitId == Horse || unitId == PackAnimal;
    }
}
