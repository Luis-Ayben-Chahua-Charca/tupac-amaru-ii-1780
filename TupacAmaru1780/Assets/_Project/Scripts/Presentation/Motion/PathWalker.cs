using System;
using System.Collections.Generic;

namespace TupacAmaru.Presentation.Motion
{
    /// <summary>
    /// Avance de una unidad por una poli-línea de puntos del mundo (la ruta ejecutada, un punto de superficie por casilla) a
    /// velocidad constante en m/s. La lógica ya terminó cuando esto corre: solo anima. Geometría pura: la vista llama a
    /// <see cref="Advance"/> con el tiempo del cuadro y mueve el objeto a <see cref="Position"/>, mirando a
    /// <see cref="HeadingX"/>/<see cref="HeadingZ"/>. Los puntos repetidos se saltan.
    /// </summary>
    public sealed class PathWalker
    {
        private readonly WorldPoint[] _points;
        private readonly float[] _segmentLength;
        private readonly float _speed;
        private int _segment;
        private float _intoSegment;

        public WorldPoint Position { get; private set; }

        /// <summary>Dirección horizontal (unitaria) del tramo actual; (0, 0) si la ruta no tiene tramos.</summary>
        public float HeadingX { get; private set; }

        public float HeadingZ { get; private set; }

        public float TotalDistance { get; }

        public float RemainingDistance { get; private set; }

        public bool IsFinished => RemainingDistance <= 0f;

        /// <param name="points">Puntos de la ruta, del origen al destino (al menos uno).</param>
        /// <param name="speed">Velocidad en m/s (mayor que cero).</param>
        public PathWalker(IReadOnlyList<WorldPoint> points, float speed)
        {
            if (points == null || points.Count == 0)
                throw new ArgumentException("La ruta necesita al menos un punto.", nameof(points));
            if (speed <= 0f)
                throw new ArgumentOutOfRangeException(nameof(speed), "La velocidad debe ser mayor que cero.");

            _speed = speed;
            _points = new WorldPoint[points.Count];
            for (int i = 0; i < _points.Length; i++) _points[i] = points[i];

            _segmentLength = new float[Math.Max(0, _points.Length - 1)];
            for (int i = 0; i < _segmentLength.Length; i++)
            {
                _segmentLength[i] = Distance(_points[i], _points[i + 1]);
                TotalDistance += _segmentLength[i];
            }

            RemainingDistance = TotalDistance;
            Position = _points[0];
            SkipEmptySegments();
            UpdateHeading();
        }

        /// <summary>Avanza <paramref name="deltaSeconds"/> segundos por la ruta; se detiene en el destino.</summary>
        public void Advance(float deltaSeconds)
        {
            if (deltaSeconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds), "El tiempo no puede ser negativo.");
            if (IsFinished) return;

            float remaining = deltaSeconds * _speed;
            while (remaining > 0f && _segment < _segmentLength.Length)
            {
                float left = _segmentLength[_segment] - _intoSegment;
                if (remaining < left)
                {
                    _intoSegment += remaining;
                    RemainingDistance -= remaining;
                    remaining = 0f;
                    break;
                }

                remaining -= left;
                RemainingDistance -= left;
                _segment++;
                _intoSegment = 0f;
                SkipEmptySegments();
            }

            if (_segment >= _segmentLength.Length)
            {
                RemainingDistance = 0f;
                Position = _points[_points.Length - 1];
                return;
            }
            Position = Lerp(_points[_segment], _points[_segment + 1], _intoSegment / _segmentLength[_segment]);
            UpdateHeading();
        }

        private void SkipEmptySegments()
        {
            while (_segment < _segmentLength.Length && _segmentLength[_segment] <= 0f) _segment++;
        }

        private void UpdateHeading()
        {
            if (_segment >= _segmentLength.Length) return;

            WorldPoint a = _points[_segment];
            WorldPoint b = _points[_segment + 1];
            float dx = b.X - a.X;
            float dz = b.Z - a.Z;
            float length = (float)Math.Sqrt(dx * dx + dz * dz);
            if (length <= 1e-6f) return; // tramo vertical: se conserva el rumbo anterior

            HeadingX = dx / length;
            HeadingZ = dz / length;
        }

        private static float Distance(WorldPoint a, WorldPoint b)
        {
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;
            float dz = b.Z - a.Z;
            return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        private static WorldPoint Lerp(WorldPoint a, WorldPoint b, float t) =>
            new WorldPoint(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t, a.Z + (b.Z - a.Z) * t);
    }
}
