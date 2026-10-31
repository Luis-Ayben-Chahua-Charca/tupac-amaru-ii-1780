using System;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Presentation.CameraRig
{
    /// <summary>
    /// Estado y reglas de la cámara RTS, sin <c>UnityEngine</c> (11_TDD §6.20): foco en el suelo, zoom por
    /// altura con la inclinación suavizada (más cerca = más baja), desplazamiento con WASD y arrastre
    /// relativos al giro, límites del mapa y giro en pasos de 60° alrededor del foco. El giro se guarda como
    /// un número entero de pasos, así que seis pasos vuelven exactos a la orientación inicial. Si
    /// <c>RotationSeconds</c> es mayor que cero, la vista gira con suavidad hasta el paso de destino
    /// (<see cref="Tick"/>); el paso lógico cambia al instante y la orientación visual lo alcanza después.
    /// El controlador solo lee la entrada, llama a este modelo y coloca el rig con <see cref="Pose"/>.
    /// </summary>
    public sealed class RtsCameraModel
    {
        private const float StepDegrees = 60f;
        private const int StepsPerTurn = 6;

        private readonly RtsCameraParameters _parameters;
        private readonly PlaneBounds _bounds;
        private float _focusX;
        private float _focusZ;
        private float _zoom = 1f;
        private int _rotationStep;
        private int _targetUnwrappedSteps;
        private float _visualYaw;

        // Con la exponencial, el giro llega al 99 % en RotationSeconds (e^-5 ≈ 0,7 %).
        private const float SettleFactor = 5f;
        private const float SnapDegrees = 0.01f;

        /// <summary>Zoom normalizado: 0 = lo más cerca, 1 = lo más lejos. Empieza lejos.</summary>
        public float Zoom => _zoom;

        /// <summary>Paso de giro de destino, de 0 a 5 (cada uno son 60°).</summary>
        public int RotationStep => _rotationStep;

        /// <summary>Verdadero mientras la orientación visual aún no llega al paso de destino.</summary>
        public bool IsRotating => _visualYaw != _targetUnwrappedSteps * StepDegrees;

        public RtsCameraModel(RtsCameraParameters parameters, PlaneBounds bounds, PlanePoint initialFocus)
        {
            _parameters = parameters ?? throw new ArgumentNullException(nameof(parameters));
            _bounds = bounds;
            _focusX = bounds.ClampX(initialFocus.X);
            _focusZ = bounds.ClampZ(initialFocus.Z);
        }

        public CameraPose Pose
        {
            get
            {
                float height = Height();
                float pitch = Lerp(_parameters.PitchNearDegrees, _parameters.PitchFarDegrees, _zoom);
                ForwardAndRight(out double fx, out double fz, out _, out _);

                double groundDistance = height / Math.Tan(pitch * Math.PI / 180.0);
                var ground = new PlanePoint((float)(_focusX - fx * groundDistance), (float)(_focusZ - fz * groundDistance));
                return new CameraPose(new PlanePoint(_focusX, _focusZ), NormalizedYaw(), pitch, height, ground);
            }
        }

        /// <summary>Acerca con valores positivos (rueda hacia arriba) y aleja con negativos; se acota a 0..1.</summary>
        public void ZoomIn(float notches)
        {
            _zoom = Clamp01(_zoom - notches * _parameters.ZoomPerNotch);
        }

        /// <summary>
        /// Desplaza el foco con WASD durante <paramref name="seconds"/>. <paramref name="right"/> y
        /// <paramref name="forward"/> van de −1 a 1 y son relativos al giro. La velocidad baja al acercar el zoom.
        /// </summary>
        public void Pan(float right, float forward, float seconds)
        {
            double length = Math.Sqrt((double)right * right + (double)forward * forward);
            if (length > 1.0)
            {
                right = (float)(right / length);
                forward = (float)(forward / length);
            }
            float distance = _parameters.PanSpeed * (Height() / _parameters.HeightMax) * seconds;
            MoveFocus(right * distance, forward * distance);
        }

        /// <summary>
        /// Arrastre con el botón central: el mapa sigue al ratón, así que el foco se mueve en sentido
        /// contrario. <paramref name="screenDx"/> y <paramref name="screenDy"/> son píxeles (dy positivo = arriba).
        /// </summary>
        public void Drag(float screenDx, float screenDy)
        {
            float metersPerPixel = _parameters.DragSensitivity * Height();
            MoveFocus(-screenDx * metersPerPixel, -screenDy * metersPerPixel);
        }

        /// <summary>
        /// Centra el foco en un punto del suelo (p. ej. la unidad que eligió <c>Tab</c>). El foco no sale de los límites del mapa: una unidad
        /// en la esquina deja el foco en el borde, lo más cerca posible de ella.
        /// </summary>
        public void FocusOn(PlanePoint target)
        {
            _focusX = _bounds.ClampX(target.X);
            _focusZ = _bounds.ClampZ(target.Z);
        }

        /// <summary>Gira la cámara <paramref name="steps"/> pasos de 60° (positivo = horario visto desde arriba).</summary>
        public void Rotate(int steps)
        {
            _rotationStep = ((_rotationStep + steps) % StepsPerTurn + StepsPerTurn) % StepsPerTurn;
            _targetUnwrappedSteps += steps;
            if (_parameters.RotationSeconds <= 0f) SettleRotation();
        }

        /// <summary>
        /// Avanza el giro suave <paramref name="seconds"/>: la orientación visual se acerca al paso de destino
        /// con una curva que frena al llegar y termina exacta en un múltiplo de 60°. Sin efecto si no gira.
        /// </summary>
        public void Tick(float seconds)
        {
            if (!IsRotating) return;

            float target = _targetUnwrappedSteps * StepDegrees;
            float rate = SettleFactor / _parameters.RotationSeconds;
            _visualYaw += (target - _visualYaw) * (1f - (float)Math.Exp(-rate * seconds));
            if (Math.Abs(target - _visualYaw) < SnapDegrees) SettleRotation();
        }

        /// <summary>Deja la orientación visual exacta en el paso de destino y reinicia el conteo para que no crezca.</summary>
        private void SettleRotation()
        {
            _targetUnwrappedSteps = _rotationStep;
            _visualYaw = _rotationStep * StepDegrees;
        }

        /// <summary>Giro visual en [0, 360): el mismo ángulo que ve la cámara, sin dar vueltas de más.</summary>
        private float NormalizedYaw()
        {
            float yaw = _visualYaw % 360f;
            return yaw < 0f ? yaw + 360f : yaw;
        }

        private float Height() => Lerp(_parameters.HeightMin, _parameters.HeightMax, _zoom);

        private void MoveFocus(float rightMeters, float forwardMeters)
        {
            ForwardAndRight(out double fx, out double fz, out double rx, out double rz);
            _focusX = _bounds.ClampX((float)(_focusX + rx * rightMeters + fx * forwardMeters));
            _focusZ = _bounds.ClampZ((float)(_focusZ + rz * rightMeters + fz * forwardMeters));
        }

        /// <summary>Con giro 0° la cámara mira al norte (+Z) y la derecha es el este (+X).</summary>
        private void ForwardAndRight(out double fx, out double fz, out double rx, out double rz)
        {
            double yaw = NormalizedYaw() * Math.PI / 180.0;
            fx = Math.Sin(yaw);
            fz = Math.Cos(yaw);
            rx = Math.Cos(yaw);
            rz = -Math.Sin(yaw);
        }

        private static float Lerp(float a, float b, float t) => a + (b - a) * t;

        private static float Clamp01(float value) => value < 0f ? 0f : (value > 1f ? 1f : value);
    }
}
