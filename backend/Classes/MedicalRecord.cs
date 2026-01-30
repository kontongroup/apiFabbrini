using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using backend.Classes;

namespace backend.Entities
{
    public class MedicalRecord : BaseEntity
    {
        [Required]
        public string PatientId { get; set; } = string.Empty;

        [Required]
        public string DoctorId { get; set; } = string.Empty;

        [Required]
        public string Diagnosis { get; set; } = string.Empty;

        public string? Treatment { get; set; }
        public string? Prescription { get; set; }
        public string? Notes { get; set; }

        public AppUser? Patient { get; set; }
        public AppUser? Doctor { get; set; }

        public MedicalRecord() { }


        [SetsRequiredMembers]
        public MedicalRecord(
            string patientId,
            string doctorId,
            string diagnosis,
            string? treatment,
            string? prescription,
            string? notes
        )
        {
            PatientId = patientId;
            DoctorId = doctorId;
            Diagnosis = diagnosis;
            Treatment = treatment;
            Prescription = prescription;
            Notes = notes;
        }

        public void UpdateMedicalRecord(
            string patientId,
            string doctorId,
            string diagnosis,
            string? treatment,
            string? prescription,
            string? notes
        )
        {
            PatientId = patientId;
            DoctorId = doctorId;
            Diagnosis = diagnosis;
            Treatment = treatment;
            Prescription = prescription;
            Notes = notes;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}