using FluentValidation;
using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Application.Users.UserCases;
using Microsoft.AspNetCore.Mvc;

namespace MantenimientoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult>GetUsers(
        [FromQuery] GetUsersQuery request, 
        [FromServices] IValidator<GetUsersQuery> validator,
        [FromServices] GetUsersUseCase useCase,
        CancellationToken ct
    )
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        var users = await useCase.Handle(request, ct);
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(
        int id, 
        [FromServices] IValidator<GetUserByIdQuery> validator,
        [FromServices] GetUserByIdUseCase useCase,
        CancellationToken ct
    )
    {
        var query = new GetUserByIdQuery { Id = id };
        var validationResult = await validator.ValidateAsync(query, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        var user = await useCase.Handle(query, ct);
        if (user == null)
        {
            return NotFound();
        }
        return Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserCommand request, 
        [FromServices] IValidator<CreateUserCommand> validator,
        [FromServices] CreateUserUseCase useCase,
        CancellationToken ct
    )
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        var userResponse = await useCase.Handle(request, ct);
        return CreatedAtAction(nameof(GetUserById), new { id = userResponse.Id }, userResponse);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(
        int id,
        [FromBody] UpdateUserCommand request,
        [FromServices] IValidator<UpdateUserCommand> validator,
        [FromServices] UpdateUserUseCase useCase,
        CancellationToken ct
    )
    {
        request.Id = id; // Ensure the request has the correct Id
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        var userResponse = await useCase.Handle(request, ct);
        if (userResponse == null)
        {
            return NotFound();
        }
        return Ok(userResponse);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(
        int id,
        [FromServices] IValidator<DeleteUserCommand> validator,
        [FromServices] DeleteUserUseCase useCase,
        CancellationToken ct
    )
    {
        var command = new DeleteUserCommand(id);
        var validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        var result = await useCase.Handle(command, ct);
        if (result == null)
        {
            return NotFound();
        }
        return NoContent();
    }
}