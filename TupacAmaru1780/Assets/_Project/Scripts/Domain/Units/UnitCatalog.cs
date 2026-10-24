using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Config;

namespace TupacAmaru.Domain.Units
{
    /// <summary>
    /// Las reglas de unidades, objetos y profesiones indexadas por id: lo que el Dominio recibe de Data para componer
    /// y calcular unidades. Los ids llegan por datos (no hay ids de contenido en el código). Ver 11_TDD §4.2.
    /// </summary>
    public sealed class UnitCatalog
    {
        private readonly Dictionary<string, UnitRules> _units = new Dictionary<string, UnitRules>();
        private readonly Dictionary<string, EquipmentRules> _equipment = new Dictionary<string, EquipmentRules>();
        private readonly Dictionary<string, ProfessionRules> _professions = new Dictionary<string, ProfessionRules>();

        public UnitCatalog(
            IEnumerable<UnitRules> units, IEnumerable<EquipmentRules> equipment, IEnumerable<ProfessionRules> professions)
        {
            foreach (UnitRules unit in units ?? throw new ArgumentNullException(nameof(units)))
                Add(_units, unit.Id, unit, "unidad");
            foreach (EquipmentRules item in equipment ?? throw new ArgumentNullException(nameof(equipment)))
                Add(_equipment, item.Id, item, "objeto");
            foreach (ProfessionRules profession in professions ?? throw new ArgumentNullException(nameof(professions)))
                Add(_professions, profession.Id, profession, "profesión");
        }

        public IEnumerable<UnitRules> Units => _units.Values;

        public bool TryGetUnit(string id, out UnitRules unit) => _units.TryGetValue(id ?? string.Empty, out unit);
        public bool TryGetEquipment(string id, out EquipmentRules item) => _equipment.TryGetValue(id ?? string.Empty, out item);
        public bool TryGetProfession(string id, out ProfessionRules profession) => _professions.TryGetValue(id ?? string.Empty, out profession);

        public UnitRules GetUnit(string id) => Get(_units, id, "la unidad");
        public EquipmentRules GetEquipment(string id) => Get(_equipment, id, "el objeto");
        public ProfessionRules GetProfession(string id) => Get(_professions, id, "la profesión");

        private static void Add<T>(Dictionary<string, T> map, string id, T rules, string kind)
        {
            if (map.ContainsKey(id))
                throw new ArgumentException($"El id de {kind} '{id}' está repetido.");
            map.Add(id, rules);
        }

        private static T Get<T>(Dictionary<string, T> map, string id, string kind)
        {
            if (id == null || !map.TryGetValue(id, out T rules))
                throw new ArgumentException($"No existe {kind} '{id}'.");
            return rules;
        }
    }
}
