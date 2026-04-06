using System;
using Soria_Jesica_TI_prueba01.Exceptions;

namespace Soria_Jesica_TI_prueba01.ValueObjects
{
    public class Email
    {
        public string Value { get; }

        public Email(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new BusinessRuleException("Email es requerido");

            if (!email.Contains("@"))
                throw new BusinessRuleException("Email no es válido");

            Value = email;
        }
    }
}