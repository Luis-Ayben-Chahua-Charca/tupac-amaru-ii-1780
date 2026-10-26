namespace TupacAmaru.Presentation.Motion
{
    /// <summary>
    /// Punto del mundo (x, altura, z) en metros, sin <c>UnityEngine</c>: la vista lo construye con
    /// <c>MapView.GetSurfacePoint</c> y lo convierte de vuelta a <c>Vector3</c>. El norte del mapa es +Z.
    /// </summary>
    public readonly struct WorldPoint
    {
        public float X { get; }
        public float Y { get; }
        public float Z { get; }

        public WorldPoint(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public override string ToString() => $"({X:0.###}, {Y:0.###}, {Z:0.###})";
    }
}
