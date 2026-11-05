using System;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Rayo en el espacio 3D (origen y dirección), sin <c>UnityEngine</c>: la vista lo construye con
    /// <c>Camera.ScreenPointToRay</c> y lo pasa a <see cref="IHexPicker"/>. El eje Y es la altura y el
    /// plano del mapa es XZ. Ver 11_TDD §6.20.
    /// </summary>
    public readonly struct Ray3
    {
        public float OriginX { get; }
        public float OriginY { get; }
        public float OriginZ { get; }
        public float DirX { get; }
        public float DirY { get; }
        public float DirZ { get; }

        public Ray3(float originX, float originY, float originZ, float dirX, float dirY, float dirZ)
        {
            if (dirX == 0f && dirY == 0f && dirZ == 0f)
                throw new ArgumentException("La dirección del rayo no puede ser cero.");
            OriginX = originX;
            OriginY = originY;
            OriginZ = originZ;
            DirX = dirX;
            DirY = dirY;
            DirZ = dirZ;
        }

        /// <summary>
        /// Punto donde el rayo cruza el plano horizontal a esa altura. Falso si el rayo no baja
        /// (sube o es horizontal) o si el plano queda por detrás del origen.
        /// </summary>
        public bool TryIntersectHeight(float height, out PlanePoint point)
        {
            point = default;
            if (DirY >= 0f) return false;

            float t = (height - OriginY) / DirY;
            if (t < 0f) return false;

            point = new PlanePoint(OriginX + t * DirX, OriginZ + t * DirZ);
            return true;
        }
    }
}
