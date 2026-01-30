namespace backend.Records
{
    public record SpecialtyRegister(
        string Name,
        string Description
    );

    public record SpecialtyUpdate(
        Guid Id,
        string Name,
        string Description
    );

    public record SpecialtyResponse(
        Guid Id,
        string Name,
        string? Description,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}