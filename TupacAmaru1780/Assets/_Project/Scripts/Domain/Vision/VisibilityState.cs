namespace TupacAmaru.Domain.Vision
{
    /// <summary>
    /// Estado de una casilla en la niebla de un bando (01_GDD §7.4): nunca vista, vista antes (se recuerda su último estado)
    /// o a la vista ahora.
    /// </summary>
    public enum VisibilityState
    {
        Unexplored = 0,
        Explored = 1,
        Visible = 2
    }
}
