namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Punto del plano del mundo (XZ, en metros). Sustituye a <c>Vector3</c> en la geometría pura de
    /// <c>Presentation/Layout</c>, que no usa <c>UnityEngine</c>; las vistas lo convierten a
    /// <c>new Vector3(p.X, altura, p.Z)</c>. El norte del mapa es +Z. Ver 11_TDD §6.20.
    /// </summary>
    public readonly struct PlanePoint
    {
        public float X { get; }
        public float Z { get; }

        public PlanePoint(float x, float z)
        {
            X = x;
            Z = z;
        }

        public override string ToString() => $"({X:0.###}, {Z:0.###})";
    }
}
