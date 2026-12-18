using MediatR;

namespace Mantenimiento.Application.Auth.DTOs;

public sealed record LoginCommand (
    string Email,
    string Password
) : IRequest<LoginResponse>;