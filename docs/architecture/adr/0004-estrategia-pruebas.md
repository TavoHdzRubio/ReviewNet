# 0004 Estrategia de pruebas

**Estado:** Aceptado (2026-12-10). Aplicado en Application; las pruebas de API siguen pendientes.

## Contexto
Los casos de uso consultan `DbSet<T>` directamente, difícil de simular con mocks. Todo se ejecuta en Docker.

## Decisión
- xUnit en todos los proyectos de prueba.
- Application: SQLite en memoria como base de datos de prueba. No usar el proveedor InMemory de EF Core, que no se comporta como una base relacional.
- API: `WebApplicationFactory` contra un SQL Server de pruebas definido en `compose.yaml`.

## Consecuencias
- SQLite difiere de SQL Server (por ejemplo, mayúsculas y minúsculas en búsquedas). Lo que dependa de ello se prueba en la capa de API.
- Las pruebas de Application necesitan un `DbContext` de prueba que reutilice las configuraciones de Infrastructure.
