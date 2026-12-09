namespace MantenimientoApi.Controllers;

using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Mantenimiento.Application.Equipment.DTOs;
using Mantenimiento.Application.Equipment.UseCases;

[ApiController]
[Route("api/[controller]")]
public class EquipmentController : ControllerBase
{
    
    [HttpGet]
    public async Task<IActionResult> GetAllEquipment(
        [FromQuery] GetEquipmentsRequest request, 
        [FromServices] IValidator<GetEquipmentsRequest> validator,
        [FromServices] GetEquipmentsUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }

        var equipmentList = await useCase.Handle(request, ct);
        return Ok(equipmentList);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEquipmentById(int id, 
        [FromServices] GetEquipmentByIdUseCase useCase,
        [FromServices] IValidator<GetEquipmentByIdRequest> validator,
        CancellationToken ct
    )
    {
        var request = new GetEquipmentByIdRequest(Id: id);
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }

        var equipment = await useCase.Handle(request, ct);
        return Ok(equipment);
    }

    [HttpPost]
    public async Task<IActionResult> CreateEquipment(
        [FromBody] CreateEquipmentRequest request, 
        [FromServices] IValidator<CreateEquipmentRequest> validator,
        [FromServices] CreateEquipmentUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }
        
        int? createdEquipmentId = await useCase.Handle(request, ct);
        return CreatedAtAction(nameof(GetEquipmentById), new { id = createdEquipmentId }, request);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEquipment(int id, 
        [FromBody] UpdateEquipmentRequest request, 
        [FromServices] IValidator<UpdateEquipmentRequest> validator,
        [FromServices] UpdateEquipmentUseCase useCase,
        CancellationToken ct
    )
    {
        var command = new UpdateEquipmentRequest
        (
            Id: id,
            Code: request.Code,
            Name: request.Name,
            Area: request.Area,
            Active: request.Active
        );
        var result = await validator.ValidateAsync(command);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }
        
        var updatedEquipment = await useCase.Handle(command, ct);
        return Ok(CreatedAtAction(nameof(GetEquipmentById), new { id = command.Id }, command));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEquipment(int id, 
        [FromServices] IValidator<DeleteEquipmentRequest> validator,
        [FromServices] DeleteEquipmentUseCase useCase,
        CancellationToken ct
    )
    {
        var request = new DeleteEquipmentRequest(Id: id);
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }

        await useCase.Handle(new DeleteEquipmentRequest(Id: id), ct);
        return NoContent();
    }
}