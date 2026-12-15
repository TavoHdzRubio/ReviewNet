using Mantenimiento.Application.RequestMethods.DTOs;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.RequestMethods;

// Todas las consultas del catálogo de métodos viven aquí, para no repetirlas entre casos de uso.
internal static class RequestMethodQueries
{
    public static IQueryable<RequestMethodResponse> BuildList(
        this IQueryable<RequestMethod> methods, string? name)
    {
        // TODO(manual): filtrar por nombre con coincidencia parcial (solo si viene), ordenar por nombre
        // y proyectar a RequestMethodResponse. Devuelve la consulta sin ejecutarla: la paginación la ejecuta.
        if (!string.IsNullOrEmpty(name))
        {
            methods = methods.Where(m => m.Name.Contains(name));
        }
        methods = methods.OrderBy(m => m.Name);
        return methods.Select(m => new RequestMethodResponse(
            m.Id,
            m.Name
        ));
    }

    public static Task<bool> ExistsAsync(
        this IQueryable<RequestMethod> methods, int id, CancellationToken cancellationToken)
    {
        return methods.AnyAsync(m => m.Id == id, cancellationToken);
    }
}
