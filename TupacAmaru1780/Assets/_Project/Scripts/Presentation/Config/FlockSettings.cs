using System;
using TupacAmaru.Presentation.Motion;
using UnityEngine;

namespace TupacAmaru.Presentation.Config
{
    /// <summary>
    /// Datos de una bandada de figuras (#179): las unidades como grupo (G9, asset <c>FlockSettings_Grupo</c>) y los caballos del Establo
    /// (G10 fase 1, asset <c>FlockSettings_Establo</c>). Son de vista, no números de juego: no van a 03 y sus valores iniciales son [D]
    /// hasta afinarlos en Unity (decisión del Planificador, 29-11, Q6). Los dos assets los crea el menú
    /// <c>Tupac Amaru/Crear FlockSettings (#179)</c> con sus valores; <see cref="Reset"/> pone los del grupo.
    /// </summary>
    [CreateAssetMenu(fileName = "FlockSettings", menuName = "Tupac Amaru/Presentation/Flock Settings")]
    public sealed class FlockSettings : ScriptableObject
    {
        [Header("Figuras por unidad (G9)")]
        [Tooltip("N del comunero a pie (fila de #179): 5. Las figuras visibles son ⌈PV / PV máx × N⌉, mínimo 1 con PV.")]
        [SerializeField] private int _figuresPerUnit;

        [Tooltip("N de una unidad montada: 1 hasta que exista el modelo del jinete (Q3, 29-11).")]
        [SerializeField] private int _mountedFiguresPerUnit;

        [Tooltip("Radio del anillo de puestos en la casilla (m). [D] 0,45.")]
        [SerializeField] private float _slotRadius;

        [Tooltip("Desvío relativo de cada puesto por hash, 0..1. [D] 0,3.")]
        [Range(0f, 1f)]
        [SerializeField] private float _slotJitter;

        [Header("Movimiento")]
        [Tooltip("Velocidad máxima de la figura (m/s). Grupo 1,38 (unitMoveSpeed 1,2 × 1,15, para alcanzar su puesto; decisión del humano, 30-11); Establo [D] 0,45 (walk del caballo 1,5 × unitVisualScale 0,30: el clip a su ritmo).")]
        [SerializeField] private float _maxSpeed;

        [Tooltip("Aceleración máxima (m/s²). Grupo [D] 8; Establo [D] 1,5.")]
        [SerializeField] private float _maxAcceleration;

        [Tooltip("Distancia a la que la figura empieza a frenar (m). Grupo [D] 0,4; Establo [D] 0,2.")]
        [SerializeField] private float _arriveRadius;

        [Tooltip("Distancia mínima entre figuras (m). Grupo [D] 0,25; Establo [D] 0,2.")]
        [SerializeField] private float _separationRadius;

        [SerializeField] private float _separationWeight;
        [SerializeField] private float _cohesionWeight;
        [SerializeField] private float _alignmentWeight;

        [Tooltip("Velocidad del clip walk a escala 1 (m/s), para que los pies no patinen (07 §5.3). Grupo: la de humanWalkSpeed (1,6); Establo [D] 1,5.")]
        [SerializeField] private float _clipWalkSpeed;

        [Header("Reposo")]
        [Tooltip("Desfase máximo del idle entre figuras (s). [D] 0,8.")]
        [SerializeField] private float _idleOffsetMax;

        [Tooltip("Establo: espera mínima en un anclaje (s). [D] 2.")]
        [SerializeField] private float _minWait;

        [Tooltip("Establo: espera máxima en un anclaje (s). [D] 6.")]
        [SerializeField] private float _maxWait;

        [Header("Retirada de las figuras que sobran (provisional hasta el fundido de #58)")]
        [Tooltip("Segundos que la figura camina hacia el borde de la casilla. [D] 0,6.")]
        [SerializeField] private float _retreatWalkSeconds;

        [Tooltip("Segundos en que se encoge hasta desaparecer. [D] 0,3.")]
        [SerializeField] private float _retreatShrinkSeconds;

        public int FiguresPerUnit => Math.Max(1, _figuresPerUnit);
        public int MountedFiguresPerUnit => Math.Max(1, _mountedFiguresPerUnit);
        public float SlotRadius => Mathf.Max(0f, _slotRadius);
        public float SlotJitter => Mathf.Clamp01(_slotJitter);
        public float MaxSpeed => Positive(_maxSpeed, nameof(_maxSpeed));
        public float ClipWalkSpeed => Positive(_clipWalkSpeed, nameof(_clipWalkSpeed));
        public float IdleOffsetMax => Mathf.Max(0f, _idleOffsetMax);
        public float MinWait => Mathf.Max(0f, _minWait);
        public float MaxWait => Mathf.Max(MinWait, _maxWait);
        public float RetreatWalkSeconds => Mathf.Max(0f, _retreatWalkSeconds);
        public float RetreatShrinkSeconds => Mathf.Max(0f, _retreatShrinkSeconds);

        /// <summary>Parámetros de la simulación (<see cref="Flock"/>).</summary>
        public FlockParameters ToParameters() => new FlockParameters(
            MaxSpeed,
            Positive(_maxAcceleration, nameof(_maxAcceleration)),
            Positive(_arriveRadius, nameof(_arriveRadius)),
            Mathf.Max(0f, _separationRadius),
            Mathf.Max(0f, _separationWeight),
            Mathf.Max(0f, _cohesionWeight),
            Mathf.Max(0f, _alignmentWeight));

        /// <summary>Valores [D] del grupo de comuneros (Q6).</summary>
        public void ApplyGroupDefaults()
        {
            _figuresPerUnit = 5;
            _mountedFiguresPerUnit = 1;
            _slotRadius = 0.45f;
            _slotJitter = 0.3f;
            _maxSpeed = 1.38f;
            _maxAcceleration = 8f;
            _arriveRadius = 0.4f;
            _separationRadius = 0.25f;
            _separationWeight = 1.5f;
            _cohesionWeight = 1f;
            _alignmentWeight = 1f;
            _clipWalkSpeed = 1.6f;
            _idleOffsetMax = 0.8f;
            _minWait = 0f;
            _maxWait = 0f;
            _retreatWalkSeconds = 0.6f;
            _retreatShrinkSeconds = 0.3f;
        }

        /// <summary>Valores [D] de los caballos del Establo (Q6).</summary>
        public void ApplyStableDefaults()
        {
            _figuresPerUnit = 1;
            _mountedFiguresPerUnit = 1;
            _slotRadius = 0f;
            _slotJitter = 0f;
            _maxSpeed = 0.45f;
            _maxAcceleration = 1.5f;
            _arriveRadius = 0.2f;
            _separationRadius = 0.2f;
            _separationWeight = 1.5f;
            _cohesionWeight = 0f;
            _alignmentWeight = 0f;
            _clipWalkSpeed = 1.5f;
            _idleOffsetMax = 0.8f;
            _minWait = 2f;
            _maxWait = 6f;
            _retreatWalkSeconds = 0f;
            _retreatShrinkSeconds = 0f;
        }

        private void Reset() => ApplyGroupDefaults();

        private float Positive(float value, string field)
        {
            if (value <= 0f)
                throw new InvalidOperationException($"{name}: '{field}' debe ser mayor que cero (vale {value}); complétalo en el .asset.");
            return value;
        }
    }
}
