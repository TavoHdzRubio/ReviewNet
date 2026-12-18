using Mantenimiento.Domain.Entities;

namespace Mantenimiento.Application.Common.Interfaces;

public interface IJwtProvider
{
    string Generate(User user);
}