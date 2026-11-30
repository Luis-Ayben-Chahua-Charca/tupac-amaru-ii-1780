using System;
using System.Collections.Generic;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Presentation.Motion
{
    /// <summary>
    /// Caballos guardados en un Establo que caminan por su corral (#179, G10 fase 1): cada caballo va a un anclaje
    /// <c>anchor_flock_NN</c>, espera allí en <c>idle</c> y elige otro. El anclaje siguiente y la espera salen de un hash del id del
    /// caballo y del número de visita (<see cref="TileVisualHash.StreamFlockAnchor"/>, <see cref="TileVisualHash.StreamFlockWait"/>);
    /// el movimiento, de un <see cref="Flock"/> a paso fijo. Así el mismo corral hace los mismos recorridos en cada partida y con
    /// cualquier FPS (TC-3D-21). Las coordenadas son del mundo, en el plano XZ. Solo vista; C# puro.
    /// </summary>
    public sealed class StableHerd
    {
        // Llegó a un anclaje si está así de cerca (o dentro de la separación, porque otro caballo puede ocupar el punto) y casi quieto.
        private const float MinArriveDistance = 0.05f;
        private const float ArrivedSpeedFraction = 0.1f;

        private readonly float[] _anchorX;
        private readonly float[] _anchorZ;
        private readonly float _minWait;
        private readonly float _maxWait;
        private readonly FlockParameters _parameters;
        private readonly Flock _flock;
        private readonly int[] _ids;
        private readonly int[] _anchor;
        private readonly int[] _visit;
        private readonly float[] _wait;
        private readonly List<int> _sorted = new List<int>();
        private float _accumulator;

        public int Capacity => _flock.Capacity;

        public int Count => _flock.Count;

        /// <param name="capacity">Caballos que caben (el tope de la cría del Establo).</param>
        /// <param name="anchorX">X de los anclajes del corral, en el mundo (al menos uno).</param>
        /// <param name="minWait">Espera mínima en un anclaje (s).</param>
        /// <param name="maxWait">Espera máxima en un anclaje (s).</param>
        public StableHerd(int capacity, FlockParameters parameters, IReadOnlyList<float> anchorX, IReadOnlyList<float> anchorZ,
            float minWait, float maxWait)
        {
            if (anchorX == null) throw new ArgumentNullException(nameof(anchorX));
            if (anchorZ == null) throw new ArgumentNullException(nameof(anchorZ));
            if (anchorX.Count == 0 || anchorX.Count != anchorZ.Count)
                throw new ArgumentException("El corral necesita al menos un anclaje, con X y Z.", nameof(anchorX));
            if (minWait < 0f || maxWait < minWait)
                throw new ArgumentOutOfRangeException(nameof(maxWait), "La espera debe ir de un mínimo ≥ 0 a un máximo ≥ el mínimo.");

            _parameters = parameters ?? throw new ArgumentNullException(nameof(parameters));
            _flock = new Flock(capacity, parameters);
            _anchorX = new float[anchorX.Count];
            _anchorZ = new float[anchorZ.Count];
            for (int i = 0; i < _anchorX.Length; i++)
            {
                _anchorX[i] = anchorX[i];
                _anchorZ[i] = anchorZ[i];
            }
            _minWait = minWait;
            _maxWait = maxWait;
            _ids = new int[capacity];
            _anchor = new int[capacity];
            _visit = new int[capacity];
            _wait = new float[capacity];
        }

        public int HorseId(int i) => _ids[CheckIndex(i)];
        public float X(int i) => _flock.X(i);
        public float Z(int i) => _flock.Z(i);
        public float HeadingX(int i) => _flock.HeadingX(i);
        public float HeadingZ(int i) => _flock.HeadingZ(i);
        public float Speed(int i) => _flock.Speed(i);

        /// <summary>Anclaje hacia el que va (o en el que espera) el caballo <paramref name="i"/>.</summary>
        public int AnchorOf(int i) => _anchor[CheckIndex(i)];

        /// <summary>Espera en un anclaje (idle); si no, camina (walk).</summary>
        public bool IsWaiting(int i) => _wait[CheckIndex(i)] > 0f;

        /// <summary>
        /// Pone los caballos guardados ahora (ids). Los que ya estaban siguen donde iban; los nuevos aparecen quietos en su primer
        /// anclaje; los que ya no están, salen. Se ordenan por id para que el resultado no dependa del orden de la lista. Los que no
        /// caben (más que <see cref="Capacity"/>) no se muestran.
        /// </summary>
        public void SetHorses(IEnumerable<int> horseIds)
        {
            if (horseIds == null) throw new ArgumentNullException(nameof(horseIds));
            _sorted.Clear();
            foreach (int id in horseIds)
                if (!_sorted.Contains(id)) _sorted.Add(id);
            _sorted.Sort();
            if (_sorted.Count > Capacity) _sorted.RemoveRange(Capacity, _sorted.Count - Capacity);

            // Estado anterior por id (pocos caballos: búsqueda lineal; solo corre cuando cambian los caballos).
            int oldCount = _flock.Count;
            var oldIds = new int[oldCount];
            var oldX = new float[oldCount];
            var oldZ = new float[oldCount];
            var oldAnchor = new int[oldCount];
            var oldVisit = new int[oldCount];
            var oldWait = new float[oldCount];
            for (int i = 0; i < oldCount; i++)
            {
                oldIds[i] = _ids[i];
                oldX[i] = _flock.X(i);
                oldZ[i] = _flock.Z(i);
                oldAnchor[i] = _anchor[i];
                oldVisit[i] = _visit[i];
                oldWait[i] = _wait[i];
            }

            _flock.Clear();
            foreach (int id in _sorted)
            {
                int old = Array.IndexOf(oldIds, id);
                int i;
                if (old >= 0)
                {
                    i = _flock.Add(oldX[old], oldZ[old]);
                    _anchor[i] = oldAnchor[old];
                    _visit[i] = oldVisit[old];
                    _wait[i] = oldWait[old];
                }
                else
                {
                    int first = TileVisualHash.Pick(id, 0, _anchorX.Length, TileVisualHash.StreamFlockAnchor);
                    i = _flock.Add(_anchorX[first], _anchorZ[first]);
                    _anchor[i] = first;
                    _visit[i] = 0;
                    _wait[i] = WaitFor(id, 0);
                }
                _ids[i] = id;
                _flock.SetTarget(i, _anchorX[_anchor[i]], _anchorZ[_anchor[i]]);
            }
        }

        /// <summary>Avanza la simulación a paso fijo (<see cref="Flock.FixedStep"/>); devuelve los pasos simulados.</summary>
        public int Advance(float deltaSeconds)
        {
            if (deltaSeconds < 0f) throw new ArgumentOutOfRangeException(nameof(deltaSeconds), "El tiempo no puede ser negativo.");
            _accumulator += deltaSeconds;
            int steps = 0;
            while (_accumulator >= Flock.FixedStep && steps < Flock.MaxStepsPerAdvance)
            {
                _accumulator -= Flock.FixedStep;
                Step();
                steps++;
            }
            return steps;
        }

        /// <summary>Un paso fijo: decide esperas y anclajes y mueve la bandada.</summary>
        public void Step()
        {
            for (int i = 0; i < _flock.Count; i++)
            {
                if (_wait[i] > 0f)
                {
                    _wait[i] -= Flock.FixedStep;
                    if (_wait[i] <= 0f)
                    {
                        _wait[i] = 0f;
                        _visit[i]++;
                        _anchor[i] = NextAnchor(_ids[i], _visit[i], _anchor[i]);
                        _flock.SetTarget(i, _anchorX[_anchor[i]], _anchorZ[_anchor[i]]);
                    }
                }
                else if (HasArrived(i))
                {
                    _wait[i] = WaitFor(_ids[i], _visit[i]);
                    if (_wait[i] <= 0f) _wait[i] = Flock.FixedStep; // espera mínima de un paso: el idle se nota
                }
            }
            _flock.Step();
        }

        private bool HasArrived(int i)
        {
            float dx = _flock.TargetX(i) - _flock.X(i);
            float dz = _flock.TargetZ(i) - _flock.Z(i);
            float reach = Math.Max(MinArriveDistance, _parameters.SeparationRadius);
            return dx * dx + dz * dz <= reach * reach && _flock.Speed(i) <= _parameters.MaxSpeed * ArrivedSpeedFraction;
        }

        // Otro anclaje distinto del actual (si hay más de uno), elegido por hash.
        private int NextAnchor(int id, int visit, int current)
        {
            int count = _anchorX.Length;
            if (count == 1) return 0;
            int pick = TileVisualHash.Pick(id, visit, count - 1, TileVisualHash.StreamFlockAnchor);
            return pick >= current ? pick + 1 : pick;
        }

        private float WaitFor(int id, int visit) =>
            _minWait + (_maxWait - _minWait) * TileVisualHash.Unit01(id, visit, TileVisualHash.StreamFlockWait);

        private int CheckIndex(int i)
        {
            if ((uint)i >= (uint)_flock.Count) throw new ArgumentOutOfRangeException(nameof(i), "No hay un caballo con ese índice.");
            return i;
        }
    }
}
