using FluentValidation;
using Mantenimiento.Application.Permissions.DTOs;
using Mantenimiento.Application.Permissions.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace MantenimientoApi.Controllers;

// Seguridad de acceso pendiente: se implementará en una sesión posterior.
[ApiController]
[Route("api/permissions")]
public class PermissionsController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPermissions(
        [FromQuery] GetPermissionsQuery request,
        [FromServices] IValidator<GetPermissionsQuery> validator,
        [FromServices] GetPermissionsUseCase useCase,
        CancellationToken ct
    )
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        return Ok(await useCase.Handle(request, ct));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPermissionById(
        int id,
        [FromServices] IValidator<GetPermissionByIdQuery> validator,
        [FromServices] GetPermissionByIdUseCase useCase,
        CancellationToken ct
    )
    {
        var query = new GetPermissionByIdQuery(id);
        var validationResult = await validator.ValidateAsync(query, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        return Ok(await useCase.Handle(query, ct));
    }

    [HttpPost]
    public async Task<IActionResult> CreatePermission(
        [FromBody] CreatePermissionCommand request,
        [FromServices] IValidator<CreatePermissionCommand> validator,
        [FromServices] CreatePermissionUseCase useCase,
        CancellationToken ct
    )
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        var permission = await useCase.Handle(request, ct);
        return CreatedAtAction(nameof(GetPermissionById), new { id = permission.Id }, permission);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePermission(
        int id,
        [FromBody] UpdatePermissionCommand request,
        [FromServices] IValidator<UpdatePermissionCommand> validator,
        [FromServices] UpdatePermissionUseCase useCase,
        CancellationToken ct
    )
    {
        request.Id = id; // El id de la ruta manda sobre el del cuerpo
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        return Ok(await useCase.Handle(request, ct));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePermission(
        int id,
        [FromServices] IValidator<DeletePermissionCommand> validator,
        [FromServices] DeletePermissionUseCase useCase,
        CancellationToken ct
    )
    {
        var command = new DeletePermissionCommand(id);
        var validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        await useCase.Handle(command, ct);
        return NoContent();
    }
}
