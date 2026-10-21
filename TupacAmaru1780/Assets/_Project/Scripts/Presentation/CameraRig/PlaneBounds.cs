using System;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Presentation.CameraRig
{
    /// <summary>Rectángulo del plano XZ dentro del cual puede estar el foco de la cámara (límites del mapa).</summary>
    public readonly struct PlaneBounds
    {
        public float MinX { get; }
        public float MaxX { get; }
        public float MinZ { get; }
        public float MaxZ { get; }

        public PlaneBounds(float minX, float maxX, float minZ, float maxZ)
        {
            if (minX > maxX || minZ > maxZ)
                throw new ArgumentException("Los límites de la cámara están invertidos.");
            MinX = minX;
            MaxX = maxX;
            MinZ = minZ;
            MaxZ = maxZ;
        }

        /// <summary>Límites que cubren todas las casillas del mapa, con el borde de cada hexágono.</summary>
        public static PlaneBounds FromMap(HexLayout layout, MapGrid grid)
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));

            float minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
            for (int i = 0; i < grid.Count; i++)
            {
                PlanePoint center = layout.ToWorld(grid.Tiles[i].Coord);
                if (center.X < minX) minX = center.X;
                if (center.X > maxX) maxX = center.X;
                if (center.Z < minZ) minZ = center.Z;
                if (center.Z > maxZ) maxZ = center.Z;
            }
            return new PlaneBounds(minX - layout.Radius, maxX + layout.Radius, minZ - layout.Radius, maxZ + layout.Radius);
        }

        public float ClampX(float x) => x < MinX ? MinX : (x > MaxX ? MaxX : x);

        public float ClampZ(float z) => z < MinZ ? MinZ : (z > MaxZ ? MaxZ : z);
    }
}
