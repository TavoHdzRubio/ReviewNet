using MediatR;

namespace Mantenimiento.Application.Permissions.DTOs;

public sealed record GetPermissionByIdQuery(int Id) : IRequest<PermissionResponse>;
