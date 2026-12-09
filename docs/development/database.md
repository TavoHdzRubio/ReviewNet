# Base de datos

SQL Server con EF Core 10, *code first*. Configuración por entidad en `Mantenimiento.Infrastructure/Persistence/Configurations`.

## Migraciones
El servicio `infrastructure-migrations` ejecuta `dotnet ef` y monta la carpeta `Migrations`, así que los archivos generados quedan en tu repositorio. Desde `MantenimientoSolution/`:

```bash
# Crear
docker compose run --rm --build infrastructure-migrations migrations add <Nombre> --project Mantenimiento.Infrastructure --startup-project MantenimientoApi

# Revisar el SQL
docker compose run --rm --build infrastructure-migrations migrations script --idempotent --project Mantenimiento.Infrastructure --startup-project MantenimientoApi

# Aplicar
docker compose run --rm --build infrastructure-migrations database update --project Mantenimiento.Infrastructure --startup-project MantenimientoApi
```

## Reglas
- Nombre descriptivo en PascalCase (`AgregarRefreshTokens`).
- No editar ni borrar una migración ya aplicada o compartida: crear otra.
- Revisar la migración antes de aplicarla, sobre todo si elimina columnas.
- Los datos semilla con `HasData` usan valores fijos (sin `DateTime.UtcNow`).
