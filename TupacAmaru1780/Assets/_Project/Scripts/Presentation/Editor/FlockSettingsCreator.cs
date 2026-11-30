using TupacAmaru.Presentation.Config;
using UnityEditor;
using UnityEngine;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// Crea los dos assets de <see cref="FlockSettings"/> de #179 con sus valores [D] (decisión del Planificador, 29-11, Q6):
    /// <c>FlockSettings_Grupo</c> (unidades como grupo) y <c>FlockSettings_Establo</c> (caballos del corral), en
    /// <c>Assets/_Project/Data/Presentation</c>. Si ya existen, no los toca.
    /// </summary>
    public static class FlockSettingsCreator
    {
        private const string Folder = "Assets/_Project/Data/Presentation";

        [MenuItem("Tupac Amaru/Crear FlockSettings (#179)")]
        public static void Create()
        {
            CreateOne("FlockSettings_Grupo", settings => settings.ApplyGroupDefaults());
            CreateOne("FlockSettings_Establo", settings => settings.ApplyStableDefaults());
            AssetDatabase.SaveAssets();
        }

        private static void CreateOne(string assetName, System.Action<FlockSettings> fill)
        {
            string path = $"{Folder}/{assetName}.asset";
            if (AssetDatabase.LoadAssetAtPath<FlockSettings>(path) != null)
            {
                Debug.Log($"FlockSettingsCreator: {path} ya existe; no se cambia.");
                return;
            }

            var settings = ScriptableObject.CreateInstance<FlockSettings>();
            fill(settings);
            AssetDatabase.CreateAsset(settings, path);
            Debug.Log($"FlockSettingsCreator: creado {path}.");
        }
    }
}
