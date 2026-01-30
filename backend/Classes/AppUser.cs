using System.ComponentModel.DataAnnotations;
using backend.Entities;
using backend.Enums;
using Microsoft.AspNetCore.Identity;

namespace backend.Classes
{
    public class AppUser : IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;


        [Required]
        public UserType UserType { get; set; } = UserType.Patient;


        // Common fields
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? ProfilePicture { get; set; }
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; set; }


        // Doctor-specific fields
        public string? LicenseNumber { get; set; }
        public Guid? SpecialtyId { get; set; }


        // Patient-specific fields
        public string? BloodType { get; set; }
        public string? Allergies { get; set; }
        public string? MedicalHistory { get; set; }


        // Navigation properties
        public Specialty? Specialty { get; set; }
        public ICollection<Appointment> DoctorAppointments { get; set; } = new List<Appointment>();
        public ICollection<Appointment> PatientAppointments { get; set; } = new List<Appointment>();
        public ICollection<MedicalRecord> DoctorMedicalRecords { get; set; } = new List<MedicalRecord>();
        public ICollection<MedicalRecord> PatientMedicalRecords { get; set; } = new List<MedicalRecord>();


        public AppUser()
        {
            CreatedAt = DateTime.UtcNow;
        }
    }
}
