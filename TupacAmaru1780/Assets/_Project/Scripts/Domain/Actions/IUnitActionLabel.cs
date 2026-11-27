using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Una acción cuyo nombre cambia según el estado de la unidad (Trabajar ⇄ Dejar el trabajo, #9). Las demás usan
    /// <see cref="ActionTextKeys.NameOf"/>.
    /// </summary>
    public interface IUnitActionLabel
    {
        /// <summary>Clave del nombre para esta unidad ahora.</summary>
        string NameKeyFor(Unit unit);
    }
}
