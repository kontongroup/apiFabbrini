using backend.Classes;
using backend.DTOs;

namespace backend.Extensions
{
    public static class UserExtensions
    {
        public static UserDto? ToDto(this AppUser user)
        {
            if (user is null)
                return null;

            return new UserDto(
                Id: user.Id,
                FullName: user.FullName,
                Email: string.IsNullOrEmpty(user.Email) ? "" : user.Email,
                PhoneNumber: user.PhoneNumber,
                UserType: user.UserType,
                DateOfBirth: user.DateOfBirth,
                Address: user.Address,
                ProfilePicture: user.ProfilePicture,
                LicenseNumber: user.LicenseNumber,
                SpecialtyId: user.SpecialtyId,
                Specialty: user.Specialty?.ToDto(),
                BloodType: user.BloodType,
                Allergies: user.Allergies,
                MedicalHistory: user.MedicalHistory,
                CreatedAt: user.CreatedAt
            );
        }
    }
}