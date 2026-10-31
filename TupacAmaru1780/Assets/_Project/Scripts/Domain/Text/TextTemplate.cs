using System.Text;

namespace TupacAmaru.Domain.Text
{
    /// <summary>
    /// Sustitución de parámetros en un texto (04_Guion §12.1). Un parámetro es <c>{nombre}</c> con letras ASCII, dígitos o guion bajo. Lo
    /// que no es un parámetro conocido queda tal cual: un <c>{n}</c> sin valor se ve en pantalla y delata el olvido; las llaves sueltas
    /// no rompen nada. El valor sustituido no se vuelve a analizar.
    /// </summary>
    public static class TextTemplate
    {
        private const string MissingOpen = "⟦"; // ⟦
        private const string MissingClose = "⟧"; // ⟧

        /// <summary>El marcador de una clave que falta: <c>⟦clave⟧</c>.</summary>
        public static string Missing(string key) => MissingOpen + key + MissingClose;

        public static string Format(string template, TextArg[] args)
        {
            if (template == null) return string.Empty;
            if (args == null || args.Length == 0 || template.IndexOf('{') < 0) return template;

            var result = new StringBuilder(template.Length + 16);
            int i = 0;
            while (i < template.Length)
            {
                char c = template[i];
                if (c != '{')
                {
                    result.Append(c);
                    i++;
                    continue;
                }

                int close = template.IndexOf('}', i + 1);
                if (close < 0)
                {
                    result.Append(template, i, template.Length - i);
                    break;
                }

                string name = template.Substring(i + 1, close - i - 1);
                if (IsName(name) && TryFind(args, name, out string value))
                {
                    result.Append(value);
                    i = close + 1;
                }
                else
                {
                    result.Append('{');
                    i++;
                }
            }

            return result.ToString();
        }

        private static bool IsName(string text)
        {
            if (text.Length == 0) return false;
            foreach (char c in text)
            {
                bool valid = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_';
                if (!valid) return false;
            }
            return true;
        }

        private static bool TryFind(TextArg[] args, string name, out string value)
        {
            foreach (TextArg arg in args)
            {
                if (arg.Name != name) continue;
                value = arg.Value;
                return true;
            }

            value = null;
            return false;
        }
    }
}
