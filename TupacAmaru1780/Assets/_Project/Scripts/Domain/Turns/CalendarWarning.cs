namespace TupacAmaru.Domain.Turns
{
    /// <summary>Un aviso ya resuelto del calendario: el turno en que cae y la clave de su texto (11_TDD §6.2, decisión 29-10).</summary>
    public readonly struct CalendarWarning
    {
        public int Turn { get; }

        public string TextKey { get; }

        public CalendarWarning(int turn, string textKey)
        {
            Turn = turn;
            TextKey = textKey;
        }
    }
}
