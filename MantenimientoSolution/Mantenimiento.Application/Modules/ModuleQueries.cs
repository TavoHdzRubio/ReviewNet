using Mantenimiento.Application.Modules.DTOs;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Mantenimiento.Application.Modules;

// Todas las consultas de módulos viven aquí, para no repetirlas entre casos de uso.
internal static class ModuleQueries
{
    public static IQueryable<ModuleResponse> BuildList(this IQueryable<Module> modules, string? name, bool? active)
    {
        modules = modules.Where(m => m.DeletedAt == null);
        if (!string.IsNullOrEmpty(name))
        {
            modules = modules.Where(m => m.Name.Contains(name));
        }
        if (active.HasValue)
        {
            modules = modules.Where(m => m.Active == active);
        }
        modules = modules.OrderBy(m => m.Name);
        return modules.Select(ToResponse);
    }

    public static Task<ModuleResponse?> FindResponseByIdAsync(
        this IQueryable<Module> modules, int id, CancellationToken cancellationToken)
    {
        var query = modules.Where(m => m.Id == id && m.DeletedAt == null).Select(ToResponse);
        return query.SingleOrDefaultAsync(cancellationToken);
    }

    public static Task<bool> NameExistsAsync(
        this IQueryable<Module> modules, string name, int? excludedId, CancellationToken cancellationToken)
    {
        return modules.AnyAsync(m => m.Name == name && m.Id != excludedId && m.DeletedAt == null, cancellationToken);
    }

    public static Task<Module?> FindForUpdateAsync(
        this IQueryable<Module> modules, int id, CancellationToken cancellationToken)
    {
        return modules.FirstOrDefaultAsync(m => m.Id == id && m.DeletedAt == null, cancellationToken);
    }

    public static Task<Module?> FindModuleForPermissionAsync(
        this IQueryable<Module> modules, int id, CancellationToken cancellationToken)
    {
        // TODO(manual): traer el módulo no borrado con ese id (sin seguimiento; se necesita su Name y su Active)
        // para validar el módulo destino de un permiso, o null si no existe o está borrado.
        return modules.AsNoTracking().SingleOrDefaultAsync(m => m.Id == id && m.DeletedAt == null, cancellationToken);
    }

    public static Task<Module?> FindForDeleteAsync(
        this IQueryable<Module> modules, int id, CancellationToken cancellationToken)
    {
        return modules.Include(m => m.Permissions).ThenInclude(p => p.ProfilePermissions)
            .FirstOrDefaultAsync(m => m.Id == id && m.DeletedAt == null, cancellationToken);
    }

    private static readonly Expression<Func<Module, ModuleResponse>> ToResponse = m => new ModuleResponse(
        m.Id, m.Name, m.Description, m.Active, m.Permissions.Count(p => p.DeletedAt == null), m.CreatedAt, m.UpdatedAt
    );
}
