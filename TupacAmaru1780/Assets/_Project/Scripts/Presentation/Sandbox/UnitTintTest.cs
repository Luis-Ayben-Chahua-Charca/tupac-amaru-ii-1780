using UnityEngine;

namespace TupacAmaru.Presentation.Sandbox
{
    /// <summary>
    /// Prueba de arte (solo Sandbox) del tinte de una unidad humana, según el contrato de ranuras de
    /// 07 §6.3 (decisión 24-10 y 25-10): el cuerpo tiene 3 ranuras (0 estática, 1 bando, 2 profesión) y
    /// el poncho tiene una (bando). Con poncho, el poncho lleva el color de bando y la camisa pasa a
    /// blanca; sin poncho, la camisa lleva el color de bando. Colócalo en la raíz del «Visual» de la
    /// unidad. No usa lógica de juego: es solo para ver el resultado antes de que exista UnitView.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class UnitTintTest : MonoBehaviour
    {
        private const int BodyBandoSlot = 1;
        private const int BodyProfessionSlot = 2;
        private const int PonchoBandoSlot = 0;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [Header("Colores de prueba (07 §3: Terracota rebeldes, Índigo realistas)")]
        [SerializeField] private Color _bando = new Color(0.647f, 0.325f, 0.227f, 1f);
        [SerializeField] private Color _profesion = new Color(0.557f, 0.651f, 0.392f, 1f);

        [Header("Poncho (se activa por el equipamiento; aquí, a mano)")]
        [SerializeField] private bool _conPoncho;
        [Tooltip("Hijo «poncho» del FBX. Si queda vacío se busca por nombre.")]
        [SerializeField] private GameObject _poncho;

        private MaterialPropertyBlock _block;

        private void OnEnable() => Apply();

        private void OnValidate()
        {
            // Unity no permite GameObject.SetActive dentro de OnValidate (aviso «SendMessage cannot be
            // called during Awake, CheckConsistency, or OnValidate»): se aplica un instante después.
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                {
                    Apply();
                }
            };
#endif
        }

        private void OnDisable()
        {
            foreach (SkinnedMeshRenderer smr in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                for (int i = 0; i < smr.sharedMaterials.Length; i++)
                {
                    smr.SetPropertyBlock(null, i);
                }
            }
        }

        private GameObject FindPoncho()
        {
            if (_poncho != null)
            {
                return _poncho;
            }

            foreach (Transform child in GetComponentsInChildren<Transform>(true))
            {
                if (child.name.ToLowerInvariant().Contains("poncho"))
                {
                    return child.gameObject;
                }
            }

            return null;
        }

        private void Apply()
        {
            if (_block == null)
            {
                _block = new MaterialPropertyBlock();
            }

            GameObject poncho = FindPoncho();
            if (poncho != null)
            {
                poncho.SetActive(_conPoncho);
            }

            foreach (SkinnedMeshRenderer smr in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                bool isPoncho = poncho != null && smr.gameObject == poncho;
                if (isPoncho)
                {
                    Paint(smr, PonchoBandoSlot, _bando);
                    continue;
                }

                // Cuerpo: con poncho la camisa es blanca; sin poncho lleva el color de bando.
                Paint(smr, BodyBandoSlot, _conPoncho ? Color.white : _bando);
                Paint(smr, BodyProfessionSlot, _profesion);
            }
        }

        private void Paint(Renderer target, int slot, Color color)
        {
            if (slot >= target.sharedMaterials.Length)
            {
                return;
            }

            target.GetPropertyBlock(_block, slot);
            _block.SetColor(BaseColorId, color);
            target.SetPropertyBlock(_block, slot);
        }
    }
}
