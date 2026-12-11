using MediatR;

namespace Mantenimiento.Application.Modules.DTOs;

public sealed record GetModuleByIdQuery(int Id) : IRequest<ModuleResponse>;
