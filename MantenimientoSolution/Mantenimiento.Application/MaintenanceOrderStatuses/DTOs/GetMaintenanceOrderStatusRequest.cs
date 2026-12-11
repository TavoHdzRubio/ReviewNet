using Mantenimiento.Application.Common.Models;
using MediatR;

namespace Mantenimiento.Application.MaintenanceOrderStatuses.DTOs;

public sealed record GetMaintenanceOrderStatusRequest(
    string? Name,
    int? PageNumber,
    int? PageSize
): IRequest<PagedResponse<MaintenanceOrderStatusResponse>>;