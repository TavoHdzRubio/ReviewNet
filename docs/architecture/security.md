# Seguridad

> ⬜ Diseño pendiente de implementar, salvo el hashing. **Esta parte la implementa el desarrollador a mano**, no los agentes.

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

| Elemento | Propuesta |
|---|---|
| Access token | JWT de 15 minutos; solo identifica (`sub`, `email`), sin permisos |
| Refresh token | Aleatorio y opaco, 7 días, guardado como hash, rotado en cada uso |
| Reuso de un refresh token ya rotado | Revocar toda la sesión |
| Clave de firma | Variable de entorno `Jwt__Key`, al menos 32 bytes |
| Login fallido | Mensaje genérico, límite de intentos (rate limiting) |

## Autorización
Decisión: los permisos **se consultan en cada petición** ([ADR 0003](adr/0003-permisos-por-peticion.md)).

Mecanismo sugerido en ASP.NET Core: *policy-based authorization* con un `IAuthorizationRequirement`, un `AuthorizationHandler` y un atributo como `[HasPermission("equipment.create")]`.

- Denegar por defecto (`FallbackPolicy` que exija usuario autenticado).
- 401: sin identidad válida. 403: identidad válida sin permiso.
- Usuario, perfil o permiso inactivo o eliminado no autoriza.

## Pendiente
- Entidad y migración para refresh tokens.
- `app.UseAuthentication()` y `app.UseAuthorization()` (hoy comentado).
- Primer administrador: crearlo con un proceso de inicialización que lea la contraseña del entorno, no con `HasData`.
