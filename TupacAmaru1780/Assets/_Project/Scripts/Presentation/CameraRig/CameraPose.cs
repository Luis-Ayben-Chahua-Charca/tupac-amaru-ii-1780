using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Presentation.CameraRig
{
    /// <summary>
    /// Posición y orientación de la cámara que calcula <see cref="RtsCameraModel"/>. La vista coloca el
    /// rig en <c>(GroundPosition.X, Height, GroundPosition.Z)</c> con rotación <c>Euler(PitchDegrees, YawDegrees, 0)</c>;
    /// la <c>CinemachineCamera</c> lo sigue. El foco está en el suelo (y = 0).
    /// </summary>
    public readonly struct CameraPose
    {
        /// <summary>Punto del suelo que mira la cámara (centro de la pantalla).</summary>
        public PlanePoint Focus { get; }

        /// <summary>Giro alrededor del eje Y, en grados; 0° mira al norte (+Z). Siempre múltiplo de 60°.</summary>
        public float YawDegrees { get; }

        public float PitchDegrees { get; }

        /// <summary>Altura de la cámara sobre el suelo, en metros.</summary>
        public float Height { get; }

        /// <summary>Posición de la cámara proyectada en el suelo (detrás del foco según el giro).</summary>
        public PlanePoint GroundPosition { get; }

        public CameraPose(PlanePoint focus, float yawDegrees, float pitchDegrees, float height, PlanePoint groundPosition)
        {
            Focus = focus;
            YawDegrees = yawDegrees;
            PitchDegrees = pitchDegrees;
            Height = height;
            GroundPosition = groundPosition;
        }
    }
}
