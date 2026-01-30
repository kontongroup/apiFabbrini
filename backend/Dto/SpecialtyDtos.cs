
namespace backend.DTOs
{
    public record SpecialtyDto(
        Guid Id,
        string Name,
        string? Description,
        DateTime CreatedAt
    );

    public record SpecialtyCreateDto(
        string Name,
        string? Description
    );

    public record SpecialtyUpdateDto(
        string Name,
        string? Description
    );
}