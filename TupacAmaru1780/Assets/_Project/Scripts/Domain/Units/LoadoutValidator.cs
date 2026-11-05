using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;

namespace TupacAmaru.Domain.Units
{
    /// <summary>
    /// Reglas de composición de una unidad (TC-UNIT-02): una ranura de equipamiento, una de montura o animal y 0–1
    /// profesión; cada objeto en su ranura; cada profesión en el bando que puede tenerla. Devuelve una clave de razón
    /// que la interfaz traduce a texto. Dónde se puede equipar (en el Depósito o a 1 casilla, TC-UNIT-03) es de S3.
    /// Ver 11_Arquitectura_Tecnica_TDD §6.3.
    /// </summary>
    public static class LoadoutValidator
    {
        /// <summary>El id no existe en el catálogo.</summary>
        public const string UnknownItem = "loadout.unknownItem";

        /// <summary>El objeto está en una ranura que no es la suya (una lanza como montura).</summary>
        public const string WrongSlot = "loadout.wrongSlot";

        /// <summary>La unidad ya lleva un equipamiento.</summary>
        public const string EquipmentSlotOccupied = "loadout.equipmentSlotOccupied";

        /// <summary>La unidad ya lleva una montura o un animal de carga.</summary>
        public const string MountSlotOccupied = "loadout.mountSlotOccupied";

        public const string UnknownProfession = "loadout.unknownProfession";

        /// <summary>La unidad ya tiene una profesión.</summary>
        public const string ProfessionOccupied = "loadout.professionOccupied";

        /// <summary>La profesión es solo de otro bando (Formación militar: solo realistas).</summary>
        public const string ProfessionWrongFaction = "loadout.professionWrongFaction";

        /// <summary>Si la unidad puede llevar además este objeto. Se comprueba en ese orden: catálogo y ranura libre.</summary>
        public static ValidationResult CanEquip(UnitLoadout loadout, string itemId, UnitCatalog catalog)
        {
            if (!catalog.TryGetEquipment(itemId, out EquipmentRules item)) return ValidationResult.Fail(UnknownItem);
            bool isMount = item.Slot == EquipmentSlot.Mount || item.Slot == EquipmentSlot.PackAnimal;
            if (isMount)
                return loadout.MountId == null ? ValidationResult.Ok : ValidationResult.Fail(MountSlotOccupied);
            return loadout.EquipmentId == null ? ValidationResult.Ok : ValidationResult.Fail(EquipmentSlotOccupied);
        }

        /// <summary>Si la unidad puede tener además esta profesión. Se comprueba en ese orden: catálogo, libre y bando.</summary>
        public static ValidationResult CanAssignProfession(UnitRules unit, UnitLoadout loadout, string professionId, UnitCatalog catalog)
        {
            if (!catalog.TryGetProfession(professionId, out ProfessionRules profession))
                return ValidationResult.Fail(UnknownProfession);
            if (loadout.ProfessionId != null) return ValidationResult.Fail(ProfessionOccupied);
            if (profession.FactionOnly.HasValue && profession.FactionOnly.Value != unit.Side)
                return ValidationResult.Fail(ProfessionWrongFaction);
            return ValidationResult.Ok;
        }

        /// <summary>
        /// Si una composición completa es coherente: todo existe, cada objeto está en su ranura y la profesión es de su
        /// bando. Sirve para las composiciones por defecto de los tipos realistas y para validar datos.
        /// </summary>
        public static ValidationResult Validate(UnitRules unit, UnitLoadout loadout, UnitCatalog catalog)
        {
            if (loadout.EquipmentId != null)
            {
                if (!catalog.TryGetEquipment(loadout.EquipmentId, out EquipmentRules equipment))
                    return ValidationResult.Fail(UnknownItem);
                if (equipment.Slot != EquipmentSlot.Equipment) return ValidationResult.Fail(WrongSlot);
            }

            if (loadout.MountId != null)
            {
                if (!catalog.TryGetEquipment(loadout.MountId, out EquipmentRules mount))
                    return ValidationResult.Fail(UnknownItem);
                if (mount.Slot == EquipmentSlot.Equipment) return ValidationResult.Fail(WrongSlot);
            }

            if (loadout.ProfessionId == null) return ValidationResult.Ok;
            if (!catalog.TryGetProfession(loadout.ProfessionId, out ProfessionRules profession))
                return ValidationResult.Fail(UnknownProfession);
            return profession.FactionOnly.HasValue && profession.FactionOnly.Value != unit.Side
                ? ValidationResult.Fail(ProfessionWrongFaction)
                : ValidationResult.Ok;
        }
    }
}
