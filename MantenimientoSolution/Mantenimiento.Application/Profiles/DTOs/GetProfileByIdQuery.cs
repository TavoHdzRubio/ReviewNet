using Mantenimiento.Domain.Entities;
using MediatR;

namespace Mantenimiento.Application.Profiles.DTOs;

public sealed record GetProfileByIdQuery(int Id) : IRequest<Profile>;