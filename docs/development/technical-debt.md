# Deuda técnica

Detectada y revisada por lectura del código el 2026-12-09; no se reprodujo en ejecución.

**Estado:** ✅ Resuelto · 🟡 Parcial · ⬜ Pendiente (sin marca = pendiente)

## Prioridad alta
| # | Problema | Dónde |
|---|---|---|
| 1 | 🟡 Contraseña de `sa` en git: ya se quitó del archivo (sin commit). Falta cambiarla, porque sigue en el historial | `MantenimientoApi/appsettings.json` |
| 2 | 🟡 Ya responde `UserResponse` y se asigna perfil. `GetUserByIdUseCase` usa `join` interno (404 si no hay perfil) y envía `CreatedAt` como `UpdatedAt`; sin validar `ProfileId > 0` | `Users` |
| 3 | ✅ La regla ya funciona. Mejora posible: `AnyAsync` en lugar de cargar los usuarios | `DeleteProfileUseCase` |

## Prioridad media
| # | Problema | Dónde |
|---|---|---|
| 4 | ✅ El validador admitía nombre de equipo de 255 y la columna es de 100 | Validadores de Equipment |
| 5 | ✅ Permite editar equipos eliminados (no filtra `DeletedAt`) | `UpdateEquipmentUseCase` |
| 6 | ✅ Valida antes de asignar el `id` de la ruta | `EquipmentController.UpdateEquipment` |
| 7 | ✅ `CreatedAtAction` y respuestas del PUT | Controladores |
| 8 | 🟡 En `UpdateProfileUseCase` el nombre se compara con `p.Id == request.Id` en lugar de `!=` (el de correo en `UpdateUserUseCase` sí está bien) | `UpdateProfileUseCase` |
| 9 | 🟡 Índices únicos definidos; falta la migración | Configuraciones EF |
| 10 | 🟡 Falta la migración. `Restrict` en la relación con `Profile` rompe `ProfilePermissions.Clear()` | Configuraciones EF |
| 11 | 🟡 Ordenan equipos y usuarios; falta `OrderBy` en `GetProfilesUseCase` y un tamaño máximo de página | Casos de uso de listado |
| 12 | ✅ Nombre y apellido: límites distintos al crear y editar | Validadores de User |
| 13 | ✅ El 500 expone el mensaje interno de la excepción | `GlobalExceptionHandler` |
| 18 | `OrderBy` después de `Skip`/`Take`: se pagina antes de ordenar | `GetMaintenanceOrderStatusUseCase` |
| 19 | No se puede asignar un perfil a un usuario desde la API | `CreateUserCommand`, `UpdateUserCommand` |

## Limpieza
| # | Problema |
|---|---|
| 14 | ✅ Plantillas eliminadas |
| 15 | `global.json` repetido en cada proyecto; basta uno junto a la solución (revisar que `Dockerfile` lo copie) |
| 16 | 🟡 Renombrar las carpetas `UserCases` a `UseCases` (también el namespace) |
| 17 | Versiones flotantes (`10.0.*`); considerar `Directory.Packages.props` |
