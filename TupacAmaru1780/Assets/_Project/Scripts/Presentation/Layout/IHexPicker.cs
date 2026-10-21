using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Convierte un rayo de la cámara en la casilla que toca. Solo entrega la coordenada: las órdenes
    /// siguen pasando por <c>GetAvailableActions</c> o por los comandos (11_TDD §6.20, §6.22).
    /// </summary>
    public interface IHexPicker
    {
        /// <summary>Casilla bajo el rayo, o <c>null</c> si no toca ninguna del mapa.</summary>
        HexCoord? TryPick(Ray3 ray);
    }
}
