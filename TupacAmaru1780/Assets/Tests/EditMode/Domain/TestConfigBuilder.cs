using System.Linq;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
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
            new ResourceRules("ovejas", WorkKind.Herd, Fixed4.Zero),                    // 11_TDD §4.1
            new ResourceRules("vacas", WorkKind.Herd, Fixed4.Zero),                     // 11_TDD §4.1
            new ResourceRules("llamas_alpacas", WorkKind.Herd, Fixed4.Zero),            // 11_TDD §4.1
            new ResourceRules("vizcachas", WorkKind.Hunt, Fixed4.Zero),                 // 11_TDD §4.1
            new ResourceRules("frutales", WorkKind.Gather, Fixed4.FromUnits(12))        // 11_TDD §4.1; stock 12: 03_Balance §7.5
        };

        /// <summary>Los 5 terrenos con su costo de movimiento (03_Balance §6.1). La laguna es intransitable.</summary>
        public static TerrainRules[] Terrains() => new[]
        {
            new TerrainRules(TerrainIds.Valle, false, Fixed4.One),                 // 03_Balance §6.1
            new TerrainRules(TerrainIds.Pradera, false, Fixed4.One),               // 03_Balance §6.1
            new TerrainRules(TerrainIds.Puna, false, Fixed4.FromUnits(2)),         // 03_Balance §6.1
            new TerrainRules(TerrainIds.Laguna, true, Fixed4.Zero),                // 03_Balance §6.1: intransitable
            new TerrainRules(TerrainIds.Ciudad, false, Fixed4.One)                 // 03_Balance §6.1
        };

        /// <summary>Los 3 relieves: movimiento (03_Balance §6.1) y si admiten construir (03_Balance §7.8, I16).</summary>
        public static ReliefRules[] Reliefs() => new[]
        {
            new ReliefRules(Relief.Flat, true, MoveMode.Add, Fixed4.Zero),             // plano: según terreno
            new ReliefRules(Relief.Hill, true, MoveMode.Add, Fixed4.One),              // colina: +1
            new ReliefRules(Relief.Mountain, false, MoveMode.Fixed, Fixed4.FromUnits(3)) // montaña: 3 fijo
        };

        /// <summary>Coberturas: el bosque suma 1 al movimiento (03_Balance §6.1).</summary>
        public static CoverRules[] Covers() => new[]
        {
            new CoverRules(CoverType.None, Fixed4.Zero),    // 03_Balance §6.1
            new CoverRules(CoverType.Forest, Fixed4.One)    // 03_Balance §6.1: bosque +1
        };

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
                new[] { TerrainIds.Valle },                                                            // 03_Balance §7.8
                new[] { Relief.Flat },                                                                 // 03_Balance §7.8
                WorkKind.Harvest),                                                                     // 03_Balance §7.8: maíz = Cosecha
            new BuildingRules("corral",
                new[] { TerrainIds.Valle, TerrainIds.Pradera, TerrainIds.Puna, TerrainIds.Ciudad },    // 03_Balance §7.8
                new[] { Relief.Flat, Relief.Hill },                                                    // 03_Balance §7.8
                WorkKind.Herd),                                                                        // 03_Balance §7.8: rebaño
            new BuildingRules("tambo",
                new[] { TerrainIds.Valle, TerrainIds.Pradera, TerrainIds.Puna, TerrainIds.Ciudad },    // 03_Balance §7.8
                new[] { Relief.Flat, Relief.Hill })                                                    // 03_Balance §7.8
        };

        /// <summary>Crea el nodo de recurso de una casilla igual que lo haría <c>MapLoader</c>.</summary>
        public static ResourceNode NodeOf(string resourceId) =>
            Resources().First(rules => rules.Id == resourceId).CreateNode();
    }
}
