using System.ComponentModel.DataAnnotations;

namespace backend.Classes
{
    public class Patient : BaseEntity
    {
        [RegularExpression(@"^\d{11}$", ErrorMessage = "CPF must be exactly 11 digits")]
        public string CPF { get; set; }

        public string FullName { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        public Patient() { }

        public Patient(string cpf, string fullName, string email, string phoneNumber)
        {
            CPF = cpf;
            FullName = fullName;
            Email = email;
            PhoneNumber = phoneNumber;
        }

        public void Update(string cpf, string fullName, string email, string phoneNumber)
        {
            CPF = cpf;
            FullName = fullName;
            Email = email;
            PhoneNumber = phoneNumber;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
