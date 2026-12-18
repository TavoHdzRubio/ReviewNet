namespace Mantenimiento.Application.Auth.DTOs;

public sealed record LoginResponse(
    string Token,
    string Email,
    string ProfileName
);
