using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Calendario de prueba con los hitos de 03_Balance §3 y 11_TDD §6.2. Los ids son de prueba (el Dominio no conoce ids de contenido:
    /// llegan por datos). Fracciones en centésimas de fase: 100 = una fase.
    /// </summary>
    public static class TestCalendarBuilder
    {
        public const string Intimation = "h_intimacion"; // 03 §3: fracción 0
        public const string Letters = "h_cartas";        // 03 §3: fracción 1, avisos 0,8 y 0,9
        public const string Troops = "h_tropas";         // 03 §3: fracción 2
        public const string Reinforcement = "h_llegada"; // 03 §3: fracción 2,5
        public const string End = "h_fin";               // 03 §3: fracción 3

        public const string AviseA = "aviso_a"; // clave del aviso en 0,8 (04_Guion: E-01a)
        public const string AviseB = "aviso_b"; // clave del aviso en 0,9 (04_Guion: E-01b)

        public static CalendarEventRules[] Events() => new[]
        {
            new CalendarEventRules(Intimation, 0, new int[0], new string[0], "texto_intimacion"),
            new CalendarEventRules(Letters, 100, new[] { 80, 90 }, new[] { AviseA, AviseB }, "texto_cartas"),
            new CalendarEventRules(Troops, 200, new int[0], new string[0], "texto_tropas"),
            new CalendarEventRules(Reinforcement, 250, new int[0], new string[0], "texto_llegada"),
            new CalendarEventRules(End, 300, new int[0], new string[0], "texto_fin")
        };

        /// <summary>Reglas con L turnos por fase y tres fases (03_Balance §3: L = 20, probar 15).</summary>
        public static CalendarRules Rules(int turnsPerPhase) => new CalendarRules(turnsPerPhase, 3, Events());

        public static Calendar Calendar(int turnsPerPhase) => new Calendar(Rules(turnsPerPhase));
    }
}
