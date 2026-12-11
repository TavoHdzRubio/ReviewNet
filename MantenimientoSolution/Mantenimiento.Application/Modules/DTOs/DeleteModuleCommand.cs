using MediatR;

namespace Mantenimiento.Application.Modules.DTOs;

public sealed record DeleteModuleCommand(int Id) : IRequest;
