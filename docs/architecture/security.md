# Seguridad

> 🟡 Implementado: hashing de contraseñas y generación del JWT. El resto (inicio de sesión, validación del token, refresh token y autorización) es diseño pendiente. **Esta parte la implementa el desarrollador a mano**, no los agentes.

## Contraseñas ✅
PBKDF2 con SHA-512, 100 000 iteraciones, sal de 16 bytes (`PasswordHasher`). OWASP recomienda hoy más iteraciones para SHA-512 (alrededor de 210 000). Al cambiarlo, guarda el número de iteraciones junto al hash para no invalidar contraseñas existentes.

## Sesión
```mermaid
sequenceDiagram
    participant C as Cliente
    participant A as API
    participant D as Base de datos
    C->>A: POST /api/auth/login (correo, contraseña)
    A->>D: Verifica usuario activo y hash
    A-->>C: access token + refresh token
    C->>A: Petición con Bearer token
    A->>D: Consulta permisos vigentes
    A-->>C: 200, 401 o 403
    C->>A: POST /api/auth/refresh
    A->>D: Valida y rota el refresh token
    A-->>C: Tokens nuevos
```

| Elemento | Estado | Detalle |
|---|---|---|
| Access token | ✅ generación | JWT de 15 minutos firmado con HS256; solo identifica (`sub`, `email`), sin permisos |
| Refresh token | ⬜ | Aleatorio y opaco, 7 días, guardado como hash, rotado en cada uso |
| Reuso de un refresh token ya rotado | ⬜ | Revocar toda la sesión |
| Clave de firma | ✅ | Variable `JWT_SECRET_KEY` → `Jwt__SecretKey`, al menos 32 caracteres; la API no arranca sin ella ([Configuración](../development/configuration.md)) |
| Login fallido | ⬜ | Mensaje genérico, límite de intentos (rate limiting) |

### Generación del token ✅
- `IJwtProvider.Generate(User user)` (Application) no recibe permisos, en línea con el [ADR 0003](adr/0003-permisos-por-peticion.md).
- `JwtProvider` y `JwtOptions` están en `Mantenimiento.Infrastructure/Authentication`. `JwtProvider` es singleton.
- Claims: `sub` (id del usuario) y `email`. `jti` está comentado; haría falta para revocar un token concreto.
- `Issuer` y `Audience` valen hoy `MantenimientoApi`: la misma API emite y consume el token. No son secretos.
- Las opciones se validan al arrancar (ver [Configuración](../development/configuration.md)).

### Validación del token ⬜
La verificación en cada petición (`AddAuthentication().AddJwtBearer(...)`) va en la capa API, no en Infrastructure, porque depende de ASP.NET Core. El sitio natural es `AddWebAPI` en `MantenimientoApi/Infrastructure/DependencyInjection.cs`, que ya registra los servicios web. Debe usar `JwtOptions` para que `ValidIssuer`, `ValidAudience` y la clave coincidan con los de la generación.

## Autorización
Decisión: los permisos **se consultan en cada petición** ([ADR 0003](adr/0003-permisos-por-peticion.md)).

Mecanismo sugerido en ASP.NET Core: *policy-based authorization* con un `IAuthorizationRequirement`, un `AuthorizationHandler` y un atributo como `[HasPermission("equipment.create")]`.

- Denegar por defecto (`FallbackPolicy` que exija usuario autenticado).
- 401: sin identidad válida. 403: identidad válida sin permiso.
- Usuario, perfil o permiso inactivo o eliminado no autoriza.

## Pendiente
- Endpoint `POST /api/auth/login` que use `IJwtProvider`.
- Validación del token con `AddJwtBearer` (ver arriba).
- Entidad y migración para refresh tokens.
- `app.UseAuthentication()` y `app.UseAuthorization()`; hoy `UseAuthorization()` está comentado y falta `UseAuthentication()`.
- Revisar el aviso `NU1903` del build: `Microsoft.Bcl.Cryptography 10.0.2` (dependencia transitiva) tiene una vulnerabilidad conocida de severidad alta ([GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg)).
- Primer administrador: crearlo con un proceso de inicialización que lea la contraseña del entorno, no con `HasData`.
