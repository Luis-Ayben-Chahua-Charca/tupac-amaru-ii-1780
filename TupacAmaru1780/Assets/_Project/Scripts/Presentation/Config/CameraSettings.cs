using TupacAmaru.Presentation.CameraRig;
using UnityEngine;

namespace TupacAmaru.Presentation.Config
{
    /// <summary>
    /// Valores de la cámara RTS. Sin valores por defecto en código: el humano los escribe en el .asset a
    /// partir de 07_Biblia_de_Arte §5.4 (ART-P02, #19): inclinación 55°, alturas de zoom 7 y 16 m, y la
    /// inclinación cercana (p. ej. 50°) que se afina en T-01. El FOV (32°) vive en la <c>CinemachineCamera</c>.
    /// Ver 11_TDD §6.20.
    /// </summary>
    [CreateAssetMenu(fileName = "CameraSettings", menuName = "Tupac Amaru/Presentation/Camera Settings")]
    public sealed class CameraSettings : ScriptableObject
    {
        [Header("Zoom por altura")]
        [Tooltip("Altura de la cámara con el zoom más cerca, en metros.")]
        [SerializeField] private float _heightMin;

        [Tooltip("Altura de la cámara con el zoom más lejos, en metros.")]
        [SerializeField] private float _heightMax;

        [Tooltip("Fracción del recorrido del zoom (0..1) que mueve cada muesca de la rueda.")]
        [SerializeField] private float _zoomPerNotch;

        [Header("Inclinación")]
        [Tooltip("Inclinación con la cámara más cerca (algo más baja), en grados.")]
        [SerializeField] private float _pitchNearDegrees;

        [Tooltip("Inclinación con la cámara más lejos, en grados.")]
        [SerializeField] private float _pitchFarDegrees;

        [Tooltip("Segundos que tarda en asentarse el giro de Q/E. 0 = giro instantáneo.")]
        [SerializeField] private float _rotationSeconds;

        [Header("Desplazamiento")]
        [Tooltip("Velocidad con WASD a la altura máxima, en metros por segundo.")]
        [SerializeField] private float _panSpeed;

        [Tooltip("Metros que se desplaza el foco por píxel arrastrado y por metro de altura.")]
        [SerializeField] private float _dragSensitivity;

        /// <summary>Convierte el asset en el objeto inmutable que usa <see cref="RtsCameraModel"/>; falla si falta algún valor.</summary>
        public RtsCameraParameters ToParameters() => new RtsCameraParameters(
            _heightMin, _heightMax, _pitchNearDegrees, _pitchFarDegrees, _panSpeed, _dragSensitivity, _zoomPerNotch,
            _rotationSeconds);
    }
}
