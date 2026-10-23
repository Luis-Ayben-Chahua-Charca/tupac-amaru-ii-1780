using TupacAmaru.Domain.Map;
using UnityEditor;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// Escribe un <see cref="TileSpec"/> en la propiedad serializada de <c>MapDefinition</c>. La ventana trabaja con una
    /// copia en memoria y solo escribe las casillas que cambian; <c>SerializedObject</c> registra el <c>Undo</c>
    /// sin añadir setters públicos al ScriptableObject (decisión 22-10).
    /// </summary>
    internal static class SerializedTileWriter
    {
        public static void Write(SerializedProperty tile, TileSpec spec)
        {
            tile.FindPropertyRelative("Terrain").stringValue = spec.Terrain ?? string.Empty;
            tile.FindPropertyRelative("Relief").enumValueIndex = (int)spec.Relief;
            tile.FindPropertyRelative("Cover").enumValueIndex = (int)spec.Cover;
            tile.FindPropertyRelative("WoodStockQuarters").intValue = spec.WoodStockQuarters;
            tile.FindPropertyRelative("ResourceId").stringValue = spec.ResourceId ?? string.Empty;
            tile.FindPropertyRelative("Road").enumValueIndex = (int)spec.Road;
            tile.FindPropertyRelative("RiverBits").intValue = spec.RiverBits;
            tile.FindPropertyRelative("DefenseBonus").intValue = spec.DefenseBonus;
            tile.FindPropertyRelative("SettlementId").stringValue = spec.SettlementId ?? string.Empty;
            tile.FindPropertyRelative("Zone").enumValueIndex = (int)spec.Zone;
            tile.FindPropertyRelative("BuildingId").stringValue = spec.BuildingId ?? string.Empty;
        }

        public static bool Same(TileSpec a, TileSpec b) =>
            a.Terrain == b.Terrain && a.Relief == b.Relief && a.Cover == b.Cover
            && a.WoodStockQuarters == b.WoodStockQuarters && a.ResourceId == b.ResourceId && a.Road == b.Road
            && a.RiverBits == b.RiverBits && a.DefenseBonus == b.DefenseBonus && a.SettlementId == b.SettlementId
            && a.Zone == b.Zone && a.BuildingId == b.BuildingId;
    }
}
