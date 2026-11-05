namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Cómo un relieve fija el costo de entrar: <see cref="Add"/> lo suma al del terreno (plano +0, colina +1)
    /// y <see cref="Fixed"/> lo reemplaza (montaña 3). Ver 11_TDD §4.1 y §5.6; 03_Balance §6.1.
    /// </summary>
    public enum MoveMode
    {
        Add,
        Fixed
    }
}
