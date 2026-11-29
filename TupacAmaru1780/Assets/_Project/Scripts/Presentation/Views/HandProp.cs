using System;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Pone el prop del equipamiento en la mano de la unidad (#37, decisión del humano, 28-11). Contrato con el arte: la raíz del
    /// prefab <c>PF_Prop_*</c> está en el punto de agarre, a escala 1 y en metros; su hijo <c>Visual</c> ajusta posición y giro en la
    /// mano. El código solo lo cuelga del hueso con posición y giro locales 0 y compensa la escala de importación del rig (los huesos de
    /// Mixamo importan escalados), no <c>unitVisualScale</c>: el prop hereda la escala de la unidad y guarda su proporción con ella
    /// (decisión del humano, 28-11). Sin estado: lo usa <see cref="UnitView"/>.
    /// </summary>
    public static class HandProp
    {
        /// <summary>
        /// Hueso donde va el prop: el del equipamiento (<c>EquipmentDefinition._handBone</c>, #38) si está informado; si no, el de la mano
        /// de <c>UnitVisualSettings</c>, como en #37. Los nombres son datos, nunca del código.
        /// </summary>
        public static string BoneNameFor(string itemBone, string defaultBone) =>
            string.IsNullOrEmpty(itemBone) ? defaultBone : itemBone;

        /// <summary>El hueso con ese nombre dentro de <paramref name="root"/> (búsqueda en profundidad); <c>null</c> si no está.</summary>
        public static Transform FindBone(Transform root, string boneName)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));
            if (string.IsNullOrEmpty(boneName)) return null;
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == boneName) return child;
            return null;
        }

        /// <summary>
        /// Instancia <paramref name="prefab"/> como hijo de <paramref name="bone"/>, en local 0. Compensa la escala del hueso respecto de
        /// <paramref name="visualRoot"/> (el hijo <c>Visual</c> de la unidad, que lleva <c>unitVisualScale</c>): el prop mide en el mundo
        /// lo que su prefab por la escala del Visual.
        /// </summary>
        public static GameObject Attach(Transform bone, GameObject prefab, Transform visualRoot)
        {
            if (bone == null) throw new ArgumentNullException(nameof(bone));
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));
            if (visualRoot == null) throw new ArgumentNullException(nameof(visualRoot));

            GameObject instance = UnityEngine.Object.Instantiate(prefab, bone, false);
            instance.name = prefab.name;
            Transform t = instance.transform;
            t.localPosition = Vector3.zero;
            t.localRotation = Quaternion.identity;
            Vector3 boneWorld = bone.lossyScale;
            Vector3 visualWorld = visualRoot.lossyScale;
            // Solo la escala de importación del rig: la del hueso dentro del Visual.
            var boneScale = new Vector3(
                Divide(boneWorld.x, visualWorld.x), Divide(boneWorld.y, visualWorld.y), Divide(boneWorld.z, visualWorld.z));
            Vector3 baseScale = prefab.transform.localScale;
            t.localScale = new Vector3(Divide(baseScale.x, boneScale.x), Divide(baseScale.y, boneScale.y), Divide(baseScale.z, boneScale.z));
            return instance;
        }

        /// <summary>Quita el prop: lo saca de la jerarquía al momento (para que no cuente en los renderers) y lo destruye.</summary>
        public static void Remove(GameObject prop)
        {
            if (prop == null) return;
            prop.transform.SetParent(null, false);
            if (Application.isPlaying) UnityEngine.Object.Destroy(prop);
            else UnityEngine.Object.DestroyImmediate(prop);
        }

        private static float Divide(float value, float by) => Mathf.Abs(by) > 1e-6f ? value / by : value;
    }
}
