using System;
using System.Collections.Generic;
using TupacAmaru.Data.Common;
using TupacAmaru.Data.Config;
using TupacAmaru.Domain.Economy;
using UnityEngine;

namespace TupacAmaru.Data.Economy
{
    /// <summary>
    /// Ciclo y rendimiento de un trabajo en bucle tal como se escribe en el Inspector (03_Balance §7.5; #9, decisión del humano, 26-11).
    /// Va junto a su fuente: la habilidad Production o Extraction de <c>BuildingDefinition</c>, el <c>ResourceNodeDefinition</c> que se
    /// trabaja sin edificio y la cobertura bosque de <see cref="GameBalanceConfig"/>. Con <see cref="CycleTurns"/> en 0 la fuente no se
    /// trabaja.
    /// </summary>
    [Serializable]
    public struct WorkYieldEntry
    {
        [Tooltip("Turnos del ciclo (chacra 3; corral, rebaño, caza, frutales, tala, obraje y casa del corregidor 2). 0 = no se trabaja.")]
        public int CycleTurns;

        [Tooltip("Lo que rinde cada ciclo, antes de los bonos (chacra: Comida 8). Múltiplos de 0,25.")]
        public GameBalanceConfig.ResourceAmountEntry[] Yield;

        [Tooltip("Marcar si va a la carga de la unidad y no a la reserva: vizcachas y frutales.")]
        public bool ToCarry;

        /// <summary>El trabajo del Dominio, o <c>null</c> si no se trabaja. Falla con <paramref name="context"/> si un recurso se repite.</summary>
        public WorkYield ToWorkYield(string context)
        {
            if (CycleTurns <= 0) return null;

            ResourceCost yield = ResourceCost.None;
            var seen = new HashSet<ResourceType>();
            foreach (GameBalanceConfig.ResourceAmountEntry entry in Yield ?? new GameBalanceConfig.ResourceAmountEntry[0])
            {
                if (!seen.Add(entry.Type))
                    throw new InvalidOperationException($"{context}: el rendimiento repite el recurso {entry.Type}.");
                yield = yield.With(entry.Type, FixedConversion.FromFloat(entry.Amount, context + ".yield." + entry.Type));
            }
            try
            {
                return new WorkYield(CycleTurns, yield, ToCarry);
            }
            catch (ArgumentException exception)
            {
                throw new InvalidOperationException($"{context}: {exception.Message}", exception);
            }
        }
    }
}
