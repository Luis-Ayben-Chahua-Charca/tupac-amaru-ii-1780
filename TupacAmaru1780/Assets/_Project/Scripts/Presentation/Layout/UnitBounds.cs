using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Límites de una unidad para el picking: un cilindro vertical con el pivote en los pies, sin <c>UnityEngine</c>.
    /// Radio y altura salen del collider de la RAÍZ del prefab (o del asset de unidades), nunca del hijo <c>Visual</c>
    /// (decisión 25-10), así cambiar el modelo o su escala no cambia dónde se puede hacer clic.
    /// </summary>
    public readonly struct UnitBounds
    {
        /// <summary>Casilla de la unidad: lo que entrega el picking cuando el clic cae en ella.</summary>
        public HexCoord Coord { get; }

        public float FeetX { get; }
        public float FeetY { get; }
        public float FeetZ { get; }
        public float Radius { get; }
        public float Height { get; }

        public UnitBounds(HexCoord coord, float feetX, float feetY, float feetZ, float radius, float height)
        {
            if (radius <= 0f) throw new ArgumentOutOfRangeException(nameof(radius), "El radio debe ser mayor que cero.");
            if (height <= 0f) throw new ArgumentOutOfRangeException(nameof(height), "La altura debe ser mayor que cero.");
            Coord = coord;
            FeetX = feetX;
            FeetY = feetY;
            FeetZ = feetZ;
            Radius = radius;
            Height = height;
        }
    }
}
