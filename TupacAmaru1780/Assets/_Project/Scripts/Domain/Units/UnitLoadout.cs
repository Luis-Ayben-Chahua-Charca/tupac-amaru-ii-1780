using TupacAmaru.Domain.Config;

namespace TupacAmaru.Domain.Units
{
    /// <summary>
    /// Composición de una unidad sobre su base: 0–1 equipamiento, 0–1 montura o animal y 0–1 profesión
    /// (<c>null</c> = ninguno). Es un valor inmutable: cada <c>With…</c> devuelve otro. Si la combinación es válida
    /// lo comprueba <c>LoadoutValidator</c>, no esta clase. Ver 11_TDD §6.3.
    /// </summary>
    public readonly struct UnitLoadout
    {
        public static readonly UnitLoadout Empty = new UnitLoadout(null, null, null);

        public string EquipmentId { get; }
        public string MountId { get; }
        public string ProfessionId { get; }

        public UnitLoadout(string equipmentId, string mountId, string professionId)
        {
            EquipmentId = string.IsNullOrEmpty(equipmentId) ? null : equipmentId;
            MountId = string.IsNullOrEmpty(mountId) ? null : mountId;
            ProfessionId = string.IsNullOrEmpty(professionId) ? null : professionId;
        }

        /// <summary>La composición con la que nace un tipo que ya viene equipado (soldado de línea, dragón…).</summary>
        public static UnitLoadout FromDefaults(UnitRules unit) =>
            new UnitLoadout(unit.DefaultEquipmentId, unit.DefaultMountId, unit.DefaultProfessionId);

        public UnitLoadout WithEquipment(string equipmentId) => new UnitLoadout(equipmentId, MountId, ProfessionId);
        public UnitLoadout WithMount(string mountId) => new UnitLoadout(EquipmentId, mountId, ProfessionId);
        public UnitLoadout WithProfession(string professionId) => new UnitLoadout(EquipmentId, MountId, professionId);
    }
}
