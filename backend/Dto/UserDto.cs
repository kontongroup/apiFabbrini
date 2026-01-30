using backend.Enums;

namespace backend.DTOs
{
    public record UserDto(
        string Id,
        string FullName,
        string Email,
        string? PhoneNumber,
        UserType UserType,
        DateTime? DateOfBirth,
        string? Address,
        string? ProfilePicture,
        string? LicenseNumber,
        Guid? SpecialtyId,
        string? BloodType,
        string? Allergies,
        string? MedicalHistory,
        SpecialtyDto? Specialty,
        DateTime? CreatedAt
    );

    public record UserUpdateDto(
        string? FullName,
        string? Email,
        string? PhoneNumber,
        DateTime? DateOfBirth,
        string? Address,
        string? ProfilePicture,
        string? LicenseNumber,
        Guid? SpecialtyId,
        string? BloodType,
        string? Allergies,
        string? MedicalHistory
    );
}