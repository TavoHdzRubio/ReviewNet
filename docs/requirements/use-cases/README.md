# Catálogo de casos de uso

Cada caso de uso protegido tiene una **clave de permiso** `modulo.accion` (se guarda en `Permission.Key`). Las claves son una propuesta hasta implementar la autorización.

| Módulo | Caso de uso | Endpoint actual | Clave propuesta | Estado |
|---|---|---|---|---|
| Equipos | Listar | `GET /api/Equipment` | `equipment.list` | ✅ |
| Equipos | Consultar | `GET /api/Equipment/{id}` | `equipment.read` | ✅ |
| Equipos | Crear | `POST /api/Equipment` | `equipment.create` | ✅ |
| Equipos | Editar | `PUT /api/Equipment/{id}` | `equipment.update` | ✅ |
| Equipos | Eliminar | `DELETE /api/Equipment/{id}` | `equipment.delete` | ✅ |
| Estados de orden | Listar | `GET /api/maintenance-order-statuses` | `order-statuses.list` | ✅ |
| Usuarios | Listar | `GET /api/User` | `users.list` | ✅ |
| Usuarios | Consultar | `GET /api/User/{id}` | `users.read` | 🟡 no compila |
| Usuarios | Crear | `POST /api/User` | `users.create` | 🟡 |
| Usuarios | Editar | `PUT /api/User/{id}` | `users.update` | ✅ |
| Usuarios | Eliminar | `DELETE /api/User/{id}` | `users.delete` | ✅ |
| Perfiles | Listar, consultar, crear, editar, eliminar | `/api/Profile` | `profiles.*` | 🟡 |
| Módulos | Listar | `GET /api/modules` | `modules.list` | 🟡 falta la consulta |
| Módulos | Consultar | `GET /api/modules/{id}` | `modules.read` | 🟡 falta la consulta |
| Módulos | Crear | `POST /api/modules` | `modules.create` | 🟡 falta la consulta |
| Módulos | Editar | `PUT /api/modules/{id}` | `modules.update` | 🟡 falta la consulta |
| Módulos | Eliminar | `DELETE /api/modules/{id}` | `modules.delete` | 🟡 falta la consulta |
| Autenticación | Iniciar sesión, renovar, cerrar sesión | — | públicos o solo autenticado | ⬜ |

## Plantilla
Para casos de uso con reglas de negocio (no hace falta para un CRUD simple), crea `UC-NNN-nombre.md`:

```markdown
# UC-NNN Nombre
- Actor:
- Permiso:
- Precondiciones:

## Flujo principal
1.

## Flujos alternos y errores
| Condición | Resultado (código HTTP) |

## Reglas aplicadas
RN-xx

## Pruebas esperadas
-
```
