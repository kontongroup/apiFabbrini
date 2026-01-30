namespace backend.Records
{
    public record PatientRegister(
        string FullName,
        string Email,
        string? PhoneNumber,
        string? BloodType,
        string? Allergies,
        string? MedicalHistory
    );

    public record PatientUpdate(
        string Id,
        string FullName,
        string Email,
        string? PhoneNumber,
        string? BloodType,
        string? Allergies,
        string? MedicalHistory);

    public record PatientResponse(
        string Id,
        string FullName,
        string? Email,
        string? PhoneNumber,
        string? BloodType,
        string? Allergies,
        string? MedicalHistory,
        DateTime CreatedAt,
        DateTime? UpdatedAt);
}