using System;
using Soria_Jesica_TI_prueba01.Exceptions;
using Soria_Jesica_TI_prueba01.ValueObjects;

namespace Soria_Jesica_TI_prueba01.Entities
{
    public class Dentist
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public Email Email { get; private set; }

        public Dentist(string name, Email email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BusinessRuleException("Name es requerido");

            if (email == null)
                throw new BusinessRuleException("Email es requerido");

            Id = Guid.NewGuid();
            Name = name;
            Email = email;
        }
    }
}