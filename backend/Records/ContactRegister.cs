namespace backend.Records
{
    public record ContactRegister(
        string Name,
        string Email,
        string CellPhone,
        string Phone,
        bool IsFavorite
    );

    public record ContactUpdate(
        Guid Id,
        string Name,
        string Email,
        string CellPhone,
        string Phone,
        bool IsFavorite,
        bool IsActive
    );

    public record ContactResponse(
        Guid Id,
        string Name,
        string Email,
        string CellPhone,
        string Phone,
        bool IsFavorite,
        bool IsActive,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}