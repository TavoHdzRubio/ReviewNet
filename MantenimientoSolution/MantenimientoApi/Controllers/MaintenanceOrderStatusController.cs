using Mantenimiento.Application.MaintenanceOrderStatuses.DTOs;
using Mantenimiento.Application.MaintenanceOrderStatuses.UseCases;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace MantenimientoApi.Controllers;

[ApiController]
[Route("api/maintenance-order-statuses")]
public class MaintenanceOrderStatusController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMaintenanceOrderStatuses(
        [FromQuery] GetMaintenanceOrderStatusRequest request,
        [FromServices] IValidator<GetMaintenanceOrderStatusRequest> validator,
        [FromServices] GetMaintenanceOrderStatusUseCase useCase,
        CancellationToken ct
    )
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await useCase.Handle(request, ct);
        return Ok(result);
    }
}