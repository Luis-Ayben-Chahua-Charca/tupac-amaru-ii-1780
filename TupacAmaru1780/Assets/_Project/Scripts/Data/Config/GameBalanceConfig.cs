using System;
using System.Collections.Generic;
using TupacAmaru.Data.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using UnityEngine;

namespace TupacAmaru.Data.Config
{
    /// <summary>
    /// Configuración de balance como ScriptableObject único. Por ahora solo la sección de reglas de relieve
    /// (US-12): por cada relieve, si admite construir, si admite ríos y cómo afecta al movimiento. US-05 agrega
    /// caminos, cobertura, mínimo por casilla, recargo de río y <c>minOneTileMove</c>. Sin valores por defecto en
    /// código: se escriben en el .asset a partir de 03_Balance §6.1 y 07_Biblia_de_Arte §6.1.8.
    /// Ver 11_Arquitectura_Tecnica_TDD §4.1.
    /// </summary>
    [CreateAssetMenu(fileName = "GameBalanceConfig", menuName = "Tupac Amaru/Game Balance Config")]
    public sealed class GameBalanceConfig : ScriptableObject
    {
        /// <summary>Reglas de un relieve tal como se escriben en el Inspector.</summary>
        [Serializable]
        public struct ReliefEntry
        {
            public Relief Relief;

            [Tooltip("Montaña = no: nada se construye en montaña (I16).")]
            public bool AllowsBuilding;

            [Tooltip("Plano sí; colina y montaña no hasta ART-T20 (07 §6.1.8).")]
            public bool AllowsRiver;

            [Tooltip("Sumar al costo del terreno (plano, colina) o reemplazarlo (montaña).")]
            public TupacAmaru.Domain.Config.MoveMode MoveMode;

            [Tooltip("Plano 0, colina 1 (suma) y montaña 3 (fijo). Múltiplo de 0,25.")]
            public float MoveValue;
        }

        [Tooltip("Una entrada por cada relieve: plano, colina y montaña.")]
        [SerializeField] private ReliefEntry[] _reliefs = new ReliefEntry[0];

        /// <summary>Reglas inmutables de los tres relieves; falla si falta alguno o está repetido.</summary>
        public ReliefRules[] ToReliefRules()
        {
            var rules = new List<ReliefRules>(_reliefs.Length);
            var seen = new HashSet<Relief>();
            foreach (ReliefEntry entry in _reliefs)
            {
                if (!seen.Add(entry.Relief))
                    throw new InvalidOperationException($"GameBalanceConfig repite el relieve {entry.Relief}.");
                rules.Add(new ReliefRules(
                    entry.Relief,
                    entry.AllowsBuilding,
                    entry.AllowsRiver,
                    entry.MoveMode,
                    FixedConversion.FromFloat(entry.MoveValue, name + "." + entry.Relief + ".moveValue")));
            }

            foreach (Relief relief in (Relief[])Enum.GetValues(typeof(Relief)))
            {
                if (!seen.Contains(relief))
                    throw new InvalidOperationException($"GameBalanceConfig no tiene reglas para el relieve {relief}.");
            }
            return rules.ToArray();
        }
    }
}
