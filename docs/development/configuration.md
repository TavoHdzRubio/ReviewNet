# Configuración y secretos

## Cómo llega la configuración al contenedor
`.dockerignore` excluye `appsettings*.json` y `.env`, así que las imágenes **no** contienen esos archivos. La configuración llega por variables de entorno desde `compose.yaml`.

| Variable en el equipo | Clave en .NET | Uso |
|---|---|---|
| `MANTENIMIENTO_CONNECTION_STRING` | `ConnectionStrings__SilverConnection` | Cadena de conexión |
| `ASPNETCORE_ENVIRONMENT` | igual | Entorno |
| `JWT_KEY` ⬜ | `Jwt__Key` | Firma de tokens |

## Recomendado para desarrollo local ⬜
Archivo `.env` junto a `compose.yaml`; Docker Compose lo lee automáticamente.

1. Agregar `.env` a un `.gitignore` (hoy ninguno lo excluye).
2. Crear `.env.example`, sin valores reales, y versionarlo.
3. Crear `.env` con el valor real, entre comillas simples para que `$` no se interprete:
   ```dotenv
   MANTENIMIENTO_CONNECTION_STRING='Server=host.docker.internal,1433;Database=MantenimientoDb;User ID=<usuario>;Password=<contraseña>;TrustServerCertificate=True'
   ```
4. En `compose.yaml`, fallar con un mensaje claro si falta la variable, en lugar de enviar una cadena vacía:
   ```yaml
   ConnectionStrings__SilverConnection: ${MANTENIMIENTO_CONNECTION_STRING:?Define la variable en .env}
   ```
5. Quitar la sección con credenciales de `appsettings.json` y **cambiar la contraseña**, porque sigue en el historial de git.

Una variable definida en la terminal tiene prioridad sobre `.env`.

## Otros entornos
`.env` es solo para desarrollo. En un servidor, usar el almacén de secretos de la plataforma o de CI (GitHub Actions Secrets, Azure Key Vault, Docker secrets).

## Buena práctica adicional
Usar un usuario de SQL Server propio de la aplicación, con permisos limitados, en lugar de `sa`.
