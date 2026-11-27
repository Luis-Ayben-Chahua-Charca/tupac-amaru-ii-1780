using TupacAmaru.Data.Buildings;
using TupacAmaru.Domain.Grid;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Vista de un edificio del mapa: componente del prefab del edificio, que <see cref="TileView"/> instancia en el
    /// <c>anchor_center</c> de su casilla mirando a +Z (#49, decisión del humano, 26-11). En #49 solo conoce su definición, su
    /// casilla y sus anclajes; en S3/S4 recibe el hijo Activo, la ranura de alineación y la captura (11_TDD, Vistas). Solo lee
    /// datos; nunca modifica el estado de juego.
    /// </summary>
    public sealed class BuildingView : MonoBehaviour
    {
        public BuildingDefinition Definition { get; private set; }
        public HexCoord Coord { get; private set; }

        public void Initialize(BuildingDefinition definition, HexCoord coord)
        {
            Definition = definition;
            Coord = coord;
            gameObject.name = $"Building_{definition.Id}";
        }

        /// <summary>Anclaje del modelo del edificio por nombre (p. ej. <c>anchor_crop_01</c>), o <c>null</c> si no lo tiene.</summary>
        public Transform FindAnchor(string anchorName)
        {
            foreach (Transform child in GetComponentsInChildren<Transform>())
                if (child.name == anchorName) return child;
            return null;
        }
    }
}
