using System;

namespace TupacAmaru.Presentation.Motion
{
    /// <summary>
    /// Ritmo visual de una unidad que camina (07 §5.3, decisión 25-10): el ritmo del juego no depende de la animación,
    /// así que se acelera o frena el clip <c>walk</c> para que los pies no patinen:
    /// <c>Animator.speed = unitMoveSpeed ÷ (walkSpeed × unitVisualScale)</c>, con tope. Parado vale 1. Es geometría pura,
    /// sin <c>UnityEngine</c>; los valores salen de datos (<c>UnitVisualSettings</c> y el <c>Visual</c> del prefab).
    /// </summary>
    public static class UnitMotion
    {
        // Por debajo de esta velocidad (m/s) la unidad se considera quieta y se queda en reposo.
        private const float MovingThreshold = 0.01f;

        /// <summary>Verdadero si la velocidad (m/s) es la de una unidad en marcha y no la de una quieta.</summary>
        public static bool IsMoving(float unitMoveSpeed) => unitMoveSpeed > MovingThreshold;

        /// <param name="unitMoveSpeed">Velocidad de la unidad en el mundo (m/s); 0 = quieta.</param>
        /// <param name="walkReferenceSpeed">Velocidad del clip a escala 1,0 (m/s); propiedad del clip, no de la unidad.</param>
        /// <param name="visualScale">Escala local del hijo <c>Visual</c> del prefab.</param>
        /// <param name="maxAnimatorSpeed">Tope del <c>Animator.speed</c>; sobre él se acepta un leve patinaje.</param>
        public static float AnimatorSpeed(float unitMoveSpeed, float walkReferenceSpeed, float visualScale, float maxAnimatorSpeed)
        {
            if (walkReferenceSpeed <= 0f)
                throw new ArgumentOutOfRangeException(nameof(walkReferenceSpeed), "La velocidad del clip debe ser mayor que cero.");
            if (visualScale <= 0f)
                throw new ArgumentOutOfRangeException(nameof(visualScale), "La escala del Visual debe ser mayor que cero.");
            if (maxAnimatorSpeed <= 0f)
                throw new ArgumentOutOfRangeException(nameof(maxAnimatorSpeed), "El tope del Animator.speed debe ser mayor que cero.");

            if (!IsMoving(unitMoveSpeed)) return 1f;
            return Math.Min(unitMoveSpeed / (walkReferenceSpeed * visualScale), maxAnimatorSpeed);
        }
    }
}
