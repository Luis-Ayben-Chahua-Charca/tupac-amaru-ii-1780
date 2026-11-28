using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Arma a mano el catálogo de unidades de <c>03_Balance</c> §4 (lo que Data entregará en los .asset), citando el
    /// origen de cada valor. Los ids de objetos y profesiones son los propuestos para los .asset; los de unidad, los
    /// de <see cref="UnitIds"/>.
    /// </summary>
    public static class UnitTestCatalog
    {
        public const string Spear = "lanza";
        public const string Sling = "huaraca";
        public const string Musket = "mosquete";
        public const string Hammer = "martillo";
        public const string Pickaxe = "pico";
        public const string Axe = "hacha";
        public const string Taclla = "taclla";
        public const string Lasso = "lazo";
        public const string Saddlebags = "alforjas";
        public const string ScoutKit = "explorador";
        public const string Horse = "caballo_ensillado";
        public const string PackAnimal = "animal_carga";
        public const string Farmer = "agricultor";
        public const string Shepherd = "pastor";
        public const string Craftsman = "artesano";
        public const string Builder = "constructor";
        public const string MilitaryTraining = "formacion_militar";

        public static UnitCatalog Build() => new UnitCatalog(Units(), Equipment(), Professions());

        public static UnitRules[] Units() => new[]
        {
            // 03_Balance §4.1: comunero base PV 10, Atq 3, Def 1, Mov 3, Vis 2, Rango 1; consume raciones (decisión del humano, 28-11)
            new UnitRules(UnitIds.Comunero, Faction.Rebel, 10, 3, 1, Fixed4.FromUnits(3), 2, 1, true, consumesRations: true),
            // 03_Balance §4.6: base + mosquete + Formación militar
            new UnitRules(UnitIds.LineSoldier, Faction.Realist, 10, 3, 1, Fixed4.FromUnits(3), 2, 1, true, Musket, null, MilitaryTraining),
            // 03_Balance §4.6: base + sable (= lanza, +2) + caballo + Formación militar
            new UnitRules(UnitIds.Dragoon, Faction.Realist, 10, 3, 1, Fixed4.FromUnits(3), 2, 1, true, Spear, Horse, MilitaryTraining),
            // 03_Balance §4.6: base + lanza, sin Formación
            new UnitRules(UnitIds.SpearAuxiliary, Faction.Realist, 10, 3, 1, Fixed4.FromUnits(3), 2, 1, true, Spear),
            // 03_Balance §4.6: milicia, base sin equipamiento, PV 9
            new UnitRules(UnitIds.Militia, Faction.Realist, 9, 3, 1, Fixed4.FromUnits(3), 2, 1, true),
            // 03_Balance §4.6: vigía especial PV 4, Atq 0, Def 0, Mov 0, Vis 4, Rango "—" (0)
            new UnitRules(UnitIds.Lookout, Faction.Realist, 4, 0, 0, Fixed4.Zero, 4, 0, true)
        };

        public static EquipmentRules[] Equipment() => new[]
        {
            Item(Spear, 2, 1),                                   // 03_Balance §4.2: Lanza +2 Atq
            Item(Sling, 0, 2),                                   // §4.2: Huaraca, rango 2
            Item(Musket, 3, 2),                                  // §4.2: Mosquete +3 Atq, rango 2
            Item(Hammer, 1, 1),                                  // §4.2: Martillo +1 Atq
            Item(Pickaxe, 1, 1),                                 // §4.2: Pico +1 Atq
            Item(Axe, 1, 1),                                     // §4.2: Hacha +1 Atq
            Item(Taclla, 0, 1),                                  // §4.2: Taclla +0
            Item(Lasso, 0, 1),                                   // §4.2: Lazo +0
            // §4.2: Alforjas −2 Atq y movimiento fijo 5 (Arriero)
            new EquipmentRules(Saddlebags, EquipmentSlot.Equipment, -2, 0, 1, Fixed4.Zero, Fixed4.FromUnits(5), 0, null, false),
            // §4.2: Equipo de explorador −1 Atq, +1 movimiento, visión fija 5, Ocultarse
            new EquipmentRules(ScoutKit, EquipmentSlot.Equipment, -1, 0, 1, Fixed4.FromUnits(1), null, 0, 5, true),
            // §4.3: Caballo ensillado +2 movimiento, +1 visión
            new EquipmentRules(Horse, EquipmentSlot.Mount, 0, 0, 0, Fixed4.FromUnits(2), null, 1, null, false),
            // §4.3: Animal de carga (burro o mula), sin efecto en las estadísticas
            new EquipmentRules(PackAnimal, EquipmentSlot.PackAnimal, 0, 0, 0, Fixed4.Zero, null, 0, null, false)
        };

        public static ProfessionRules[] Professions() => new[]
        {
            new ProfessionRules(Farmer, 0, 0, Fixed4.Zero, null, false),                  // §4.4: solo rendimiento (S3)
            new ProfessionRules(Shepherd, 0, 0, Fixed4.Zero, null, false),                // §4.4: solo rendimiento (S3)
            new ProfessionRules(Craftsman, 0, 0, Fixed4.Zero, null, false, Hammer, 1),   // §4.4: −1 turno al fabricar con martillo (craftTurnReduction)
            new ProfessionRules(Builder, 0, 0, Fixed4.Zero, null, false),                 // §4.4: solo turnos de obra (S3)
            // §4.4: Formación militar +1 Atq, +1 Def, sin recarga; solo realistas
            new ProfessionRules(MilitaryTraining, 1, 1, Fixed4.Zero, Faction.Realist, true)
        };

        // Objeto de equipamiento sin cambios de movimiento ni visión.
        private static EquipmentRules Item(string id, int attackBonus, int range) =>
            new EquipmentRules(id, EquipmentSlot.Equipment, attackBonus, 0, range, Fixed4.Zero, null, 0, null, false);
    }
}
