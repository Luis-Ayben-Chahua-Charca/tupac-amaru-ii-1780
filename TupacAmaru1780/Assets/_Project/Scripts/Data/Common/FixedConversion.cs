using System;
using TupacAmaru.Domain.Common;
using UnityEngine;

namespace TupacAmaru.Data.Common
{
    /// <summary>
    /// Convierte un número del Inspector (por ejemplo 0,5 o 12) en <see cref="Fixed4"/>. El Dominio solo usa punto
    /// fijo en cuartos (11_TDD §4.3), así que el valor debe ser múltiplo de 0,25 y no negativo; si no, falla con un
    /// mensaje que dice qué campo está mal.
    /// </summary>
    public static class FixedConversion
    {
        private const float QuartersPerUnit = 4f;
        private const float Tolerance = 0.001f;

        public static Fixed4 FromFloat(float value, string fieldName)
        {
            float quarters = value * QuartersPerUnit;
            int rounded = Mathf.RoundToInt(quarters);
            if (Mathf.Abs(quarters - rounded) > Tolerance)
                throw new ArgumentException($"'{fieldName}' debe ser múltiplo de 0,25 (vale {value}).");
            if (rounded < 0)
                throw new ArgumentException($"'{fieldName}' no puede ser negativo (vale {value}).");
            return Fixed4.FromQuarters(rounded);
        }
    }
}
