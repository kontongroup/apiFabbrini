using System.ComponentModel.DataAnnotations;
using backend.Classes;

namespace backend.Entities
{
    public class Specialty : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }


        // Navigation property
        public ICollection<AppUser> Doctors { get; set; } = new List<AppUser>();

        public Specialty() { }

        public Specialty(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public void Update(string name, string? description)
        {
            Name = name;
            Description = description;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}