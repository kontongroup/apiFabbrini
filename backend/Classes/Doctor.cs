using backend.Entities;

namespace backend.Classes
{
    public class Doctor : BaseEntity
    {
        public string Crm { get; set; }
        public string FullName { get; set; }

        public Guid? SpecialtyId { get; set; }
        public Specialty? Specialty { get; set; }

        public Doctor(string crm, string fullName, Guid? specialtyId)
        {
            Crm = crm;
            FullName = fullName;
            SpecialtyId = specialtyId;
        }

        public void Update(string fullName, string crm, Guid? specialtyId)
        {
            FullName = fullName;
            Crm = crm;

            if (Specialty != null) SpecialtyId = specialtyId;

            UpdatedAt = DateTime.UtcNow;
        }
    }
}
