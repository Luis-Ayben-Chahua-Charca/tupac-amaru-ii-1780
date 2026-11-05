using System;

namespace TupacAmaru.Domain.Turns
{
    /// <summary>
    /// Convierte una fracción de fase escrita en los datos (0,8 · 2,5 · 3) en el entero en centésimas que usa el calendario
    /// (<see cref="CalendarEventRules"/>): 0,8 → 80, 2,5 → 250. Es la frontera con los datos: acepta la fracción con hasta dos decimales,
    /// para que <c>floor(fracción × L)</c> sea exacto sin errores de coma flotante; si la fracción tiene más decimales o es negativa, falla
    /// con un mensaje que dice qué campo está mal.
    /// </summary>
    public static class PhaseFraction
    {
        private const double PercentPerUnit = 100.0;
        private const double Tolerance = 1e-4;

        public static int ToPercent(double fraction, string fieldName)
        {
            if (double.IsNaN(fraction) || double.IsInfinity(fraction))
                throw new ArgumentException($"'{fieldName}' no es un número válido.");
            if (fraction < 0)
                throw new ArgumentException($"'{fieldName}' no puede ser negativo (vale {fraction}).");

            double scaled = fraction * PercentPerUnit;
            double rounded = Math.Round(scaled, MidpointRounding.AwayFromZero);
            if (Math.Abs(scaled - rounded) > Tolerance)
                throw new ArgumentException($"'{fieldName}' debe tener a lo sumo dos decimales, por ejemplo 0,8 o 2,5 (vale {fraction}).");
            return (int)rounded;
        }
    }
}
