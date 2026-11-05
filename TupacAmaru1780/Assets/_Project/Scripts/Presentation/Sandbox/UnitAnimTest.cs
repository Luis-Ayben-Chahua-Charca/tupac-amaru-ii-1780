using UnityEngine;

namespace TupacAmaru.Presentation.Sandbox
{
    /// <summary>
    /// Prueba de arte (solo Sandbox) de idle y walk con AC_Humano. Colócalo en el hijo «Visual» (el que
    /// lleva el Animator y el FBX del comunero) y mueve los controles en Play. Aplica la regla de ritmo
    /// de 07 §5.3 (decisión 25-10): Animator.speed = unitMoveSpeed ÷ (walkSpeed × unitVisualScale), con
    /// tope de 2,0. No usa lógica de juego: los valores reales los dará un dato de Presentación en US-05.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UnitAnimTest : MonoBehaviour
    {
        private const float MaxAnimatorSpeed = 2f;

        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int IdleVariantId = Animator.StringToHash("IdleVariant");

        [SerializeField] private Animator _animator;

        [Header("Escala (07 §5.2: rango 0,5–1,0; provisional 0,5)")]
        [SerializeField, Range(0.5f, 1f)] private float _unitVisualScale = 0.5f;

        [Header("Ritmo (07 §5.3)")]
        [Tooltip("Velocidad de referencia del clip walk a escala 1,0 (m/s).")]
        [SerializeField] private float _walkSpeed = 1.6f;
        [Tooltip("Velocidad de la unidad en el mundo (m/s). 0 = quieta (idle).")]
        [SerializeField, Range(0f, 3f)] private float _unitMoveSpeed = 1.6f;

        [Header("Reposo")]
        [Tooltip("0 = idle, 1 = idle_b.")]
        [SerializeField, Range(0, 1)] private int _idleVariant;

        private void Reset() => _animator = GetComponentInChildren<Animator>();

        private void Update()
        {
            if (_animator == null)
            {
                return;
            }

            transform.localScale = Vector3.one * _unitVisualScale;

            bool moving = _unitMoveSpeed > 0.01f;
            _animator.SetFloat(SpeedId, _unitMoveSpeed);
            _animator.SetInteger(IdleVariantId, _idleVariant);

            // Solo el walk se acelera o frena para no patinar; el reposo va a velocidad normal.
            float ratio = _unitMoveSpeed / (_walkSpeed * _unitVisualScale);
            _animator.speed = moving ? Mathf.Min(ratio, MaxAnimatorSpeed) : 1f;
        }
    }
}
