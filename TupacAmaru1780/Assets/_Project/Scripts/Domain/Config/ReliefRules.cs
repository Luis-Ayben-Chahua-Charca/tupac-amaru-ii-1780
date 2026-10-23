using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de un relieve (11_TDD §4.1): si admite construir, si admite ríos en sus aristas y cómo
    /// afecta al movimiento. Defensa y visión se agregan con la visión y el combate (US-06, S4).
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

        public ReliefRules(Relief relief, bool allowsBuilding, bool allowsRiver, MoveMode moveMode, Fixed4 moveValue)
        {
            if (moveValue.IsNegative)
                throw new ArgumentException("El costo de movimiento del relieve no puede ser negativo.", nameof(moveValue));
            Relief = relief;
            AllowsBuilding = allowsBuilding;
            AllowsRiver = allowsRiver;
            MoveMode = moveMode;
            MoveValue = moveValue;
        }
    }
}
