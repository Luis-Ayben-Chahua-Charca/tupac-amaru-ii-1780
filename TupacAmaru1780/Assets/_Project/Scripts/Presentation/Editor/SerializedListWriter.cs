using TupacAmaru.Domain.Map;
using UnityEditor;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// Escribe las listas de pueblos y de posiciones iniciales en las propiedades serializadas de <c>MapDefinition</c>.
    /// Igual que <see cref="SerializedTileWriter"/>: <c>SerializedObject</c> registra el <c>Undo</c> sin setters públicos
    /// en el ScriptableObject. El llamador hace <c>ApplyModifiedProperties</c>, así varias escrituras son un solo paso de Undo.
    /// </summary>
    internal static class SerializedListWriter
    {
        public static void WriteSettlements(SerializedObject serialized, SettlementSpec[] settlements)
        {
            SerializedProperty list = serialized.FindProperty("_settlements");
            list.arraySize = settlements.Length;
            for (int i = 0; i < settlements.Length; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("Id").stringValue = settlements[i].Id ?? string.Empty;
                element.FindPropertyRelative("NameKey").stringValue = settlements[i].NameKey ?? string.Empty;
                element.FindPropertyRelative("IsIndestructible").boolValue = settlements[i].IsIndestructible;
                element.FindPropertyRelative("NeutralQuota").intValue = settlements[i].NeutralQuota;
                element.FindPropertyRelative("IsSupplyBase").boolValue = settlements[i].IsSupplyBase;
                element.FindPropertyRelative("InitialControl").enumValueIndex = (int)settlements[i].InitialControl;
            }
        }

        public static void WriteSpawns(SerializedObject serialized, SpawnSpec[] spawns)
        {
            SerializedProperty list = serialized.FindProperty("_spawns");
            list.arraySize = spawns.Length;
            for (int i = 0; i < spawns.Length; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("Side").enumValueIndex = (int)spawns[i].Side;
                element.FindPropertyRelative("UnitId").stringValue = spawns[i].UnitId ?? string.Empty;
                element.FindPropertyRelative("Col").intValue = spawns[i].Col;
                element.FindPropertyRelative("Row").intValue = spawns[i].Row;
            }
        }
    }
}
