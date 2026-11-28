using System;
using TupacAmaru.Core.Hud;
using UnityEngine;

namespace TupacAmaru.Presentation.Config
{
    /// <summary>
    /// Umbrales y colores de la barra de ración de Z4 (13_Wireframes §4, decisión 22-10; [D] del 13, #30). Son valores de presentación, no de
    /// 03_Balance: con <c>rationCapacity = 8</c>, amarillo 5–8, naranja 3–4, rojo 1–2 y vacía con borde rojo en 0. Los colores salen de la
    /// paleta de 07 §3 (ocre dorado, ámbar y carmín apagado) y los ajusta el Design Master con ART-UI04.
    /// </summary>
    [CreateAssetMenu(fileName = "RationBarSettings", menuName = "Tupac Amaru/Presentation/Ration Bar Settings")]
    public sealed class RationBarSettings : ScriptableObject
    {
        [Header("Umbrales en turnos de víveres (13 §4)")]
        [Tooltip("Más de estos turnos = buen abastecimiento (amarillo): 4.")]
        [SerializeField] private int _goodAbove = 4;

        [Tooltip("Desde estos turnos hasta el de arriba = conviene reabastecerse (naranja): 3. Por debajo, rojo.")]
        [SerializeField] private int _watchFrom = 3;

        [Header("Colores (07 §3; los fija ART-UI04)")]
        [Tooltip("Buen abastecimiento: ocre dorado #E3C46B.")]
        [SerializeField] private Color _good = new Color(0.890f, 0.769f, 0.420f, 1f);

        [Tooltip("Conviene reabastecerse: ámbar #D9A520.")]
        [SerializeField] private Color _watch = new Color(0.851f, 0.647f, 0.125f, 1f);

        [Tooltip("Faltan 1 o 2 turnos, y el borde de la barra vacía: carmín apagado #8E2F2F.")]
        [SerializeField] private Color _low = new Color(0.557f, 0.184f, 0.184f, 1f);

        [Tooltip("Fondo de la barra: marrón tinta #3B2A20.")]
        [SerializeField] private Color _background = new Color(0.231f, 0.165f, 0.125f, 1f);

        public int GoodAbove => _goodAbove;

        public int WatchFrom => _watchFrom;

        public Color Background => _background;

        /// <summary>Color del relleno de una franja; la barra vacía no tiene relleno y usa <see cref="EmptyBorder"/>.</summary>
        public Color ColorOf(RationBand band)
        {
            switch (band)
            {
                case RationBand.Good: return _good;
                case RationBand.Watch: return _watch;
                case RationBand.Low: return _low;
                case RationBand.Empty: return _background;
                default: throw new ArgumentOutOfRangeException(nameof(band), band, "Franja de ración desconocida.");
            }
        }

        /// <summary>Borde rojo de la barra vacía (Sin víveres).</summary>
        public Color EmptyBorder => _low;

        private void OnValidate()
        {
            _watchFrom = Mathf.Max(1, _watchFrom);
            _goodAbove = Mathf.Max(_watchFrom, _goodAbove);
        }
    }
}
