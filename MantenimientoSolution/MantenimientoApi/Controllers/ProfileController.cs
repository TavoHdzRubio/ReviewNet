using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Mantenimiento.Application.Profiles.DTOs;
using Mantenimiento.Application.Profiles.UseCases;

namespace MantenimientoApi.Controllers;

// 
[ApiController]
[Route("api/[controller]")]
public class ProfileController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetProfiles(
        [FromQuery] GetProfilesQuery request, 
        [FromServices] IValidator<GetProfilesQuery> validator,
        [FromServices] GetProfilesUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }

        var profileList = await useCase.Handle(request, ct);
        return Ok(profileList);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProfileById(int id, 
        [FromServices] GetProfileByIdUseCase useCase,
        [FromServices] IValidator<GetProfileByIdQuery> validator,
        CancellationToken ct
    )
    {
        var request = new GetProfileByIdQuery(Id: id);
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }

        var profile = await useCase.Handle(request, ct);
        return Ok(profile);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProfile(
        [FromBody] CreateProfileCommand request, 
        [FromServices] IValidator<CreateProfileCommand> validator,
        [FromServices] CreateProfileUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }
        var profile = await useCase.Handle(request, ct);
        return CreatedAtAction(nameof(GetProfileById), new { id = profile.Id }, request);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEquipment(int id, 
        [FromBody] UpdateProfileCommand request, 
        [FromServices] IValidator<UpdateProfileCommand> validator,
        [FromServices] UpdateProfileUseCase useCase,
        CancellationToken ct
    )
    {
        request.Id = id;
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }
        var updatedEquipment = await useCase.Handle(request, ct);
        return Ok(CreatedAtAction(nameof(GetProfileById), new { id = request.Id }, request));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEquipment(int id, 
        [FromServices] IValidator<DeleteProfileCommand> validator,
        [FromServices] DeleteProfileUseCase useCase,
        CancellationToken ct
    )
    {
        var request = new DeleteProfileCommand(Id: id);
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }
        await useCase.Handle(request, ct);
        return NoContent();
    }

}