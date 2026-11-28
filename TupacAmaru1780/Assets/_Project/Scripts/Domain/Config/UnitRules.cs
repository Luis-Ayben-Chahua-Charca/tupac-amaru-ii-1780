using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de la base de una unidad, tomadas de <c>UnitDefinition</c>: las estadísticas del comunero o de
    /// un tipo realista y, si el tipo ya viene compuesto (soldado de línea, dragón), su composición por defecto
    /// (<c>03_Balance</c> §4.1 y §4.6). Ver 11_Arquitectura_Tecnica_TDD §4.1 y §6.3.
    /// </summary>
    public sealed class UnitRules
    {
        public string Id { get; }
        public Faction Side { get; }
        public int Hp { get; }
        public int Attack { get; }
        public int Defense { get; }
        public Fixed4 Movement { get; }
        public int Vision { get; }
        public int Range { get; }

        /// <summary>Falso si el id no se coloca como posición inicial en el mapa (llega por evento).</summary>
        public bool AllowedAsSpawn { get; }

        /// <summary>Composición por defecto de los tipos que ya vienen equipados; <c>null</c> = ninguno.</summary>
        public string DefaultEquipmentId { get; }
        public string DefaultMountId { get; }
        public string DefaultProfessionId { get; }

        /// <summary>
        /// Consume raciones y acumula abandono (#30). En el MVP solo el comunero rebelde; los líderes y los realistas no
        /// (decisión del humano, 28-11): es un dato para que un bando jugable nuevo solo cambie sus definiciones.
        /// </summary>
        public bool ConsumesRations { get; }

        public UnitRules(
            string id, Faction side, int hp, int attack, int defense, Fixed4 movement, int vision, int range,
            bool allowedAsSpawn, string defaultEquipmentId = null, string defaultMountId = null, string defaultProfessionId = null,
            bool consumesRations = false)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("La unidad necesita un id.", nameof(id));
            if (hp <= 0)
                throw new ArgumentOutOfRangeException(nameof(hp), $"La unidad '{id}' necesita PV mayores que cero (tiene {hp}).");
            if (attack < 0 || defense < 0 || vision < 0 || range < 0)
                throw new ArgumentException($"La unidad '{id}' no puede tener ataque, defensa, visión ni rango negativos.");
            if (movement.IsNegative)
                throw new ArgumentException($"La unidad '{id}' no puede tener movimiento negativo.", nameof(movement));

            Id = id;
            Side = side;
            Hp = hp;
            Attack = attack;
            Defense = defense;
            Movement = movement;
            Vision = vision;
            Range = range;
            AllowedAsSpawn = allowedAsSpawn;
            DefaultEquipmentId = string.IsNullOrEmpty(defaultEquipmentId) ? null : defaultEquipmentId;
            DefaultMountId = string.IsNullOrEmpty(defaultMountId) ? null : defaultMountId;
            DefaultProfessionId = string.IsNullOrEmpty(defaultProfessionId) ? null : defaultProfessionId;
            ConsumesRations = consumesRations;
        }
    }
}
