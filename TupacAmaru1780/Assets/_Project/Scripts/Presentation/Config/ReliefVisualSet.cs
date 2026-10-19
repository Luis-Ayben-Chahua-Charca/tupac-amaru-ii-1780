using System;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Layout;
using UnityEngine;

namespace TupacAmaru.Presentation.Config
{
    /// <summary>
    /// Lista de formas de relieve (prefabs <c>rel_*</c>) para cada relieve. Hoy cada lista tiene 1 elemento;
    /// en el Sprint 5 colina y montaña tendrán 3. La variante se elige por coordenada con
    /// <see cref="TileVisualHash"/>, así que cambiar el largo de la lista no requiere código. Cada prefab
    /// cumple el contrato de 07_Biblia_de_Arte §6.1.2 (radio 1 m, 10 anclajes, 2 ranuras de material).
    /// Ver 11_TDD §6.20.
    /// </summary>
    [CreateAssetMenu(fileName = "ReliefVisualSet", menuName = "Tupac Amaru/Presentation/Relief Visual Set")]
    public sealed class ReliefVisualSet : ScriptableObject
    {
        [SerializeField] private GameObject[] _flat = new GameObject[0];
        [SerializeField] private GameObject[] _hill = new GameObject[0];
        [SerializeField] private GameObject[] _mountain = new GameObject[0];

        public int VariantCount(Relief relief) => Variants(relief).Length;

        /// <summary>Variante de la casilla; <c>null</c> si la lista de ese relieve está vacía.</summary>
        public GameObject Pick(Relief relief, HexCoord coord)
        {
            GameObject[] variants = Variants(relief);
            if (variants.Length == 0) return null;
            return variants[TileVisualHash.Pick(coord, variants.Length, TileVisualHash.StreamVariant)];
        }

        /// <summary>Pasos de 60° (0..5) con que se gira la forma de esa casilla.</summary>
        public static int RotationSteps(HexCoord coord) =>
            TileVisualHash.Pick(coord, HexDirections.Count, TileVisualHash.StreamRotation);

        private GameObject[] Variants(Relief relief)
        {
            switch (relief)
            {
                case Relief.Flat: return _flat;
                case Relief.Hill: return _hill;
                case Relief.Mountain: return _mountain;
                default: throw new ArgumentOutOfRangeException(nameof(relief), relief, "Relieve desconocido.");
            }
        }
    }
}
