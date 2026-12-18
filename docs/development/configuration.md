# Configuración y secretos

## Cómo llega la configuración al contenedor
`.dockerignore` excluye `appsettings*.json` y `.env`, así que las imágenes **no** contienen esos archivos. La configuración llega por variables de entorno desde `compose.yaml`.

> Consecuencia: un valor que solo esté en `appsettings.json` **no llega al contenedor**. Todo lo que la API necesite debe estar en `compose.yaml`. Con JWT esto hizo fallar el arranque hasta que se añadieron `Issuer`, `Audience` y la expiración al `compose.yaml`.

| Variable | Clave en .NET | Origen | Uso |
|---|---|---|---|
| `MANTENIMIENTO_CONNECTION_STRING` | `ConnectionStrings__SilverConnection` | `.env` | Cadena de conexión (secreto) |
| `JWT_SECRET_KEY` ✅ | `Jwt__SecretKey` | `.env` | Clave de firma de tokens (secreto) |
| (fija en `compose.yaml`) | `Jwt__Issuer` | `compose.yaml` | Quién emite el token. Hoy `MantenimientoApi` |
| (fija en `compose.yaml`) | `Jwt__Audience` | `compose.yaml` | Para quién es el token. Hoy `MantenimientoApi` |
| (fija en `compose.yaml`) | `Jwt__ExpirationInMinutes` | `compose.yaml` | Vida del access token. Hoy `15` |
| `ASPNETCORE_ENVIRONMENT` | igual | `compose.yaml` | Entorno |

`Jwt__SecretKey` y las demás se enlazan a `JwtOptions` (`Mantenimiento.Infrastructure/Authentication`). El doble guion bajo equivale a `:` en la configuración de .NET.

### Validación al arrancar
`JwtOptions` lleva atributos de validación y se registra con `ValidateDataAnnotations().ValidateOnStart()`. Si falta algo, la API **no arranca** y el error dice qué campo:

| Propiedad | Regla |
|---|---|
| `SecretKey` | Obligatoria, al menos 32 caracteres (HS256 exige 256 bits) |
| `Issuer`, `Audience` | Obligatorias |
| `ExpirationInMinutes` | Entre 1 y `int.MaxValue` |

Los mismos valores `Issuer` y `Audience` deben usarse al validar el token (`AddJwtBearer`) ⬜.

## Desarrollo local
Archivo `.env` en `MantenimientoSolution/`, junto a `compose.yaml`; Docker Compose lo lee automáticamente. Está excluido de git por `MantenimientoSolution/.gitignore`.

1. ✅ `.env` en `.gitignore` (`MantenimientoSolution/.gitignore` y `MantenimientoApi/.gitignore`).
2. ✅ `MantenimientoSolution/.env.example`, sin valores reales y versionado. Cópialo como `.env` y completa los valores.
3. ✅ Crear `.env` con los valores reales, entre comillas simples para que `$` no se interprete:
   ```dotenv
   MANTENIMIENTO_CONNECTION_STRING='Server=host.docker.internal,1433;Database=MantenimientoDb;User ID=<usuario>;Password=<contraseña>;TrustServerCertificate=True'
   JWT_SECRET_KEY='<clave aleatoria de al menos 32 caracteres>'
   ```
   Para generar la clave: `openssl rand -base64 48`. No reutilices la de otro entorno.
4. 🟡 En `compose.yaml`, fallar con un mensaje claro si falta la variable en lugar de enviar una cadena vacía. Hecho para `JWT_SECRET_KEY`:
   ```yaml
   Jwt__SecretKey: ${JWT_SECRET_KEY:?Define JWT_SECRET_KEY en .env}
   ```
   Pendiente para la cadena de conexión, que hoy usa `${MANTENIMIENTO_CONNECTION_STRING:-}`:
   ```yaml
   ConnectionStrings__SilverConnection: ${MANTENIMIENTO_CONNECTION_STRING:?Define la variable en .env}
   ```
5. 🟡 Quitar la sección con credenciales de `appsettings.json` y **cambiar la contraseña**, porque sigue en el historial de git. `SilverConnection` ya no lleva contraseña, pero `appsettings.json` conserva la cadena `sa` vacía y `DefaultConnection`.

Una variable definida en la terminal tiene prioridad sobre `.env`.

`compose.yaml` aplica `:?` a `JWT_SECRET_KEY` en toda la solución. Si falta en `.env`, también fallan comandos de otros servicios (migraciones, pruebas), no solo la API.

### `appsettings.json` y `appsettings.Development.json`
Ambos tienen una sección `Jwt` con `Issuer`, `Audience` y `ExpirationInMinutes`. Dentro de Docker no se usan (ver arriba); solo servirían fuera de Docker, que este proyecto no usa. Si cambias un valor, cámbialo también en `compose.yaml`.

## Otros entornos
`.env` es solo para desarrollo. En un servidor, usar el almacén de secretos de la plataforma o de CI (GitHub Actions Secrets, Azure Key Vault, Docker secrets). Se inyecta la misma variable `Jwt__SecretKey`; el código no cambia. Usa una clave distinta en cada entorno.

## Buena práctica adicional
Usar un usuario de SQL Server propio de la aplicación, con permisos limitados, en lugar de `sa`.
