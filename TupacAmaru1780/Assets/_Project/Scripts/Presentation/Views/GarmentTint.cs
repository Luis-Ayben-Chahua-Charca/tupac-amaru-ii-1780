using System;
using System.Collections.Generic;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Escritor único de la ranura 2 del cuerpo de una unidad: la prenda de cabeza tintada por profesión (07 §6.3.2, decisión 25-10;
    /// #39). Escribe <c>_BaseColor</c> con un <see cref="MaterialPropertyBlock"/> <b>por ranura</b>, así no toca la ranura 1 (bando),
    /// que tendrá su propio escritor. Solo pinta los renderers con al menos 3 ranuras (el cuerpo); el poncho y los props tienen menos y
    /// no se tocan.
    /// </summary>
    public static class GarmentTint
    {
        /// <summary>Ranura de la prenda de profesión en el cuerpo humano (07 §6.3, contrato de ranuras).</summary>
        public const int GarmentSlot = 2;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly List<Material> Materials = new List<Material>();

        /// <summary>Pinta la ranura 2 de cada renderer que la tenga; devuelve cuántos pintó.</summary>
        public static int Paint(IReadOnlyList<Renderer> renderers, Color color, MaterialPropertyBlock block)
        {
            if (renderers == null) throw new ArgumentNullException(nameof(renderers));
            if (block == null) throw new ArgumentNullException(nameof(block));
            int painted = 0;
            foreach (Renderer target in renderers)
            {
                if (target == null) continue;
                target.GetSharedMaterials(Materials);
                if (Materials.Count <= GarmentSlot) continue;
                target.GetPropertyBlock(block, GarmentSlot);
                block.SetColor(BaseColorId, color);
                target.SetPropertyBlock(block, GarmentSlot);
                painted++;
            }
            return painted;
        }

        /// <summary>
        /// Color de la prenda: el de la profesión si la unidad tiene una con color; si no, el neutro. <c>null</c> = no pintar (el
        /// neutro no se escribió en el .asset y la unidad no tiene profesión).
        /// </summary>
        public static Color? ColorFor(string professionId, IReadOnlyDictionary<string, Color> professionColors, Color neutral)
        {
            if (professionId != null && professionColors != null && professionColors.TryGetValue(professionId, out Color color))
                return color;
            return neutral.a > 0f ? neutral : (Color?)null;
        }
    }
}
