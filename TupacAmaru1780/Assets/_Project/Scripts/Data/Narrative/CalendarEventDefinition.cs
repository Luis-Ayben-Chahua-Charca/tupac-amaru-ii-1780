using System;
using TupacAmaru.Domain.Turns;
using UnityEngine;

namespace TupacAmaru.Data.Narrative
{
    /// <summary>
    /// Un hito del calendario como ScriptableObject (US-08, decisión 29-10; 11_TDD §4.1 y §6.2): su id, en qué fracción de fase cae,
    /// las fracciones de sus avisos previos y la clave del texto de 04_Guion que muestra la interfaz. Los valores salen de 03_Balance
    /// §3 (fracciones 0 · 1 · 2 · 2,5 · 3; avisos 0,8 y 0,9 en las cartas de Micaela, cada uno con su clave de texto). El redondeo es siempre <c>floor</c>. Los
    /// parámetros de los efectos de cada hito (por ejemplo <c>t20PrepPositionsRequired</c>) llegan con sus historias del S5.
    /// </summary>
    [CreateAssetMenu(fileName = "CalendarEventDefinition", menuName = "Tupac Amaru/Calendar Event Definition")]
    public sealed class CalendarEventDefinition : ScriptableObject
    {
        [Tooltip("Identificador estable del hito (lo usa la interfaz para buscar su texto).")]
        [SerializeField] private string _id;

        [Tooltip("Fracción de fase donde cae el hito, con hasta dos decimales (03_Balance §3): 0, 1, 2, 2,5 o 3. El turno es floor(fracción × turnsPerPhase).")]
        [SerializeField] private float _phaseFraction;

        [Tooltip("Fracciones de fase de los avisos previos, antes del hito (03_Balance §3: las cartas de Micaela, 0,8 y 0,9). Vacío si no hay avisos.")]
        [SerializeField] private float[] _warningFractions = new float[0];

        [Tooltip("Clave del texto de cada aviso, en el mismo orden y con el mismo largo que warningFractions (04_Guion: las cartas, E-01a y E-01b).")]
        [SerializeField] private string[] _warningTextKeys = new string[0];

        [Tooltip("Clave del texto en 04_Guion (el texto no va aquí).")]
        [SerializeField] private string _textKey;

        public string Id => _id;

        /// <summary>Reglas inmutables del hito para el calendario del Dominio; falla si una fracción no es válida.</summary>
        public CalendarEventRules ToRules()
        {
            if (_warningTextKeys.Length != _warningFractions.Length)
                throw new InvalidOperationException(
                    $"{name}: 'warningTextKeys' tiene {_warningTextKeys.Length} claves y 'warningFractions' tiene {_warningFractions.Length}: deben tener el mismo largo.");

            var warnings = new int[_warningFractions.Length];
            for (int i = 0; i < warnings.Length; i++)
                warnings[i] = PhaseFraction.ToPercent(_warningFractions[i], $"{name}.warningFractions[{i}]");

            return new CalendarEventRules(_id, PhaseFraction.ToPercent(_phaseFraction, name + ".phaseFraction"), warnings, _warningTextKeys, _textKey);
        }
    }
}
