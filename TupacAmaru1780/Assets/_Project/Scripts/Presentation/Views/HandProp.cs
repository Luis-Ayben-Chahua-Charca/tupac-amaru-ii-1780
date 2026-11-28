using System;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Pone el prop del equipamiento en la mano de la unidad (#37, decisión del humano, 28-11). Contrato con el arte: la raíz del
    /// prefab <c>PF_Prop_*</c> está en el punto de agarre, a escala 1 y en metros; su hijo <c>Visual</c> ajusta posición y giro en la
    /// mano. El código solo lo cuelga del hueso con posición y giro locales 0 y compensa la escala del rig (los huesos de Mixamo
    /// importan escalados), para que el prop mida en el mundo lo mismo que su prefab. Sin estado: lo usa <see cref="UnitView"/>.
    /// </summary>
    public static class HandProp
    {
        /// <summary>El hueso con ese nombre dentro de <paramref name="root"/> (búsqueda en profundidad); <c>null</c> si no está.</summary>
        public static Transform FindBone(Transform root, string boneName)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));
            if (string.IsNullOrEmpty(boneName)) return null;
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == boneName) return child;
            return null;
        }

        /// <summary>Instancia <paramref name="prefab"/> como hijo de <paramref name="bone"/>, en local 0 y con la escala compensada.</summary>
        public static GameObject Attach(Transform bone, GameObject prefab)
        {
            if (bone == null) throw new ArgumentNullException(nameof(bone));
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));

            GameObject instance = UnityEngine.Object.Instantiate(prefab, bone, false);
            instance.name = prefab.name;
            Transform t = instance.transform;
            t.localPosition = Vector3.zero;
            t.localRotation = Quaternion.identity;
            Vector3 boneScale = bone.lossyScale;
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
