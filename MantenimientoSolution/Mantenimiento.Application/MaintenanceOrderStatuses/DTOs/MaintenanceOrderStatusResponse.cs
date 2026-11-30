using MediatR;

namespace Mantenimiento.Application.MaintenanceOrderStatuses.DTOs;

public sealed record MaintenanceOrderStatusResponse(
    int Id,
    string Name
);