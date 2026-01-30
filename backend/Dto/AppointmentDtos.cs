using System.ComponentModel.DataAnnotations;
using backend.Enums;

namespace backend.DTOs
{
    public record AppointmentDto(
        Guid Id,
        string Title,
        DateTime AppointmentDateTime,
        int DurationMinutes,
        AppointmentStatus Status,
        string? Reason,
        string? Notes,
        string DoctorId,
        string PatientId,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        string DoctorName,
        string PatientName
    //UserDto? Doctor,
    //UserDto? Patient
    );

    public record AppointmentCreateDto(
        [Required] string Title,

        [Required]
        [FutureDateValidation]
        DateTime AppointmentDateTime,

        [Required]
        [Range(15, 240)]
        int DurationMinutes,

        string? Reason,
        string? Notes,
        [Required] string DoctorId,
        [Required] string PatientId
    );

    public record AppointmentUpdateDto(
        string? Title,
        DateTime? AppointmentDateTime,
        int? DurationMinutes,
        string? Reason,
        string? Notes,
        AppointmentStatus? Status
    );

    public record AppointmentStatusChangeDto(
        [Required] AppointmentStatus Status
    );

    public class FutureDateValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime dateTime && dateTime < DateTime.UtcNow)
            {
                return new ValidationResult("Appointment date must be in the future");
            }

            return ValidationResult.Success;
        }
    }
}