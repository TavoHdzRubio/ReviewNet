namespace MantenimientoApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddWebAPI(this IServiceCollection services)
    {
        // Add services to the container.
        services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        services.AddOpenApi();

        // Registro del Manejador Global de Excepciones y ProblemDetails
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        // Swagger configuration
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }
}