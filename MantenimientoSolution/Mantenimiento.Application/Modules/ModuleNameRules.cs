using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.Modules;

// Regla de nombre único, compartida por crear y editar.
internal static class ModuleNameRules
{
    public static async Task EnsureNameIsFreeAsync(
        IAppDbContext context, string name, int? excludedId, CancellationToken cancellationToken)
    {
        if (await context.Module.NameExistsAsync(name, excludedId, cancellationToken))
        {
            throw NameTaken(name);
        }
    }

    // Si dos peticiones pasan a la vez la comprobación previa, el índice único rechaza la segunda.
    public static async Task SaveEnsuringUniqueNameAsync(
        IAppDbContext context, string name, int? excludedId, CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Se vuelve a consultar para no depender de los códigos de error de un proveedor concreto.
            await EnsureNameIsFreeAsync(context, name, excludedId, cancellationToken);
            throw;
        }
    }

    private static ConflictException NameTaken(string name) =>
        new($"Ya existe un módulo con el nombre '{name}'.");
}
