# Arquitectura

## Capas

```mermaid
flowchart TD
    API[MantenimientoApi] --> APP[Mantenimiento.Application]
    API --> INF[Mantenimiento.Infrastructure]
    INF --> APP
    APP --> DOM[Mantenimiento.Domain]
```

| Proyecto | Responsabilidad | No debe |
|---|---|---|
| Domain | Entidades y reglas de negocio | Referenciar otros proyectos o paquetes de infraestructura |
| Application | Casos de uso, DTOs, validadores, interfaces | Conocer HTTP ni el proveedor de base de datos |
| Infrastructure | EF Core, SQL Server, hashing, tokens | Contener reglas de negocio |
| MantenimientoApi | Controladores, autorización, errores, composición | Consultar la base de datos directamente |

La referencia de API a Infrastructure existe solo para registrar dependencias en el arranque.

## Organización de Application
Por funcionalidad: `<Modulo>/{DTOs, UseCases, Validators}`.

## Decisiones relevantes
- Application usa `IAppDbContext` con `DbSet<T>` en lugar de repositorios. Implica una dependencia de Application hacia `Microsoft.EntityFrameworkCore`, aceptada de forma pragmática.
- Los errores se traducen a HTTP en `GlobalExceptionHandler`.

Ver [ADR](adr/README.md).
