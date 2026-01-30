namespace backend.Records
{
    public record MedicalRecordRegister(
        string PatientId,
        string DoctorId,
        string Diagnosis,
        string? Treatment,
        string? Prescription,
        string? Notes
    );

    public record MedicalRecordUpdate(
        Guid Id,
        string PatientId,
        string DoctorId,
        string Diagnosis,
        string? Treatment,
        string? Prescription,
        string? Notes
    );

    public record MedicalRecordResponse(
        Guid Id,
        string PatientId,
        string DoctorId,
        string Diagnosis,
        string? Treatment,
        string? Prescription,
        string? Notes,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}