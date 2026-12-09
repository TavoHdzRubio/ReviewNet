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
- Paginación: `pageNumber` y `pageSize`, con valores por defecto y máximo. 🟡

## Errores (`ProblemDetails`)
| Origen | Código |
|---|---|
| Validación | 400 |
| `InvalidOperationException`, `ArgumentException` | 400 |
| `UnauthorizedAccessException` | 401 |
| Sin permiso | 403 ⬜ |
| `NotFoundException`, `KeyNotFoundException` | 404 |
| Duplicados | 409 ⬜ (hoy 400) |
| No controlado | 500 |

Pendiente: los errores de validación devuelven la lista de FluentValidation en lugar de `ValidationProblemDetails`, y el 500 expone `exception.Message`.

## Contrato
Swagger UI en `/swagger` (solo en Development). Colección de Postman en `postman/`.
