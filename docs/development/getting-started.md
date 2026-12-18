# Puesta en marcha

Todo se ejecuta en Docker Desktop. No ejecutes `dotnet run`, `dotnet test` ni `dotnet ef` en el equipo anfitrión: bloquea las DLL.

## Requisitos
- Docker Desktop.
- SQL Server accesible desde los contenedores como `host.docker.internal,1433`.
- Un archivo `.env` en `MantenimientoSolution/` con `MANTENIMIENTO_CONNECTION_STRING` y `JWT_SECRET_KEY` (al menos 32 caracteres). Sin la segunda, Docker Compose se detiene con un mensaje. Ver [Configuración](configuration.md).

## Comandos
Desde `MantenimientoSolution/`:

| Tarea | Comando |
|---|---|
| API (puerto 8080) | `docker compose up --build mantenimiento-api` |
| API en desarrollo con recarga (puerto 8081) | `docker compose --profile dev up --build --watch mantenimiento-api-dev` |
| Pruebas | `docker compose run --rm --build unit-tests` |
| Detener | `docker compose down` |

Swagger: `http://localhost:8080/swagger` o `http://localhost:8081/swagger`.

Migraciones: ver [Base de datos](database.md).
