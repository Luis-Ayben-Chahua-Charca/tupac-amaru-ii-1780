using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;

namespace TupacAmaru.Domain.Units
{
    /// <summary>
    /// Estadísticas de una unidad compuesta. Es el <b>único lugar donde se suman</b> (11_TDD §6.3): cada estadística es
    /// <c>(valor fijo ?? base) + bonos</c> de equipamiento, montura y profesión, y nunca queda por debajo de cero.
    /// Si el equipamiento y la montura fijan el mismo valor, gana el del equipamiento. El rango final es el mayor entre
    /// el de la base y el de sus objetos. Talentos y auras llegan con S4. No comprueba que la combinación sea válida
    /// (ranuras, bando): eso es de <c>LoadoutValidator</c>.
    /// </summary>
    public static class UnitStatsCalculator
    {
        public static UnitStats Compute(UnitRules unit, UnitLoadout loadout, UnitCatalog catalog)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));

            EquipmentRules equipment = loadout.EquipmentId != null ? catalog.GetEquipment(loadout.EquipmentId) : null;
            EquipmentRules mount = loadout.MountId != null ? catalog.GetEquipment(loadout.MountId) : null;
            ProfessionRules profession = loadout.ProfessionId != null ? catalog.GetProfession(loadout.ProfessionId) : null;

            int attack = unit.Attack + (equipment?.AttackBonus ?? 0) + (mount?.AttackBonus ?? 0) + (profession?.AttackBonus ?? 0);
            int defense = unit.Defense + (equipment?.DefenseBonus ?? 0) + (mount?.DefenseBonus ?? 0) + (profession?.DefenseBonus ?? 0);

            Fixed4 movementBase = equipment?.FixedMovement ?? mount?.FixedMovement ?? unit.Movement;
            Fixed4 movement = movementBase
                + (equipment?.MoveBonus ?? Fixed4.Zero)
                + (mount?.MoveBonus ?? Fixed4.Zero)
                + (profession?.MoveBonus ?? Fixed4.Zero);

            int visionBase = equipment?.FixedVision ?? mount?.FixedVision ?? unit.Vision;
            int vision = visionBase + (equipment?.VisionBonus ?? 0) + (mount?.VisionBonus ?? 0);

            int range = Math.Max(unit.Range, Math.Max(equipment?.Range ?? 0, mount?.Range ?? 0));

            return new UnitStats(
                unit.Hp,
                Math.Max(0, attack),
                Math.Max(0, defense),
                Fixed4.Max(Fixed4.Zero, movement),
                Math.Max(0, vision),
                range);
        }
    }
}
