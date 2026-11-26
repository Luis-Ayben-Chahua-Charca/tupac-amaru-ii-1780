namespace TupacAmaru.Domain.Buildings
{
    /// <summary>
    /// Qué permite hacer un edificio (11_TDD §6.8). Agregar una habilidad a un edificio = agregar un elemento a su lista
    /// en <c>BuildingDefinition</c>; la lógica de cada una llega con su historia (#9, #30, #32, #34, #35).
    /// </summary>
    public enum BuildingAbilityKind
    {
        /// <summary>Trabajo en bucle (Chacra, Corral, Obraje). Rendimiento y ciclo: #9.</summary>
        Production = 0,

        /// <summary>Fabricar objetos con ranuras y penalización de turnos (Herrería, Obraje; 03 §7.7).</summary>
        Fabrication = 1,

        /// <summary>Equipar y desequipar a ≤ <c>equipRange</c> (Depósito; 03 §4).</summary>
        Equip = 2,

        /// <summary>Abastecerse a ≤ <c>resupplyRange</c> (Depósito; 03 §7.1).</summary>
        Resupply = 3,

        /// <summary>Guardar, ensillar, montar y cría de caballos (Establo; #34).</summary>
        Stable = 4,

        /// <summary>Encargo de pólvora con el arriero (Tambo; #35).</summary>
        Errand = 5,

        /// <summary>Desmantelar por lotes limitados (Casa del corregidor; 03 §7.5).</summary>
        Extraction = 6,

        /// <summary>Animales de carga para formar el arriero (solo <c>corral_tinta</c>; sin lógica hasta #35, decisión 26-11).</summary>
        PackAnimals = 7
    }
}
