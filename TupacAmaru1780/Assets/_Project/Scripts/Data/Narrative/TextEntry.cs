using System;
using UnityEngine;

namespace TupacAmaru.Data.Narrative
{
    /// <summary>
    /// Una fila del catálogo de textos: clave y texto (04_Guion §12). El texto se copia a mano desde 04_Guion; los parámetros van como
    /// <c>{lider}</c>, <c>{pueblo}</c>, <c>{n}</c>, <c>{comandante}</c> (ASCII).
    /// </summary>
    [Serializable]
    public sealed class TextEntry
    {
        [Tooltip("Clave con puntos, p. ej. res.maiz, move.noPath, E-01.preparado. Distingue mayúsculas.")]
        [SerializeField] private string _key;

        [Tooltip("Texto tal como está en 04_Guion, con parámetros {nombre} en ASCII.")]
        [SerializeField, TextArea(1, 6)] private string _text;

        public TextEntry()
        {
        }

        public TextEntry(string key, string text)
        {
            _key = key;
            _text = text;
        }

        public string Key => _key;

        public string Text => _text;
    }
}
