namespace backend.Records
{
    public record DoctorRegister(
        string FullName,
        string Email,
        string? LicenseNumber,
        Guid? SpecialtyId
    );

    public record DoctorUpdate(
        string Id,
        string FullName,
        string Email,
        string? LicenseNumber,
        Guid? SpecialtyId
    );

    public record DoctorResponse(
        string Id,
        string FullName,
        string Email,
        string PhoneNumber,
        string Specialty,
        string LicenseNumber,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}