using MediatR;

namespace Mantenimiento.Application.Permissions.DTOs;

public sealed record DeletePermissionCommand(int Id) : IRequest;
