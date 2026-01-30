using backend.DTOs;
using backend.Entities;

namespace backend.Extensions
{
    public static class SpecialtyExtensions
    {
        public static SpecialtyDto? ToDto(this Specialty specialty)
        {
            if (specialty is null)
                return null;

            return new SpecialtyDto(
                Id: specialty.Id,
                Name: specialty.Name,
                Description: specialty.Description,
                CreatedAt: specialty.CreatedAt
            );
        }
    }
}