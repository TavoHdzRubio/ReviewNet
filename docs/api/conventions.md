# Convenciones de la API

## Rutas
- Objetivo: recursos en plural y *kebab-case* (`/api/maintenance-order-statuses`).
- 🟡 Hoy conviven `/api/Equipment` y `/api/User`. Unificar antes de construir el frontend.

## Respuestas
| Operación | Éxito |
|---|---|
| Listar, consultar, editar | 200 |
| Crear | 201 con `Location` apuntando al endpoint de consulta |
| Eliminar | 204 |

- Responder siempre con un DTO `...Response`, nunca con una entidad.
- Paginación: todo listado acepta `pageNumber` (por defecto 1) y `pageSize` (por defecto 10, máximo 100) y responde `{ "items": [...], "totalCount": n }`, donde `totalCount` es el total sin paginar. 🟡 Falta escribir la consulta común (`PaginationQueryableExtensions`).

## Errores (`ProblemDetails`)
| Origen | Código |
|---|---|
| Validación | 400 |
| `InvalidOperationException`, `ArgumentException` | 400 |
| `UnauthorizedAccessException` | 401 |
| Sin permiso | 403 ⬜ |
| `NotFoundException`, `KeyNotFoundException` | 404 |
| Duplicados (`ConflictException`) | 409. 🟡 Usuarios y perfiles aún responden 400 |
| No controlado | 500 |

Un 4xx se registra como Warning sin traza; un 500 como Error con la excepción completa, y su respuesta no incluye el detalle interno.

Pendiente: los errores de validación devuelven la lista de FluentValidation en lugar de `ValidationProblemDetails`.

## Contrato
Swagger UI en `/swagger` (solo en Development). Colección de Postman en `postman/`.
