using System;

namespace TupacAmaru.Domain.Common
{
    /// <summary>
    /// Resultado de una validación: válido, o inválido con una clave de razón que la interfaz
    /// traduce a texto (tooltip). Ver 11_Arquitectura_Tecnica_TDD §3.2 y §6.22.
    /// </summary>
    public readonly struct ValidationResult
    {
        public static readonly ValidationResult Ok = new ValidationResult(true, null);

        public bool IsValid { get; }

        /// <summary>Clave de la razón del rechazo; <c>null</c> si es válido.</summary>
        public string ReasonKey { get; }

        private ValidationResult(bool isValid, string reasonKey)
        {
            IsValid = isValid;
            ReasonKey = reasonKey;
        }

        public static ValidationResult Fail(string reasonKey)
        {
            if (string.IsNullOrEmpty(reasonKey))
                throw new ArgumentException("Un rechazo necesita una clave de razón.", nameof(reasonKey));
            return new ValidationResult(false, reasonKey);
        }

        public override string ToString() => IsValid ? "Ok" : "Fail(" + ReasonKey + ")";
    }
}
