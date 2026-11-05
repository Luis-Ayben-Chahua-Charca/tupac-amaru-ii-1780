using System;
using System.Globalization;

namespace TupacAmaru.Domain.Text
{
    /// <summary>
    /// Valor de un parámetro de un texto: <c>{nombre}</c> se sustituye por <see cref="Value"/> (04_Guion §12.1). El nombre va en ASCII
    /// (<c>lider</c>, <c>pueblo</c>, <c>n</c>, <c>comandante</c>). El valor ya viene resuelto: si es otro texto del catálogo, quien llama lo
    /// resuelve antes.
    /// </summary>
    public readonly struct TextArg
    {
        public TextArg(string name, string value)
        {
            if (string.IsNullOrEmpty(name))
                throw new ArgumentException("El parámetro de un texto necesita nombre.", nameof(name));

            Name = name;
            Value = value ?? string.Empty;
        }

        public TextArg(string name, int value) : this(name, value.ToString(CultureInfo.InvariantCulture))
        {
        }

        public string Name { get; }

        public string Value { get; }
    }
}
