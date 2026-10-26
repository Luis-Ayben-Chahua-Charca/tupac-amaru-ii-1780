using System;
using NUnit.Framework;
using TupacAmaru.Presentation.Motion;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Ritmo de la animación al caminar (07 §5.3, decisión 25-10, TC-3D-17):
    /// <c>Animator.speed = unitMoveSpeed ÷ (walkSpeed × unitVisualScale)</c>, con tope 2,0; parado = 1.
    /// Los valores de los casos son los de 07 §5.2 y §5.3: 1,6 m/s, escala 0,5, referencia 1,6 m/s, tope 2,0.
    /// </summary>
    public class UnitMotionTests
    {
        private const float MoveSpeed = 1.6f;     // 07 §5.3: unitMoveSpeed inicial
        private const float WalkSpeed = 1.6f;     // 07 §5.3: humanWalkSpeed a escala 1,0
        private const float Scale = 0.5f;         // 07 §5.2: unitVisualScale provisional
        private const float Cap = 2f;             // 07 §5.3: tope del Animator.speed

        [Test]
        public void AnimatorSpeed_ConLosValoresDelMVP_DaElTope() // 07 §5.3: con 1,6 m/s y escala 0,5 da justo 2,0
        {
            Assert.AreEqual(2f, UnitMotion.AnimatorSpeed(MoveSpeed, WalkSpeed, Scale, Cap), 1e-5f);
        }

        [Test]
        public void AnimatorSpeed_AEscalaUno_VaALaVelocidadDelClip()
        {
            Assert.AreEqual(1f, UnitMotion.AnimatorSpeed(MoveSpeed, WalkSpeed, 1f, Cap), 1e-5f);
        }

        [Test]
        public void AnimatorSpeed_MasLentoQueElTope_EsProporcional()
        {
            // 1,0 ÷ (1,6 × 0,5) = 1,25
            Assert.AreEqual(1.25f, UnitMotion.AnimatorSpeed(1f, WalkSpeed, Scale, Cap), 1e-5f);
        }

        [Test]
        public void AnimatorSpeed_PorEncimaDelTope_SeLimita() // TC-3D-17: se acepta un leve patinaje
        {
            Assert.AreEqual(2f, UnitMotion.AnimatorSpeed(3.2f, WalkSpeed, Scale, Cap), 1e-5f);
        }

        [Test]
        public void AnimatorSpeed_Parado_EsUno() // TC-3D-17: parado, Speed = 0 y Animator.speed = 1
        {
            Assert.AreEqual(1f, UnitMotion.AnimatorSpeed(0f, WalkSpeed, Scale, Cap), 1e-5f);
        }

        [Test]
        public void AnimatorSpeed_PorDebajoDelTope_SinPatinaje() // el pie avanza lo que recorre la unidad
        {
            const float speed = 1.2f;
            float animatorSpeed = UnitMotion.AnimatorSpeed(speed, WalkSpeed, Scale, Cap);

            // Metros que cubre el ciclo del clip a esa velocidad, a la escala del Visual = metros que avanza la unidad.
            Assert.AreEqual(speed, animatorSpeed * WalkSpeed * Scale, 1e-5f);
        }

        [Test]
        public void IsMoving_DistingueQuietaDeEnMarcha()
        {
            Assert.IsFalse(UnitMotion.IsMoving(0f));
            Assert.IsTrue(UnitMotion.IsMoving(1.6f));
        }

        [TestCase(0f, 0.5f, 2f)]
        [TestCase(-1f, 0.5f, 2f)]
        public void AnimatorSpeed_ReferenciaInvalida_LanzaExcepcion(float walkSpeed, float scale, float cap)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => UnitMotion.AnimatorSpeed(1f, walkSpeed, scale, cap));
        }

        [Test]
        public void AnimatorSpeed_EscalaOTopeInvalidos_LanzaExcepcion()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => UnitMotion.AnimatorSpeed(1f, WalkSpeed, 0f, Cap));
            Assert.Throws<ArgumentOutOfRangeException>(() => UnitMotion.AnimatorSpeed(1f, WalkSpeed, Scale, 0f));
        }
    }
}
