using backend.DTOs;
using backend.Entities;

namespace backend.Extensions
{
    public static class AppointmentExtensions
    {
        public static AppointmentDto ToDto(this Appointment appointment)
        {
            if (appointment == null)
                throw new ArgumentNullException(nameof(appointment));

            return new AppointmentDto(
                Id: appointment.Id,
                Title: appointment.Title,
                AppointmentDateTime: appointment.AppointmentDateTime,
                DurationMinutes: appointment.DurationMinutes,
                Status: appointment.Status,
                Reason: appointment.Reason,
                Notes: appointment.Notes,
                DoctorId: appointment.DoctorId,
                PatientId: appointment.PatientId,
                CreatedAt: appointment.CreatedAt,
                UpdatedAt: appointment.UpdatedAt,
                DoctorName: appointment.Doctor.FullName,
                PatientName: appointment.Patient.FullName
            );
        }
    }
}