using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Hash entero propio (SplitMix64) sobre la coordenada (q, r) para variar la vista de cada casilla
    /// de forma determinista: misma casilla, mismo resultado en cada carga y en cada PC. Nunca usa
    /// <c>GetHashCode()</c> ni <c>HashCode</c> de .NET, que cambian entre ejecuciones. Es solo vista:
    /// no entra en <c>GameState</c> ni en el guardado. Ver 11_TDD §6.20 (TC-3D-13).
    /// <para>
    /// Cada uso toma su propio <c>stream</c> para que variante, rotación, árboles y detalles no estén
    /// correlacionados entre sí.
    /// </para>
    /// </summary>
    public static class TileVisualHash
    {
        public const int StreamVariant = 1;
        public const int StreamRotation = 2;
        public const int StreamTreeCount = 3;

        /// <summary>Especie de árbol: el anclaje <c>anchor_tree_NN</c> (1..4) usa <c>StreamTreeSpeciesBase + NN</c>.</summary>
        public const int StreamTreeSpeciesBase = 4;

        /// <summary>Variante de la pieza centro del camino de la casilla.</summary>
        public const int StreamRoadCenter = 9;

        /// <summary>Variante del rayo del camino en la dirección d (0..5): <c>StreamRoadRayBase + d</c>.</summary>
        public const int StreamRoadRayBase = 48;

        /// <summary>Detalle elegido: el anclaje <c>anchor_decor_NN</c> (1..5) usa <c>StreamDecorBase + NN</c>.</summary>
        public const int StreamDecorBase = 16;

        /// <summary>Giro en pasos de 60° del detalle del anclaje <c>anchor_decor_NN</c>: <c>StreamDecorYawBase + NN</c>.</summary>
        public const int StreamDecorYawBase = 32;

        /// <summary>Prop del recurso (cultivo, #49) del anclaje <c>anchor_decor_NN</c>: <c>StreamResourcePropBase + NN</c>.</summary>
        public const int StreamResourcePropBase = 64;

        /// <summary>Giro en pasos de 60° del prop del recurso del anclaje <c>anchor_decor_NN</c>: <c>StreamResourceYawBase + NN</c>.</summary>
        public const int StreamResourceYawBase = 80;

        /// <summary>Máximo de anclajes <c>anchor_crop_NN</c> que se leen de un edificio: cabe en los streams de abajo sin solaparse.</summary>
        public const int MaxCropAnchors = 31;

        /// <summary>Prop del cultivo del anclaje <c>anchor_crop_NN</c> del edificio (#49): <c>StreamCropPropBase + NN</c>.</summary>
        public const int StreamCropPropBase = 96;

        /// <summary>Giro en pasos de 60° del prop del anclaje <c>anchor_crop_NN</c>: <c>StreamCropYawBase + NN</c>.</summary>
        public const int StreamCropYawBase = 128;

        /// <summary>Variante del prefab de cada figura de una unidad como grupo (#179): clave (id de la unidad, índice de la figura).</summary>
        public const int StreamFigureVariant = 160;

        /// <summary>Desvío de la figura en su puesto de la casilla (#179): clave (id de la unidad, índice de la figura).</summary>
        public const int StreamFigureSlot = 161;

        /// <summary>Desfase del idle de cada figura (#179): clave (id de la unidad o del caballo, índice de la figura).</summary>
        public const int StreamFigureIdle = 162;

        /// <summary>Siguiente anclaje del corral de un caballo del Establo (#179, G10): clave (id del caballo, visita).</summary>
        public const int StreamFlockAnchor = 163;

        /// <summary>Espera del caballo del Establo en cada anclaje (#179, G10): clave (id del caballo, visita).</summary>
        public const int StreamFlockWait = 164;

        // Constantes de q y r del TDD §6.20 y de SplitMix64 (Steele, Lea y Flood, 2014).
        private const long QPrime = 73856093L;
        private const long RPrime = 19349663L;
        private const ulong Gamma = 0x9E3779B97F4A7C15UL;
        private const ulong MixA = 0xBF58476D1CE4E5B9UL;
        private const ulong MixB = 0x94D049BB133111EBUL;

        public static ulong Mix(int q, int r, int stream)
        {
            unchecked
            {
                ulong key = (ulong)((q * QPrime) ^ (r * RPrime));
                ulong z = key + (ulong)(stream + 1) * Gamma;
                z = (z ^ (z >> 30)) * MixA;
                z = (z ^ (z >> 27)) * MixB;
                return z ^ (z >> 31);
            }
        }

        /// <summary>Entero en [0, <paramref name="count"/>) para la casilla y el stream dados.</summary>
        public static int Pick(HexCoord coord, int count, int stream)
        {
            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count), "Se necesita al menos una opción para elegir.");
            return (int)(Mix(coord.Q, coord.R, stream) % (ulong)count);
        }

        /// <summary>Entero en [0, <paramref name="count"/>) para una clave de dos enteros que no es una casilla (ids, #179).</summary>
        public static int Pick(int a, int b, int count, int stream)
        {
            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count), "Se necesita al menos una opción para elegir.");
            return (int)(Mix(a, b, stream) % (ulong)count);
        }

        /// <summary>Real en [0, 1) para una clave de dos enteros (ids, #179): los 24 bits altos del hash.</summary>
        public static float Unit01(int a, int b, int stream) => (Mix(a, b, stream) >> 40) / 16777216f;
    }
}
