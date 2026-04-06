using System;
using Soria_Jesica_TI_prueba01.Entities;
using Soria_Jesica_TI_prueba01.ValueObjects;

class Program
{
    static void Main(string[] args)
    {
        var email = new Email("jes@gmail.com");
        var patient = new Patient("Jesica", email);
        var dentist = new Dentist("Dr. Ana", email);

        var appointment = new Appointment(patient.Id, dentist.Id);

        appointment.Cancel();

        Console.WriteLine("Estado: " + appointment.Status);
    }
}