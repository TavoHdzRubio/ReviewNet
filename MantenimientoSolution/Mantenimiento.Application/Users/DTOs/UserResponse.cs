namespace Mantenimiento.Application.Users.DTOs;

public sealed record UserResponse(
    int Id,
    string FullName,
    string Email,
    string Phone,
    bool Active,
    DateTime? UpdatedAt
);