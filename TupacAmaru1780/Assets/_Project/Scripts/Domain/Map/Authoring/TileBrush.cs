using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map.Authoring
{
    /// <summary>
    /// Qué pinta un pincel: una sola capa de la casilla y su valor. Los pinceles de río y de Plaza de Armas no
    /// son de capa: tienen sus propias funciones en <see cref="MapSpecEditing"/>.
    /// </summary>
    public readonly struct TileBrush
    {
        public BrushLayer Layer { get; }
        public string TerrainId { get; }
        public Relief Relief { get; }
        public CoverType Cover { get; }
        public int WoodStockQuarters { get; }
        public string ResourceId { get; }
        public RoadLevel Road { get; }
        public int DefenseBonus { get; }

        private TileBrush(
            BrushLayer layer, string terrainId, Relief relief, CoverType cover, int woodStockQuarters, string resourceId, RoadLevel road,
            int defenseBonus = 0)
        {
            Layer = layer;
            TerrainId = terrainId;
            Relief = relief;
            Cover = cover;
            WoodStockQuarters = woodStockQuarters;
            ResourceId = resourceId;
            Road = road;
            DefenseBonus = defenseBonus;
        }

        public static TileBrush ForTerrain(string terrainId)
        {
            if (string.IsNullOrEmpty(terrainId))
                throw new ArgumentException("El pincel de terreno necesita un id.", nameof(terrainId));
            return new TileBrush(BrushLayer.Terrain, terrainId, default, default, 0, null, default);
        }

        public static TileBrush ForRelief(Relief relief) =>
            new TileBrush(BrushLayer.Relief, null, relief, default, 0, null, default);

        /// <summary>Cobertura y su stock de madera en cuartos (<c>Fixed4.Quarters</c>); sin cobertura el stock es 0.</summary>
        public static TileBrush ForCover(CoverType cover, int woodStockQuarters)
        {
            if (woodStockQuarters < 0)
                throw new ArgumentOutOfRangeException(nameof(woodStockQuarters), "El stock de madera no puede ser negativo.");
            return new TileBrush(BrushLayer.Cover, null, default, cover, cover == CoverType.None ? 0 : woodStockQuarters, null, default);
        }

        /// <summary>Recurso de la casilla; <c>null</c> o vacío borra el recurso.</summary>
        public static TileBrush ForResource(string resourceId) =>
            new TileBrush(BrushLayer.Resource, null, default, default, 0, resourceId ?? string.Empty, default);

        /// <summary>Nivel de camino; <see cref="RoadLevel.None"/> borra el camino.</summary>
        public static TileBrush ForRoad(RoadLevel road) =>
            new TileBrush(BrushLayer.Road, null, default, default, 0, null, road);

        /// <summary>
        /// Fortificación de la casilla (<c>Tile.DefenseBonus</c>); 0 la borra. El valor lo elige quien pinta
        /// (Cusco +2, Sacsayhuamán +3, 03_Balance §9): el pincel no pone ninguno por su cuenta.
        /// </summary>
        public static TileBrush ForDefenseBonus(int defenseBonus)
        {
            if (defenseBonus < 0)
                throw new ArgumentOutOfRangeException(nameof(defenseBonus), "La fortificación no puede ser negativa.");
            return new TileBrush(BrushLayer.Defense, null, default, default, 0, null, default, defenseBonus);
        }
    }
}
