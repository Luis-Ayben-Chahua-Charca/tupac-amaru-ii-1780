using System;
using TupacAmaru.Domain.Grid;
using UnityEngine;

namespace TupacAmaru.Presentation.Config
{
    /// <summary>
    /// Altura visual de cada relieve, en metros. Es solo vista: el relieve es regla del Dominio. Sin valores
    /// por defecto en código: se escriben en el .asset a partir de 07_Biblia_de_Arte §6.1.2 (plano ~0,2 ·
    /// colina, cima ~0,4 · montaña, cima ~0,9 · borde ~0,2). Las unidades se apoyan en la altura de la cima.
    /// Ver 11_TDD §6.20.
    /// </summary>
    [CreateAssetMenu(fileName = "ReliefHeights", menuName = "Tupac Amaru/Presentation/Relief Heights")]
    public sealed class ReliefHeights : ScriptableObject
    {
        [Tooltip("Altura de la tapa del plano.")]
        [SerializeField] private float _flatTop;

        [Tooltip("Altura de la cima de la colina.")]
        [SerializeField] private float _hillTop;

        [Tooltip("Altura de la cima de la montaña.")]
        [SerializeField] private float _mountainTop;

        [Tooltip("Altura del borde común a todas las casillas: ahí se apoyan el río y la rejilla.")]
        [SerializeField] private float _edge;

        public float Edge => _edge;

        public float TopOf(Relief relief)
        {
            switch (relief)
            {
                case Relief.Flat: return _flatTop;
                case Relief.Hill: return _hillTop;
                case Relief.Mountain: return _mountainTop;
                default: throw new ArgumentOutOfRangeException(nameof(relief), relief, "Relieve desconocido.");
            }
        }
    }
}
