using System;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Map;

namespace TupacAmaru.Domain.Units
{
    /// <summary>
    /// Equipar y desequipar contra el Depósito (TC-UNIT-03, TC-UNIT-05; 03_Balance §4; decisión 26-11). La unidad debe estar a
    /// ≤ <c>equipRange</c> de un edificio propio con la habilidad Equip (<see cref="BuildingLocator"/>), no estar Ocupada y no haber
    /// gastado sus <c>equipChangesPerTurn</c> cambios del turno. No gasta movimiento ni termina el turno. Equipar con la ranura ocupada
    /// cambia un objeto por otro (el viejo vuelve al Depósito) y cuenta como un solo cambio. Si algo falla, nada cambia.
    /// </summary>
    public sealed class DepotEquipping
    {
        /// <summary>La unidad está Ocupada (trabaja o fabrica): primero deja el trabajo.</summary>
        public const string Busy = "equip.busy";

        /// <summary>La unidad ya hizo sus cambios de equipo de este turno.</summary>
        public const string ChangeLimitReached = "equip.changeLimitReached";

        /// <summary>El objeto no está en el Depósito del bando.</summary>
        public const string NotInDepot = "equip.notInDepot";

        /// <summary>La unidad ya lleva ese mismo objeto.</summary>
        public const string AlreadyEquipped = "equip.alreadyEquipped";

        /// <summary>No hay nada que desequipar en esa ranura.</summary>
        public const string SlotEmpty = "equip.slotEmpty";

        /// <summary>
        /// El caballo no se equipa ni se desequipa en el Depósito: se monta y se desmonta con la orden 6 (#34, Q4). Así cada caballo está en
        /// un solo lugar (I17).
        /// </summary>
        public const string UseStable = "equip.useStable";

        private readonly UnitCatalog _catalog;
        private readonly BuildingLocator _locator;

        /// <param name="equipRange">03_Balance §4 (<c>equipRange</c>).</param>
        /// <param name="changesPerTurn">03_Balance §4 (<c>equipChangesPerTurn</c>).</param>
        public DepotEquipping(UnitCatalog catalog, BuildingLocator locator, int equipRange, int changesPerTurn)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _locator = locator ?? throw new ArgumentNullException(nameof(locator));
            if (equipRange < 0)
                throw new ArgumentOutOfRangeException(nameof(equipRange), equipRange, "El rango para equipar no puede ser negativo.");
            if (changesPerTurn < 1)
                throw new ArgumentOutOfRangeException(nameof(changesPerTurn), changesPerTurn, "Hace falta al menos un cambio de equipo por turno.");
            EquipRange = equipRange;
            ChangesPerTurn = changesPerTurn;
        }

        public int EquipRange { get; }

        public int ChangesPerTurn { get; }

        /// <summary>
        /// Si la unidad puede cambiar su equipo ahora (Ocupada, límite del turno, Depósito propio a ≤ rango). Es la regla de la
        /// casilla 7 del panel (<c>EquipAction</c>).
        /// </summary>
        public ValidationResult CanChange(Unit unit, MapData map)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (map == null) throw new ArgumentNullException(nameof(map));
            if (unit.IsBusy) return ValidationResult.Fail(Busy);
            if (unit.EquipChangesThisTurn >= ChangesPerTurn) return ValidationResult.Fail(ChangeLimitReached);
            return _locator.CanUse(map, unit.Side, BuildingAbilityKind.Equip, unit.Position, EquipRange);
        }

        /// <summary>Si la unidad puede tomar <paramref name="itemId"/> del Depósito; si la ranura está ocupada, es un cambio.</summary>
        public ValidationResult CanEquip(Unit unit, MapData map, Depot depot, string itemId)
        {
            if (depot == null) throw new ArgumentNullException(nameof(depot));
            ValidationResult change = CanChange(unit, map);
            if (!change.IsValid) return change;
            if (!_catalog.TryGetEquipment(itemId, out EquipmentRules item)) return ValidationResult.Fail(LoadoutValidator.UnknownItem);
            if (item.Slot == EquipmentSlot.Mount || (item.Slot != EquipmentSlot.Equipment && RidesHorse(unit.Loadout)))
                return ValidationResult.Fail(UseStable);
            if (SlotItem(unit.Loadout, SlotOf(itemId)) == itemId) return ValidationResult.Fail(AlreadyEquipped);
            if (depot.Count(itemId) < 1) return ValidationResult.Fail(NotInDepot);
            return ValidationResult.Ok;
        }

        /// <summary>Toma el objeto del Depósito y lo pone en su ranura; lo que hubiera en ella vuelve al Depósito.</summary>
        public ValidationResult Equip(Unit unit, MapData map, Depot depot, string itemId)
        {
            ValidationResult result = CanEquip(unit, map, depot, itemId);
            if (!result.IsValid) return result;

            bool isMount = SlotOf(itemId) != EquipmentSlot.Equipment;
            string previous = isMount ? unit.Loadout.MountId : unit.Loadout.EquipmentId;
            depot.TryRemove(itemId, 1);
            if (previous != null) depot.Add(previous, 1);
            unit.ApplyEquipChange(isMount ? unit.Loadout.WithMount(itemId) : unit.Loadout.WithEquipment(itemId));
            return result;
        }

        /// <summary>Si la unidad puede devolver al Depósito lo que lleva en la ranura (<see cref="EquipmentSlot.Equipment"/> o montura/animal).</summary>
        public ValidationResult CanUnequip(Unit unit, MapData map, EquipmentSlot slot)
        {
            ValidationResult change = CanChange(unit, map);
            if (!change.IsValid) return change;
            if (SlotItem(unit.Loadout, slot) == null) return ValidationResult.Fail(SlotEmpty);
            return slot != EquipmentSlot.Equipment && RidesHorse(unit.Loadout) ? ValidationResult.Fail(UseStable) : ValidationResult.Ok;
        }

        /// <summary>Devuelve al Depósito el objeto de la ranura y la deja vacía.</summary>
        public ValidationResult Unequip(Unit unit, MapData map, Depot depot, EquipmentSlot slot)
        {
            if (depot == null) throw new ArgumentNullException(nameof(depot));
            ValidationResult result = CanUnequip(unit, map, slot);
            if (!result.IsValid) return result;

            depot.Add(SlotItem(unit.Loadout, slot), 1);
            unit.ApplyEquipChange(slot == EquipmentSlot.Equipment ? unit.Loadout.WithEquipment(null) : unit.Loadout.WithMount(null));
            return result;
        }

        private EquipmentSlot SlotOf(string itemId) => _catalog.GetEquipment(itemId).Slot;

        // Lleva un caballo (montura de slot Mount), no un animal de carga.
        private bool RidesHorse(UnitLoadout loadout) =>
            loadout.MountId != null && _catalog.TryGetEquipment(loadout.MountId, out EquipmentRules mount) && mount.Slot == EquipmentSlot.Mount;

        // La montura y el animal de carga comparten la ranura de montura (TC-UNIT-02).
        private static string SlotItem(UnitLoadout loadout, EquipmentSlot slot) =>
            slot == EquipmentSlot.Equipment ? loadout.EquipmentId : loadout.MountId;
    }
}
