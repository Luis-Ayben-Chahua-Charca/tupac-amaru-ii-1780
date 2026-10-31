using TupacAmaru.Presentation.CameraRig;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TupacAmaru.Presentation.Controllers
{
    /// <summary>
    /// Puente delgado entre la entrada y <see cref="RtsCameraModel"/>: lee WASD, rueda, arrastre con el
    /// botón central y Q/E, llama al modelo y coloca el <c>rig</c> con su pose. La <c>CinemachineCamera</c>
    /// sigue a ese rig (no hay acoplamiento con la API de Cinemachine). Toda la lógica está en el modelo.
    /// Ver 11_TDD §6.20.
    /// </summary>
    public sealed class RtsCameraController : MonoBehaviour
    {
        [Tooltip("Valores de la cámara (CameraSettings.asset).")]
        [SerializeField] private CameraSettings _settings;

        [Tooltip("Transform que sigue la CinemachineCamera. Este controller lo mueve y lo orienta.")]
        [SerializeField] private Transform _rig;

        private RtsCameraModel _model;

        /// <summary>Crea el modelo con los límites del mapa. Lo llama quien carga el mapa (p. ej. el sandbox).</summary>
        public void Configure(PlaneBounds bounds, PlanePoint initialFocus)
        {
            _model = new RtsCameraModel(_settings.ToParameters(), bounds, initialFocus);
            ApplyPose();
        }

        /// <summary>Centra la cámara en un punto del suelo, sin salir de los límites del mapa (<c>Tab</c> sobre una unidad).</summary>
        public void FocusOn(float x, float z)
        {
            if (_model == null) return;
            _model.FocusOn(new PlanePoint(x, z));
            ApplyPose();
        }

        private void Update()
        {
            if (_model == null) return;

            ReadKeyboard();
            ReadMouse();
            _model.Tick(Time.unscaledDeltaTime);
        }

        private void LateUpdate()
        {
            if (_model != null) ApplyPose();
        }

        private void ReadKeyboard()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            float right = Axis(keyboard.dKey.isPressed, keyboard.aKey.isPressed);
            float forward = Axis(keyboard.wKey.isPressed, keyboard.sKey.isPressed);
            if (right != 0f || forward != 0f) _model.Pan(right, forward, Time.unscaledDeltaTime);

            if (keyboard.eKey.wasPressedThisFrame) _model.Rotate(1);
            if (keyboard.qKey.wasPressedThisFrame) _model.Rotate(-1);
        }

        private void ReadMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            // Según la plataforma y el ajuste "Scroll Delta Behavior" del Input System, una muesca vale 1 o 120:
            // se acota a una muesca por lectura (las lecturas fraccionarias de un trackpad escalan proporcionalmente).
            float wheel = Mathf.Clamp(mouse.scroll.ReadValue().y, -1f, 1f);
            if (wheel != 0f) _model.ZoomIn(wheel);

            if (mouse.middleButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                _model.Drag(delta.x, delta.y);
            }
        }

        private void ApplyPose()
        {
            CameraPose pose = _model.Pose;
            _rig.SetPositionAndRotation(
                new Vector3(pose.GroundPosition.X, pose.Height, pose.GroundPosition.Z),
                Quaternion.Euler(pose.PitchDegrees, pose.YawDegrees, 0f));
        }

        private static float Axis(bool positive, bool negative) => (positive ? 1f : 0f) - (negative ? 1f : 0f);
    }
}
