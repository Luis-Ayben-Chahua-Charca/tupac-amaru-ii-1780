using System.Collections.Generic;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Quién conoce los límites de las unidades vivas en la vista (<c>UnitViews</c>). El picking los lee en cada consulta,
    /// así siempre ve la posición actual, también mientras una unidad camina.
    /// </summary>
    public interface IUnitBoundsSource
    {
        IReadOnlyList<UnitBounds> Bounds { get; }
    }
}
