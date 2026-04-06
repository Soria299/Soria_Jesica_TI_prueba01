using System;
using Soria_Jesica_TI_prueba01.Enums;
using Soria_Jesica_TI_prueba01.Exceptions;

namespace Soria_Jesica_TI_prueba01.Entities
{
    public class Appointment
    {
        public Guid Id { get; private set; }
        public Guid PatientId { get; private set; }
        public Guid DentistId { get; private set; }
        public AppointmentStatus Status { get; private set; }

        public Appointment(Guid patientId, Guid dentistId)
        {
            if (patientId == Guid.Empty)
                throw new BusinessRuleException("PatientId es requerido");

            if (dentistId == Guid.Empty)
                throw new BusinessRuleException("DentistId es requerido");

            Id = Guid.NewGuid();
            PatientId = patientId;
            DentistId = dentistId;
            Status = AppointmentStatus.Scheduled;
        }

        public void Cancel()
        {
            if (Status == AppointmentStatus.Completed)
                throw new BusinessRuleException("No se puede cancelar una cita completada");

            Status = AppointmentStatus.Cancelled;
        }

        public void Complete()
        {
            if (Status == AppointmentStatus.Cancelled)
                throw new BusinessRuleException("No se puede completar una cita cancelada");

            Status = AppointmentStatus.Completed;
        }
    }
}