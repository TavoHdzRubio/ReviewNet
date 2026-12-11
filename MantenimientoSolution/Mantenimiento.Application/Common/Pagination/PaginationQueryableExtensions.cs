using Mantenimiento.Application.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.Common.Pagination;

public static class PaginationQueryableExtensions
{
    /// <summary>
    /// Devuelve la página pedida y el total de registros de la consulta.
    /// </summary>
    /// <param name="query">Consulta ya filtrada, ordenada y proyectada al DTO de respuesta.</param>
    /// <param name="pageNumber">Número de página, desde 1.</param>
    /// <param name="pageSize">Registros por página.</param>
    public static async Task<PagedResponse<T>> ToPagedResponseAsync<T>(
        this IQueryable<T> query,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var TotalCount = await query.CountAsync(cancellationToken);
        int skip = (pageNumber - 1) * pageSize;
        query = query.Skip(skip).Take(pageSize);
        var items = await query.ToListAsync(cancellationToken);
        // TODO(manual): contar TotalCount sobre la consulta completa (sin paginar) y traer en Items
        // solo la página pedida (saltar las anteriores y tomar pageSize), propagando cancellationToken.
        // throw new NotImplementedException();
        return new PagedResponse<T>(
            items,
            TotalCount
        );
    }
}
