using System;

namespace TupacAmaru.Presentation.Motion
{
    /// <summary>
    /// Parámetros de un <see cref="Flock"/> (#179). Salen de <c>FlockSettings</c> (datos); son de vista, no números de juego, y sus
    /// valores iniciales son [D] hasta afinarlos en Unity (decisión del Planificador, 29-11, Q6). Distancias en metros del mundo.
    /// </summary>
    public sealed class FlockParameters
    {
        /// <summary>Velocidad máxima de una figura (m/s).</summary>
        public float MaxSpeed { get; }

        /// <summary>Aceleración máxima (m/s²): cuánto tarda en girar, frenar o arrancar.</summary>
        public float MaxAcceleration { get; }

        /// <summary>Por debajo de esta distancia al destino la figura frena (llegada suave).</summary>
        public float ArriveRadius { get; }

        /// <summary>Distancia mínima entre figuras: más cerca se separan.</summary>
        public float SeparationRadius { get; }

        public float SeparationWeight { get; }
        public float CohesionWeight { get; }
        public float AlignmentWeight { get; }

        public FlockParameters(float maxSpeed, float maxAcceleration, float arriveRadius, float separationRadius,
            float separationWeight, float cohesionWeight, float alignmentWeight)
        {
            if (maxSpeed <= 0f) throw new ArgumentOutOfRangeException(nameof(maxSpeed), "La velocidad debe ser mayor que cero.");
            if (maxAcceleration <= 0f)
                throw new ArgumentOutOfRangeException(nameof(maxAcceleration), "La aceleración debe ser mayor que cero.");
            if (arriveRadius <= 0f)
                throw new ArgumentOutOfRangeException(nameof(arriveRadius), "El radio de llegada debe ser mayor que cero.");
            if (separationRadius < 0f)
                throw new ArgumentOutOfRangeException(nameof(separationRadius), "La separación no puede ser negativa.");
            if (separationWeight < 0f || cohesionWeight < 0f || alignmentWeight < 0f)
                throw new ArgumentOutOfRangeException(nameof(separationWeight), "Los pesos no pueden ser negativos.");

            MaxSpeed = maxSpeed;
            MaxAcceleration = maxAcceleration;
            ArriveRadius = arriveRadius;
            SeparationRadius = separationRadius;
            SeparationWeight = separationWeight;
            CohesionWeight = cohesionWeight;
            AlignmentWeight = alignmentWeight;
        }
    }
}
