using System;
using TupacAmaru.Data.Economy;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Economy;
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

        [Tooltip("Solo Production y Extraction: ciclo y rendimiento del trabajo en bucle (03 §7.5, #9). Chacra 3 / Comida 8; Corral 2 / " +
                 "Comida 4; Corral de Tinta 2 / Comida 4 y Textiles 2; Obraje 2 / Textiles 3; Casa del corregidor 2 / Metal 3.")]
        public WorkYieldEntry Work;

        /// <summary>
        /// La habilidad del Dominio; falla con la razón si faltan los parámetros de Fabricar o Desmantelar. <paramref name="context"/> nombra
        /// el asset en los errores del rendimiento.
        /// </summary>
        public BuildingAbility ToAbility(string context = "BuildingDefinition")
        {
            switch (Kind)
            {
                case BuildingAbilityKind.Fabrication: return BuildingAbility.Fabrication(Slots, TurnPenalty);
                case BuildingAbilityKind.Extraction: return BuildingAbility.Extraction(MaxLots, Work.ToWorkYield(context + ".work"));
                case BuildingAbilityKind.Production:
                    WorkYield work = Work.ToWorkYield(context + ".work");
                    return work != null ? BuildingAbility.Production(work) : BuildingAbility.Of(Kind);
                default: return BuildingAbility.Of(Kind);
            }
        }
    }
}
