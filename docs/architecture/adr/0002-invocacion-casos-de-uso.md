# 0002 Cómo invocar los casos de uso

**Estado:** Propuesto

## Contexto
Los casos de uso implementan `IRequestHandler` de MediatR, pero los controladores inyectan la clase concreta y llaman a `Handle`. Además cada acción repite la validación. Hay dos registros: el de MediatR y uno manual por el sufijo `UseCase`.

No existe un único estándar. Las tres formas siguientes se usan en la industria.

| Opción | El controlador recibe | A favor | En contra |
|---|---|---|---|
| A. Clase concreta (actual) | `CreateUserUseCase` | Simple y explícita | Sin punto común para validación o logging |
| B. Mediador | `ISender` | Muy extendida en .NET; *pipeline behaviors* | Indirección; licencia |
| C. Interfaz propia | `ICommandHandler<TCommand,TResult>` | Sin librerías; decoradores | Hay que construir y registrar la infraestructura |

Inyectar la clase concreta no es incorrecto. Lo incoherente es depender de MediatR sin usar el mediador.

## Decisión propuesta
Opción B: `ISender` con un `ValidationBehavior`.

```csharp
// Controlador
public async Task<IActionResult> Create(
    CreateUserCommand command, ISender sender, CancellationToken ct)
{
    var user = await sender.Send(command, ct);
    return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
}

// Application: valida todas las peticiones en un solo lugar
public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var failures = new List<ValidationFailure>();
        foreach (var validator in validators)
            failures.AddRange((await validator.ValidateAsync(request, ct)).Errors);

        if (failures.Count > 0) throw new ValidationException(failures);

        return await next(ct);
    }
}

// Registro
services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});
```

## Consecuencias si se acepta
- `GlobalExceptionHandler` debe traducir `ValidationException` a 400.
- Se elimina el registro manual por sufijo `UseCase`.
- Los comandos cuyo tipo de respuesta no coincide con lo que se envía deben corregirse (por ejemplo `UpdateEquipmentRequest` hereda de `CreateEquipmentRequest` e implementa dos `IRequest`).
- MediatR 13 o posterior tiene licencia dual (código abierto RPL-1.5 o comercial, con edición gratuita para quien califique). Revisar los términos vigentes antes de usarlo fuera del entrenamiento. Alternativa: opción C.
- La migración se hace en un solo cambio, para no mezclar dos estilos.

Mientras siga en estado propuesto, el código nuevo sigue la opción A.
