using FluentValidation;
using Mantenimiento.Application.Modules.DTOs;
using Mantenimiento.Application.Modules.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace MantenimientoApi.Controllers;

// Seguridad de acceso pendiente: se implementará en una sesión posterior.
[ApiController]
[Route("api/modules")]
public class ModulesController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetModules(
        [FromQuery] GetModulesQuery request,
        [FromServices] IValidator<GetModulesQuery> validator,
        [FromServices] GetModulesUseCase useCase,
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
    public async Task<IActionResult> GetModuleById(
        int id,
        [FromServices] IValidator<GetModuleByIdQuery> validator,
        [FromServices] GetModuleByIdUseCase useCase,
        CancellationToken ct
    )
    {
        var query = new GetModuleByIdQuery(id);
        var validationResult = await validator.ValidateAsync(query, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        return Ok(await useCase.Handle(query, ct));
    }

    [HttpPost]
    public async Task<IActionResult> CreateModule(
        [FromBody] CreateModuleCommand request,
        [FromServices] IValidator<CreateModuleCommand> validator,
        [FromServices] CreateModuleUseCase useCase,
        CancellationToken ct
    )
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        var module = await useCase.Handle(request, ct);
        return CreatedAtAction(nameof(GetModuleById), new { id = module.Id }, module);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateModule(
        int id,
        [FromBody] UpdateModuleCommand request,
        [FromServices] IValidator<UpdateModuleCommand> validator,
        [FromServices] UpdateModuleUseCase useCase,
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
    public async Task<IActionResult> DeleteModule(
        int id,
        [FromServices] IValidator<DeleteModuleCommand> validator,
        [FromServices] DeleteModuleUseCase useCase,
        CancellationToken ct
    )
    {
        var command = new DeleteModuleCommand(id);
        var validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        await useCase.Handle(command, ct);
        return NoContent();
    }
}
