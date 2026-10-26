using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Picking que prueba primero los límites de las unidades y después la casilla (nota del 24-10, TC-MOV-16). El picking de
    /// casillas apunta a la altura de la cima, así que un clic en la cabeza de una unidad alta caería en la casilla de atrás;
    /// aquí el rayo se cruza con el cilindro de cada unidad y gana la más cercana a la cámara. Si ninguna se toca, delega en
    /// el picker de casillas. Sin física ni colliders, como <see cref="HexPicker"/>.
    /// </summary>
    public sealed class UnitFirstHexPicker : IHexPicker
    {
        private const float Epsilon = 1e-6f;

        private readonly IHexPicker _tiles;
        private readonly IUnitBoundsSource _units;

        public UnitFirstHexPicker(IHexPicker tiles, IUnitBoundsSource units)
        {
            _tiles = tiles ?? throw new ArgumentNullException(nameof(tiles));
            _units = units ?? throw new ArgumentNullException(nameof(units));
        }

        public HexCoord? TryPick(Ray3 ray)
        {
            float nearest = float.MaxValue;
            HexCoord? hit = null;
            for (int i = 0; i < _units.Bounds.Count; i++)
            {
                UnitBounds bounds = _units.Bounds[i];
                if (TryIntersect(ray, bounds, out float distance) && distance < nearest)
                {
                    nearest = distance;
                    hit = bounds.Coord;
                }
            }
            return hit ?? _tiles.TryPick(ray);
        }

        // Cilindro vertical de radio r desde los pies hasta los pies + altura: pared lateral y tapa superior.
        private static bool TryIntersect(Ray3 ray, UnitBounds b, out float distance)
        {
            distance = float.MaxValue;
            float top = b.FeetY + b.Height;
            float ox = ray.OriginX - b.FeetX;
            float oz = ray.OriginZ - b.FeetZ;
            bool found = false;

            // Pared lateral: |(ox + t·dx, oz + t·dz)| = r.
            float a = ray.DirX * ray.DirX + ray.DirZ * ray.DirZ;
            if (a > Epsilon)
            {
                float halfB = ox * ray.DirX + oz * ray.DirZ;
                float c = ox * ox + oz * oz - b.Radius * b.Radius;
                float discriminant = halfB * halfB - a * c;
                if (discriminant >= 0f)
                {
                    float root = (float)Math.Sqrt(discriminant);
                    for (int k = 0; k < 2; k++) // las dos raíces, sin asignar memoria por consulta
                    {
                        float t = k == 0 ? (-halfB - root) / a : (-halfB + root) / a;
                        if (t < 0f) continue;
                        float y = ray.OriginY + t * ray.DirY;
                        if (y < b.FeetY || y > top || t >= distance) continue;
                        distance = t;
                        found = true;
                    }
                }
            }

            // Tapa superior: el rayo baja y cruza el plano de la cabeza dentro del círculo.
            if (ray.DirY < -Epsilon)
            {
                float t = (top - ray.OriginY) / ray.DirY;
                float px = ox + t * ray.DirX;
                float pz = oz + t * ray.DirZ;
                if (t >= 0f && t < distance && px * px + pz * pz <= b.Radius * b.Radius)
                {
                    distance = t;
                    found = true;
                }
            }
            return found;
        }
    }
}
