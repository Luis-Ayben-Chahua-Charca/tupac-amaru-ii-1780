using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de un objeto (equipamiento, montura o animal), tomadas de <c>EquipmentDefinition</c>. Solo
    /// lo que cambia las estadísticas (<c>03_Balance</c> §4.2 y §4.3); costo, fabricación y trabajo llegan en S3.
    /// Cada estadística final es <c>(valor fijo ?? base) + bonos</c>: el Equipo de explorador <em>fija</em> la visión
    /// en 5 y el caballo suma 1 (<c>11_TDD</c> §6.3).
    /// </summary>
    public sealed class EquipmentRules
    {
        public string Id { get; }
        public EquipmentSlot Slot { get; }
        public int AttackBonus { get; }
        public int DefenseBonus { get; }

        /// <summary>Rango del objeto; el de la unidad es el mayor entre el de su base y el de su objeto. 0 = no cambia.</summary>
        public int Range { get; }

        public Fixed4 MoveBonus { get; }

        /// <summary>Si tiene valor, reemplaza el movimiento base (Alforjas: 5); los bonos se suman después.</summary>
        public Fixed4? FixedMovement { get; }

        public int VisionBonus { get; }

        /// <summary>Si tiene valor, reemplaza la visión base (Equipo de explorador: 5); los bonos se suman después.</summary>
        public int? FixedVision { get; }

        /// <summary>Concede la habilidad Ocultarse (Equipo de explorador, <c>03_Balance</c> §6.4).</summary>
        public bool CanHide { get; }

        /// <summary>
        /// Trabajo que permite (<c>grantsWork</c>, 11_TDD §6.7): taclla → Cosecha, lazo → Rebaño, hacha → Tala, pico y martillo →
        /// Desmantelar; <c>null</c> si no es herramienta (#9).
        /// </summary>
        public WorkKind? GrantsWork { get; }

        public EquipmentRules(
            string id, EquipmentSlot slot, int attackBonus, int defenseBonus, int range, Fixed4 moveBonus,
            Fixed4? fixedMovement, int visionBonus, int? fixedVision, bool canHide, WorkKind? grantsWork = null)
        {
            GrantsWork = grantsWork;
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("El objeto necesita un id.", nameof(id));
            if (range < 0)
                throw new ArgumentOutOfRangeException(nameof(range), $"El objeto '{id}' no puede tener rango negativo.");
            if (fixedVision.HasValue && fixedVision.Value < 0)
                throw new ArgumentOutOfRangeException(nameof(fixedVision), $"El objeto '{id}' no puede fijar una visión negativa.");
            if (fixedMovement.HasValue && fixedMovement.Value.IsNegative)
                throw new ArgumentException($"El objeto '{id}' no puede fijar un movimiento negativo.", nameof(fixedMovement));

            Id = id;
            Slot = slot;
            AttackBonus = attackBonus;
            DefenseBonus = defenseBonus;
            Range = range;
            MoveBonus = moveBonus;
            FixedMovement = fixedMovement;
            VisionBonus = visionBonus;
            FixedVision = fixedVision;
            CanHide = canHide;
        }
    }
}
