namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Pelaje del caballo (#34; decisión del Planificador, 29-11): cuál de los prefabs de la lista usa cada caballo es solo variedad, sin
    /// efecto en las reglas. Se elige de forma estable por el id del caballo, para que el mismo caballo se vea igual toda la partida.
    /// C# puro.
    /// </summary>
    public static class HorseCoat
    {
        /// <summary>Índice en una lista de <paramref name="count"/> prefabs: id módulo la cantidad; −1 si la lista está vacía.</summary>
        public static int IndexFor(int horseId, int count)
        {
            if (count <= 0) return -1;
            int index = horseId % count;
            return index < 0 ? index + count : index;
        }
    }
}
