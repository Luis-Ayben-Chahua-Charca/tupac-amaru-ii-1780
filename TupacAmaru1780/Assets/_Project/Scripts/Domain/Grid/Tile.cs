using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Grid
{
    /// <summary>
    /// Casilla por capas (DA-48): terreno, relieve, cobertura, recurso, camino y ríos en aristas.
    /// El "tipo" de casilla es la combinación de capas, no una subclase. No guarda unidades
    /// (una unidad por casilla, I23): las ubica el estado de juego.
    /// Edificio, obra, zona y pueblo se agregan en la capa de mapa. Ver 11_TDD §5.2.
    /// </summary>
    public sealed class Tile
    {
        private string _terrain;

        public HexCoord Coord { get; }

        /// <summary>Id del <c>TerrainDefinition</c>; agregar un terreno nuevo no obliga a tocar esta clase.</summary>
        public string Terrain
        {
            get => _terrain;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("La casilla necesita un terreno.", nameof(value));
                _terrain = value;
            }
        }

        public Relief Relief { get; set; }
        public CoverType Cover { get; set; }

        /// <summary>Madera disponible en el bosque (finita, DA-47).</summary>
        public Fixed4 WoodStock { get; set; }

        public ResourceNode Resource { get; set; }

        /// <summary>Nivel del camino; se cambia con <see cref="RoadNetwork.SetRoad"/> para mantener las máscaras.</summary>
        public RoadLevel Road { get; internal set; }

        /// <summary>Calculada por <see cref="RoadNetwork"/>.</summary>
        public RoadMask RoadMask { get; internal set; }

        /// <summary>Ríos en aristas; se escribe con <see cref="RiverNetwork.SetEdge"/> (simétrica).</summary>
        public RiverMask RiverMask { get; internal set; }

        /// <summary>Fortificación (Cusco +2, Sacsayhuamán +3): viene de los datos del mapa.</summary>
        public int DefenseBonus { get; set; }

        public Tile(HexCoord coord, string terrain)
        {
            Coord = coord;
            Terrain = terrain;
        }
    }
}
