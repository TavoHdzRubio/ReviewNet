using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mantenimiento.Application.Common.Exceptions;

namespace MantenimientoApi.Infrastructure;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)  : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // Mapea cada tipo de excepción de tu capa Application a su código HTTP correspondiente
        var (statusCode, title) = exception switch
        {
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Recurso no encontrado"),
            InvalidOperationException => (StatusCodes.Status400BadRequest, "Operación inválida"),
            ArgumentException => (StatusCodes.Status400BadRequest, "Argumento inválido"),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "No autorizado"),
            NotFoundException => (StatusCodes.Status404NotFound, "Recurso no encontrado"),
            ConflictException => (StatusCodes.Status409Conflict, "Conflicto"),
            _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor")
        };

        // Un 4xx es un resultado esperado: se registra sin traza. Solo un 5xx es un error nuestro.
        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Excepción no controlada en {Path}", httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning("Petición rechazada con {StatusCode} en {Path}: {Message}",
                statusCode, httpContext.Request.Path, exception.Message);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode == 500 ? "Error interno del servidor" : exception.Message,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true; // Indica que el error ya fue manejado
    }
}