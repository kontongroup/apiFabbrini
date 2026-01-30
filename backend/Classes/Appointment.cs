using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using backend.Classes;
using backend.Enums;

namespace backend.Entities
{
    public class Appointment : BaseEntity
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public DateTime AppointmentDateTime { get; set; }
        public int DurationMinutes { get; set; }
        public AppointmentStatus Status { get; set; }
        public string? Reason { get; set; }
        public string? Notes { get; set; }


        [Required]
        public string DoctorId { get; set; } = string.Empty;
        public AppUser? Doctor { get; set; }


        [Required]
        public string PatientId { get; set; } = string.Empty;
        public AppUser? Patient { get; set; }


        [SetsRequiredMembers]
        public Appointment(
            string title,
            DateTime appointmentDateTime,
            int durationMinutes,
            AppointmentStatus status,
            string? reason,
            string? notes,
            string doctorId,
            string patientId
        )
        {
            Title = title;
            AppointmentDateTime = appointmentDateTime;
            DurationMinutes = durationMinutes;
            Status = status;
            Reason = reason;
            Notes = notes;
            DoctorId = doctorId;
            PatientId = patientId;
        }

        public void UpdateAppointment(
            string title,
            DateTime appointmentDateTime,
            int durationMinutes,
            AppointmentStatus status,
            string? reason,
            string? notes,
            string doctorId,
            string patientId
        )
        {
            Title = title;
            AppointmentDateTime = appointmentDateTime;
            DurationMinutes = durationMinutes;
            Status = status;
            Reason = reason;
            Notes = notes;
            DoctorId = doctorId;
            PatientId = patientId;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}