using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de un relieve (11_TDD §4.1): si admite construir, si admite ríos en sus aristas y cómo
    /// afecta al movimiento y a la visión (US-06). La defensa se agrega con el combate (S4).
    /// </summary>
    public sealed class ReliefRules
    {
        public Relief Relief { get; }

        /// <summary>Montaña = <c>false</c>: nada se construye en montaña (I16).</summary>
        public bool AllowsBuilding { get; }

        /// <summary>Plano = <c>true</c>; colina y montaña = <c>false</c> hasta ART-T20 (07_Biblia_de_Arte §6.1.8).</summary>
        public bool AllowsRiver { get; }

        /// <summary>Si <see cref="MoveValue"/> se suma al costo del terreno o lo reemplaza.</summary>
        public MoveMode MoveMode { get; }

        public Fixed4 MoveValue { get; }

        /// <summary>Radio extra que gana quien observa desde este relieve: colina 1, montaña 2 (03_Balance §6.1).</summary>
        public int VisionBonus { get; }

        /// <summary>Si una casilla de este relieve tapa la línea de visión a quien está más abajo: la montaña (03_Balance §6.3).</summary>
        public bool BlocksLineOfSight { get; }

        /// <summary>Si quien observa desde este relieve ve por encima de lo que bloquea: la cima de la montaña.</summary>
        public bool SeesOverBlockers { get; }

        /// <summary>Forrajeo que reemplaza al del terreno (montaña: 0, 03_Balance §7.3); <c>null</c> = el del terreno.</summary>
        public Fixed4? ForageOverride { get; }

        public ReliefRules(
            Relief relief, bool allowsBuilding, bool allowsRiver, MoveMode moveMode, Fixed4 moveValue,
            int visionBonus, bool blocksLineOfSight, bool seesOverBlockers, Fixed4? forageOverride = null)
        {
            if (moveValue.IsNegative)
                throw new ArgumentException("El costo de movimiento del relieve no puede ser negativo.", nameof(moveValue));
            if (visionBonus < 0)
                throw new ArgumentOutOfRangeException(nameof(visionBonus), "El bono de visión del relieve no puede ser negativo.");
            Relief = relief;
            AllowsBuilding = allowsBuilding;
            AllowsRiver = allowsRiver;
            MoveMode = moveMode;
            MoveValue = moveValue;
            VisionBonus = visionBonus;
            BlocksLineOfSight = blocksLineOfSight;
            SeesOverBlockers = seesOverBlockers;
            if (forageOverride.HasValue && forageOverride.Value.IsNegative)
                throw new ArgumentException("El forrajeo del relieve no puede ser negativo.", nameof(forageOverride));
            ForageOverride = forageOverride;
        }
    }
}
