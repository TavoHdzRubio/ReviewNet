using MediatR;

namespace Mantenimiento.Application.Profiles.DTOs;

public sealed record DeleteProfileCommand(int Id) : IRequest<ProfileResponse>;

