namespace Mantenimiento.Application.Profiles.DTOs;

public sealed record ProfileResponse(
    int Id,
    string Name,
    string Description,
    int NumberUsers,
    bool Active,
    DateTime? UpdatedAt
);