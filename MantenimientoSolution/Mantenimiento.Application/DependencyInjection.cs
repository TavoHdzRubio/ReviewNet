namespace Mantenimiento.Application;

using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Mantenimiento.Application.Equipment.UseCases;
using MediatR;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();
        // Registra automáticamente todos los validadores de FluentValidation en este proyecto
        services.AddValidatorsFromAssembly(assembly);

        // Registra automáticamente todos los manejadores de MediatR en este proyecto
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly)); // typeof(DependencyInjection).Assembly)

        // Registra TODOS los UseCases automáticamente (cualquier clase que termine en "UseCase")
        var useCaseTypes = assembly.GetTypes().Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("UseCase"));
        foreach (var type in useCaseTypes)
        {
            services.AddScoped(type);
        }

        return services;
    }
}
