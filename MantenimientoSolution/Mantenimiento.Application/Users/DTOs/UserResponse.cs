namespace Mantenimiento.Application.Users.DTOs;

public sealed record UserResponse(
    int Id,
    string Name,
    string LastName,
    string Email,
    string Phone,
    bool Active,
    DateTime? UpdatedAt,
    DateTime? LastLogin,
    int? ProfileId,
    string ProfileName
);