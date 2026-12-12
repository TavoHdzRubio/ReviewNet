using Mantenimiento.Application.RequestMethods.DTOs;
using Mantenimiento.Domain.Entities;

namespace Mantenimiento.Application.RequestMethods;

// Todas las consultas del catálogo de métodos viven aquí, para no repetirlas entre casos de uso.
internal static class RequestMethodQueries
{
    public static IQueryable<RequestMethodResponse> BuildList(
        this IQueryable<RequestMethod> methods, string? name)
    {
        // TODO(manual): filtrar por nombre con coincidencia parcial (solo si viene), ordenar por nombre
        // y proyectar a RequestMethodResponse. Devuelve la consulta sin ejecutarla: la paginación la ejecuta.
        throw new NotImplementedException();
    }

    public static Task<bool> ExistsAsync(
        this IQueryable<RequestMethod> methods, int id, CancellationToken cancellationToken)
    {
        // TODO(manual): saber si existe un método con ese id.
        throw new NotImplementedException();
    }
}
