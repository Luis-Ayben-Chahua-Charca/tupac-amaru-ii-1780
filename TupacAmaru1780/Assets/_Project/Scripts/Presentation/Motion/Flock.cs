using System;

namespace TupacAmaru.Presentation.Motion
{
    /// <summary>
    /// Bandada en el plano XZ (#179, G9 y G10 fase 1): cada figura va hacia su destino con llegada suave, se separa de las demás y,
    /// mientras viaja, se mantiene junta (cohesión) y sigue el rumbo del grupo (alineación). Se simula a <b>paso fijo</b>
    /// (<see cref="FixedStep"/>) con acumulador: el mismo tiempo total da los mismos pasos y las mismas posiciones, con cualquier FPS
    /// (TC-3D-21). Sin azar: lo que varía entre figuras lo pone quien la usa, con <c>TileVisualHash</c>. Primero calcula todas las
    /// aceleraciones y después integra, así el orden de las figuras no cambia el resultado. Sin asignaciones después de construirla.
    /// Es solo vista; C# puro.
    /// </summary>
    public sealed class Flock
    {
        /// <summary>Paso fijo de la simulación: 1/30 s (decisión del Planificador, 29-11).</summary>
        public const float FixedStep = 1f / 30f;

        /// <summary>Tope de pasos por llamada a <see cref="Advance"/>; lo que sobra queda en el acumulador para el cuadro siguiente.</summary>
        public const int MaxStepsPerAdvance = 15;

        // Por debajo de estas tolerancias la figura ya llegó y se queda quieta.
        private const float SettleDistance = 0.02f;
        private const float SettleSpeed = 0.02f;
        private const float Epsilon = 1e-5f;

        // Respuesta mínima de la velocidad (1/s). Con la llegada (ganancia MaxSpeed / ArriveRadius), la respuesta es 4 veces esa
        // ganancia: amortiguamiento crítico, la figura frena en su puesto sin pasarse ni dar un paso atrás.
        private const float MinSteerGain = 6f;

        private readonly FlockParameters _p;
        private readonly float _steerGain;
        private readonly float[] _x, _z, _vx, _vz, _tx, _tz, _ax, _az, _hx, _hz;
        private float _accumulator;

        public int Capacity { get; }

        /// <summary>Figuras activas: índices 0..Count−1.</summary>
        public int Count { get; private set; }

        /// <summary>Pasos fijos simulados desde que se creó.</summary>
        public long Steps { get; private set; }

        public Flock(int capacity, FlockParameters parameters)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity), "La bandada necesita lugar para una figura.");
            _p = parameters ?? throw new ArgumentNullException(nameof(parameters));
            Capacity = capacity;
            _steerGain = Math.Max(MinSteerGain, 4f * parameters.MaxSpeed / parameters.ArriveRadius);
            _x = new float[capacity]; _z = new float[capacity];
            _vx = new float[capacity]; _vz = new float[capacity];
            _tx = new float[capacity]; _tz = new float[capacity];
            _ax = new float[capacity]; _az = new float[capacity];
            _hx = new float[capacity]; _hz = new float[capacity];
        }

        /// <summary>Agrega una figura quieta en (x, z), con destino en el mismo punto; devuelve su índice.</summary>
        public int Add(float x, float z, float headingX = 0f, float headingZ = 1f)
        {
            if (Count >= Capacity) throw new InvalidOperationException("La bandada está llena.");
            int i = Count++;
            _x[i] = x; _z[i] = z; _tx[i] = x; _tz[i] = z;
            _vx[i] = 0f; _vz[i] = 0f;
            _hx[i] = headingX; _hz[i] = headingZ;
            return i;
        }

        /// <summary>Quita la última figura (las que sobran por PV salen por el final).</summary>
        public void RemoveLast()
        {
            if (Count == 0) throw new InvalidOperationException("La bandada ya está vacía.");
            Count--;
        }

        public void Clear()
        {
            Count = 0;
            _accumulator = 0f;
        }

        public void SetTarget(int i, float x, float z)
        {
            Check(i);
            _tx[i] = x;
            _tz[i] = z;
        }

        /// <summary>Lleva la figura a (x, z) quieta (al aparecer o al reagrupar sin caminar).</summary>
        public void Teleport(int i, float x, float z)
        {
            Check(i);
            _x[i] = x; _z[i] = z;
            _vx[i] = 0f; _vz[i] = 0f;
        }

        public float X(int i) => _x[Check(i)];
        public float Z(int i) => _z[Check(i)];
        public float TargetX(int i) => _tx[Check(i)];
        public float TargetZ(int i) => _tz[Check(i)];

        /// <summary>Rumbo horizontal unitario: el de la última vez que se movió.</summary>
        public float HeadingX(int i) => _hx[Check(i)];

        public float HeadingZ(int i) => _hz[Check(i)];

        public float Speed(int i)
        {
            Check(i);
            return (float)Math.Sqrt(_vx[i] * _vx[i] + _vz[i] * _vz[i]);
        }

        /// <summary>Llegó a su destino y está quieta.</summary>
        public bool IsSettled(int i)
        {
            Check(i);
            float dx = _tx[i] - _x[i];
            float dz = _tz[i] - _z[i];
            return dx * dx + dz * dz <= SettleDistance * SettleDistance && Speed(i) <= SettleSpeed;
        }

        /// <summary>Todas las figuras llegaron.</summary>
        public bool AllSettled
        {
            get
            {
                for (int i = 0; i < Count; i++)
                    if (!IsSettled(i)) return false;
                return true;
            }
        }

        /// <summary>Suma <paramref name="deltaSeconds"/> al acumulador y simula los pasos fijos que caben; devuelve cuántos.</summary>
        public int Advance(float deltaSeconds)
        {
            if (deltaSeconds < 0f) throw new ArgumentOutOfRangeException(nameof(deltaSeconds), "El tiempo no puede ser negativo.");
            _accumulator += deltaSeconds;
            int steps = 0;
            while (_accumulator >= FixedStep && steps < MaxStepsPerAdvance)
            {
                _accumulator -= FixedStep;
                Step();
                steps++;
            }
            return steps;
        }

        /// <summary>Un paso fijo de <see cref="FixedStep"/> segundos.</summary>
        public void Step()
        {
            for (int i = 0; i < Count; i++) Steer(i);
            for (int i = 0; i < Count; i++) Integrate(i);
            Steps++;
        }

        private void Steer(int i)
        {
            float toX = _tx[i] - _x[i];
            float toZ = _tz[i] - _z[i];
            float distance = (float)Math.Sqrt(toX * toX + toZ * toZ);

            // Llegada: a toda velocidad lejos del destino y frenando dentro del radio de llegada.
            float desiredX = 0f, desiredZ = 0f;
            if (distance > Epsilon)
            {
                float speed = _p.MaxSpeed * Math.Min(1f, distance / _p.ArriveRadius);
                desiredX = toX / distance * speed;
                desiredZ = toZ / distance * speed;
            }

            // Separación: empuja lejos de cada vecina más cercana que el radio, más fuerte cuanto más cerca.
            float radius = _p.SeparationRadius;
            if (radius > 0f && _p.SeparationWeight > 0f)
            {
                float pushX = 0f, pushZ = 0f;
                for (int j = 0; j < Count; j++)
                {
                    if (j == i) continue;
                    float dx = _x[i] - _x[j];
                    float dz = _z[i] - _z[j];
                    float d = (float)Math.Sqrt(dx * dx + dz * dz);
                    if (d >= radius) continue;
                    float strength = (radius - d) / radius;
                    if (d > Epsilon)
                    {
                        pushX += dx / d * strength;
                        pushZ += dz / d * strength;
                    }
                    else pushX += i < j ? -strength : strength; // superpuestas: se separan por índice, sin azar
                }
                desiredX += pushX * _p.SeparationWeight * _p.MaxSpeed;
                desiredZ += pushZ * _p.SeparationWeight * _p.MaxSpeed;
            }

            // Cohesión y alineación solo mientras viaja: quieta en su puesto, la figura no debe tirar del grupo.
            if (Count > 1 && distance > _p.ArriveRadius)
            {
                float cx = 0f, cz = 0f, vx = 0f, vz = 0f;
                for (int j = 0; j < Count; j++)
                {
                    if (j == i) continue;
                    cx += _x[j]; cz += _z[j];
                    vx += _vx[j]; vz += _vz[j];
                }
                float others = Count - 1;
                desiredX += (cx / others - _x[i]) * _p.CohesionWeight + (vx / others - _vx[i]) * _p.AlignmentWeight;
                desiredZ += (cz / others - _z[i]) * _p.CohesionWeight + (vz / others - _vz[i]) * _p.AlignmentWeight;
            }

            // La velocidad deseada es la suma de las cuatro reglas; la aceleración la alcanza con una respuesta fija.
            float steerX = (desiredX - _vx[i]) * _steerGain;
            float steerZ = (desiredZ - _vz[i]) * _steerGain;

            float magnitude = (float)Math.Sqrt(steerX * steerX + steerZ * steerZ);
            if (magnitude > _p.MaxAcceleration)
            {
                steerX = steerX / magnitude * _p.MaxAcceleration;
                steerZ = steerZ / magnitude * _p.MaxAcceleration;
            }
            _ax[i] = steerX;
            _az[i] = steerZ;
        }

        private void Integrate(int i)
        {
            float vx = _vx[i] + _ax[i] * FixedStep;
            float vz = _vz[i] + _az[i] * FixedStep;
            float speed = (float)Math.Sqrt(vx * vx + vz * vz);
            if (speed > _p.MaxSpeed)
            {
                vx = vx / speed * _p.MaxSpeed;
                vz = vz / speed * _p.MaxSpeed;
                speed = _p.MaxSpeed;
            }

            _x[i] += vx * FixedStep;
            _z[i] += vz * FixedStep;
            _vx[i] = vx;
            _vz[i] = vz;
            if (speed > SettleSpeed)
            {
                _hx[i] = vx / speed;
                _hz[i] = vz / speed;
            }

            // Ya llegó: se queda quieta en su puesto en vez de oscilar alrededor.
            float dx = _tx[i] - _x[i];
            float dz = _tz[i] - _z[i];
            if (dx * dx + dz * dz <= SettleDistance * SettleDistance && speed <= SettleSpeed)
            {
                _vx[i] = 0f;
                _vz[i] = 0f;
            }
        }

        private int Check(int i)
        {
            if ((uint)i >= (uint)Count) throw new ArgumentOutOfRangeException(nameof(i), "No hay una figura con ese índice.");
            return i;
        }
    }
}
