namespace TupacAmaru.Domain.Text
{
    /// <summary>
    /// Resuelve una clave de texto (más sus parámetros) al texto que ve el jugador (11_TDD §6.18, 04_Guion §12). El código del juego solo
    /// transporta claves; esta interfaz es el único camino hacia el texto. El catálogo en ejecución es <c>TextCatalog</c> (Data).
    /// </summary>
    public interface ITextProvider
    {
        /// <summary>La clave existe en el catálogo.</summary>
        bool Contains(string key);

        /// <summary>
        /// El texto de la clave con <c>{nombre}</c> sustituido por los parámetros. Una clave que falta devuelve <c>⟦clave⟧</c> (también en
        /// la build, decisión 31-10); nunca lanza ni devuelve vacío.
        /// </summary>
        string Resolve(string key, params TextArg[] args);
    }
}
