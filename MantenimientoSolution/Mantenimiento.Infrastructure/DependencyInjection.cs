namespace Mantenimiento.Infrastructure;

using Mantenimiento.Application.Common.Interfaces;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Infrastructure.Authentication;
using Mantenimiento.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
         // 1. Registrar el AppDbContext con SQL Server
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("SilverConnection")));

        // 2. Registrar IAppDbContext para que se pueda inyectar en los casos de uso
        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

        // 3. Registrar el PasswordHasher
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        // 4. Regista las opciones y al proveedor de tokens JWT
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddSingleton<IJwtProvider, JwtProvider>();

        return services;
    }
}