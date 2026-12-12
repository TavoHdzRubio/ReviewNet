using FluentValidation;
using Mantenimiento.Application.RequestMethods.DTOs;
using Mantenimiento.Application.RequestMethods.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace MantenimientoApi.Controllers;

// Catálogo fijo y no administrable: solo se puede listar.
// Seguridad de acceso pendiente: se implementará en una sesión posterior.
[ApiController]
[Route("api/request-methods")]
public class RequestMethodsController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetRequestMethods(
        [FromQuery] GetRequestMethodsQuery request,
        [FromServices] IValidator<GetRequestMethodsQuery> validator,
        [FromServices] GetRequestMethodsUseCase useCase,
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
}
