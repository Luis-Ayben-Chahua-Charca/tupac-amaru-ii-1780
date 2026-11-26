using System;
using TupacAmaru.Domain.Buildings;
using UnityEngine;

namespace TupacAmaru.Data.Buildings
{
    /// <summary>
    /// Una habilidad de <see cref="BuildingDefinition"/> tal como se escribe en el Inspector (11_TDD §6.8, #31). Solo Fabricar
    /// usa <see cref="Slots"/> y <see cref="TurnPenalty"/>, y solo Desmantelar usa <see cref="MaxLots"/>; en las demás se ignoran.
    /// </summary>
    [Serializable]
    public struct BuildingAbilityEntry
    {
        public BuildingAbilityKind Kind;

        [Tooltip("Solo Fabrication: ranuras en paralelo (Herrería 1, Obraje 1; 03 §7.7).")]
        public int Slots;

        [Tooltip("Solo Fabrication: turnos que se suman a toda fabricación (0).")]
        public int TurnPenalty;

        [Tooltip("Solo Extraction: lotes en toda la partida (Casa del corregidor 6; 03 §7.5).")]
        public int MaxLots;

        /// <summary>La habilidad del Dominio; falla con la razón si faltan los parámetros de Fabricar o Desmantelar.</summary>
        public BuildingAbility ToAbility()
        {
            switch (Kind)
            {
                case BuildingAbilityKind.Fabrication: return BuildingAbility.Fabrication(Slots, TurnPenalty);
                case BuildingAbilityKind.Extraction: return BuildingAbility.Extraction(MaxLots);
                default: return BuildingAbility.Of(Kind);
            }
        }
    }
}
