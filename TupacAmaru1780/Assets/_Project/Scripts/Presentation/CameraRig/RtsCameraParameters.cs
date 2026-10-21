using System;

namespace TupacAmaru.Presentation.CameraRig
{
    /// <summary>
    /// Valores de la cámara RTS como objeto inmutable puro. Los pone el humano en el asset
    /// <c>CameraSettings</c> (sin valores por defecto en código); referencia: 07_Biblia_de_Arte §5.4.
    /// </summary>
    public sealed class RtsCameraParameters
    {
        /// <summary>Altura de la cámara con el zoom al máximo acercamiento, en metros.</summary>
        public float HeightMin { get; }

        /// <summary>Altura de la cámara con el zoom más lejano, en metros.</summary>
        public float HeightMax { get; }

        /// <summary>Inclinación con la cámara más cerca (más baja).</summary>
        public float PitchNearDegrees { get; }

        /// <summary>Inclinación con la cámara más lejos.</summary>
        public float PitchFarDegrees { get; }

        /// <summary>Velocidad de desplazamiento con WASD a la altura máxima, en metros por segundo.</summary>
        public float PanSpeed { get; }

        /// <summary>Metros que se desplaza el foco por píxel arrastrado y por metro de altura.</summary>
        public float DragSensitivity { get; }

        /// <summary>Fracción del recorrido del zoom (0..1) que mueve cada muesca de la rueda.</summary>
        public float ZoomPerNotch { get; }

        /// <summary>Segundos que tarda en asentarse el giro de Q/E; 0 = instantáneo.</summary>
        public float RotationSeconds { get; }

        public RtsCameraParameters(
            float heightMin,
            float heightMax,
            float pitchNearDegrees,
            float pitchFarDegrees,
            float panSpeed,
            float dragSensitivity,
            float zoomPerNotch,
            float rotationSeconds = 0f)
        {
            if (!(rotationSeconds >= 0f))
                throw new ArgumentOutOfRangeException(nameof(rotationSeconds), "Los segundos de giro no pueden ser negativos.");
            if (!(heightMin > 0f))
                throw new ArgumentOutOfRangeException(nameof(heightMin), "La altura mínima debe ser mayor que cero.");
            if (!(heightMax > heightMin))
                throw new ArgumentOutOfRangeException(nameof(heightMax), "La altura máxima debe ser mayor que la mínima.");
            if (!(pitchNearDegrees > 0f && pitchNearDegrees < 90f))
                throw new ArgumentOutOfRangeException(nameof(pitchNearDegrees), "La inclinación debe estar entre 0° y 90°.");
            if (!(pitchFarDegrees > 0f && pitchFarDegrees < 90f))
                throw new ArgumentOutOfRangeException(nameof(pitchFarDegrees), "La inclinación debe estar entre 0° y 90°.");
            if (!(panSpeed > 0f))
                throw new ArgumentOutOfRangeException(nameof(panSpeed), "La velocidad debe ser mayor que cero.");
            if (!(dragSensitivity > 0f))
                throw new ArgumentOutOfRangeException(nameof(dragSensitivity), "La sensibilidad debe ser mayor que cero.");
            if (!(zoomPerNotch > 0f && zoomPerNotch <= 1f))
                throw new ArgumentOutOfRangeException(nameof(zoomPerNotch), "El zoom por muesca debe estar entre 0 y 1.");

            HeightMin = heightMin;
            HeightMax = heightMax;
            PitchNearDegrees = pitchNearDegrees;
            PitchFarDegrees = pitchFarDegrees;
            PanSpeed = panSpeed;
            DragSensitivity = dragSensitivity;
            ZoomPerNotch = zoomPerNotch;
            RotationSeconds = rotationSeconds;
        }
    }
}
