using System.Linq;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Arma a mano la configuración inmutable que el Dominio recibe desde Data (11_TDD §4.2),
    /// citando el origen de cada valor.
    /// </summary>
    public static class TestConfigBuilder
    {
        /// <summary>Los 6 recursos de casilla con sus ids y <c>workKind</c> fijos.</summary>
        public static ResourceRules[] Resources() => new[]
        {
            new ResourceRules("maiz", WorkKind.Harvest, Fixed4.Zero),                   // 11_TDD §4.1
            new ResourceRules("papa", WorkKind.Harvest, Fixed4.Zero),                   // 11_TDD §4.1 (decisión 22-10)
            new ResourceRules("quinua", WorkKind.Harvest, Fixed4.Zero),                 // 11_TDD §4.1 (decisión 22-10)
            new ResourceRules("trigo", WorkKind.Harvest, Fixed4.Zero),                  // 11_TDD §4.1 (decisión 22-10)
            new ResourceRules("ovejas", WorkKind.Herd, Fixed4.Zero),                    // 11_TDD §4.1
            new ResourceRules("vacas", WorkKind.Herd, Fixed4.Zero),                     // 11_TDD §4.1
            new ResourceRules("llamas_alpacas", WorkKind.Herd, Fixed4.Zero),            // 11_TDD §4.1
            new ResourceRules("vizcachas", WorkKind.Hunt, Fixed4.Zero),                 // 11_TDD §4.1
            new ResourceRules("frutales", WorkKind.Gather, Fixed4.FromUnits(12))        // 11_TDD §4.1; stock 12: 03_Balance §7.5
        };

        /// <summary>Los 5 terrenos con su costo de movimiento (03_Balance §6.1). La laguna es intransitable.</summary>
        public static TerrainRules[] Terrains() => new[]
        {
            new TerrainRules(TerrainIds.Valle, false, false, Fixed4.One),            // 03_Balance §6.1
            new TerrainRules(TerrainIds.Pradera, false, false, Fixed4.One),          // 03_Balance §6.1
            new TerrainRules(TerrainIds.Puna, false, false, Fixed4.FromUnits(2)),    // 03_Balance §6.1
            new TerrainRules(TerrainIds.Laguna, true, true, Fixed4.Zero),            // 03_Balance §6.1: intransitable; 07 §6.1.8: agua
            new TerrainRules(TerrainIds.Ciudad, false, false, Fixed4.One, true)      // 03_Balance §6.1; sin recurso (decisión 26-11)
        };

        /// <summary>Los 3 relieves: movimiento (03_Balance §6.1) y si admiten construir (03_Balance §7.8, I16).</summary>
        public static ReliefRules[] Reliefs() => new[]
        {
            new ReliefRules(Relief.Flat, true, true, MoveMode.Add, Fixed4.Zero, 0, false, false),               // plano: según terreno; ríos sí (07 §6.1.8); visión normal
            new ReliefRules(Relief.Hill, true, false, MoveMode.Add, Fixed4.One, 1, false, false),               // colina: +1; ríos no hasta ART-T20; visión +1 (03_Balance §6.1)
            new ReliefRules(Relief.Mountain, false, false, MoveMode.Fixed, Fixed4.FromUnits(3), 2, true, true) // montaña: 3 fijo; ríos no; visión +2, bloquea y ve por encima (03_Balance §6.1)
        };

        /// <summary>Coberturas: el bosque suma 1 al movimiento (03_Balance §6.1).</summary>
        public static CoverRules[] Covers() => new[]
        {
            new CoverRules(CoverType.None, Fixed4.Zero),    // 03_Balance §6.1
            new CoverRules(CoverType.Forest, Fixed4.One)    // 03_Balance §6.1: bosque +1
        };

        /// <summary>Regla de ríos con los terrenos y relieves de 07_Biblia_de_Arte §6.1.8.</summary>
        public static RiverRules NewRiverRules() => new RiverRules(Terrains(), Reliefs());

        /// <summary>Caminos como porcentaje entero (03_Balance §6.1): real 50, sendero 75.</summary>
        public static RoadRules Roads() => new RoadRules(50, 75);

        /// <summary>Mínimo por casilla 0,5 y recargo de río +1 (03_Balance §6.1); minOneTileMove = true (03_Balance §6.2).</summary>
        public static MovementRules Movement(bool minOneTileMove = true) =>
            new MovementRules(Fixed4.Half, Fixed4.One, minOneTileMove);

        /// <summary>Costo de movimiento con la configuración de 03_Balance §6.1; <paramref name="extraTerrain"/> agrega un terreno de prueba.</summary>
        public static MovementCost NewMovementCost(TerrainRules extraTerrain = null, bool minOneTileMove = true)
        {
            var terrains = new System.Collections.Generic.List<TerrainRules>(Terrains());
            if (extraTerrain != null) terrains.Add(extraTerrain);
            return new MovementCost(terrains, Reliefs(), Covers(), Roads(), Movement(minOneTileMove));
        }

        /// <summary>Chacra, Corral y Tambo con su colocación de 03_Balance §7.8.</summary>
        public static BuildingRules[] Buildings() => new[]
        {
            new BuildingRules("chacra",
                new[] { TerrainIds.Valle, TerrainIds.Pradera },                                        // 03_Balance §7.8 (decisión 22-10)
                new[] { Relief.Flat },                                                                 // 03_Balance §7.8
                WorkKind.Harvest),                                                                     // 03_Balance §7.8: maíz = Cosecha
            new BuildingRules("corral",
                new[] { TerrainIds.Valle, TerrainIds.Pradera, TerrainIds.Puna },                       // 03_Balance §7.8 (sin Ciudad, decisión 26-11)
                new[] { Relief.Flat, Relief.Hill },                                                    // 03_Balance §7.8
                WorkKind.Herd),                                                                        // 03_Balance §7.8: rebaño
            new BuildingRules("tambo",
                new[] { TerrainIds.Valle, TerrainIds.Pradera, TerrainIds.Puna, TerrainIds.Ciudad },    // 03_Balance §7.8
                new[] { Relief.Flat, Relief.Hill })                                                    // 03_Balance §7.8
        };

        /// <summary>
        /// Tabla provisional de bando por id de posición inicial (decisión 23-10, hasta US-04): comunero y líderes rebeldes,
        /// caballo y animal_carga solo rebeldes, tipos de 03_Balance §4.6 y Pumacahua realistas, Avilés sin posición inicial.
        /// </summary>
        public static SpawnSideRules SpawnSides() => new SpawnSideRules(new[]
        {
            new SpawnUnitRule(UnitIds.Comunero, Faction.Rebel),
            new SpawnUnitRule(UnitIds.TupacAmaru, Faction.Rebel),
            new SpawnUnitRule(UnitIds.Micaela, Faction.Rebel),
            new SpawnUnitRule(UnitIds.Tomasa, Faction.Rebel),
            new SpawnUnitRule(UnitIds.Horse, Faction.Rebel),
            new SpawnUnitRule(UnitIds.PackAnimal, Faction.Rebel),
            new SpawnUnitRule(UnitIds.LineSoldier, Faction.Realist),
            new SpawnUnitRule(UnitIds.Dragoon, Faction.Realist),
            new SpawnUnitRule(UnitIds.SpearAuxiliary, Faction.Realist),
            new SpawnUnitRule(UnitIds.Militia, Faction.Realist),
            new SpawnUnitRule(UnitIds.Lookout, Faction.Realist),
            new SpawnUnitRule(UnitIds.Pumacahua, Faction.Realist),
            new SpawnUnitRule(UnitIds.Aviles, Faction.Realist, false)
        });

        /// <summary>Crea el nodo de recurso de una casilla igual que lo haría <c>MapLoader</c>.</summary>
        public static ResourceNode NodeOf(string resourceId) =>
            Resources().First(rules => rules.Id == resourceId).CreateNode();
    }
}
