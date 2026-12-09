# Deuda técnica

Detectada y revisada por lectura del código el 2026-12-08; no se reprodujo en ejecución.

**Estado:** ✅ Resuelto · 🟡 Parcial · ⬜ Pendiente (sin marca = pendiente)

## Prioridad alta
| # | Problema | Dónde |
|---|---|---|
| 1 | 🟡 Contraseña de `sa` en git: ya se quitó del archivo (sin commit). Falta cambiarla, porque sigue en el historial | `MantenimientoApi/appsettings.json` |
| 2 | 🟡 Ya responde `UserResponse`, pero no compila; el `join` excluye usuarios sin perfil y envía `CreatedAt` como `UpdatedAt` | `Users` |
| 3 | ✅ La regla ya funciona. Mejora posible: `AnyAsync` en lugar de cargar los usuarios | `DeleteProfileUseCase` |

## Prioridad media
| # | Problema | Dónde |
|---|---|---|
| 4 | ✅ El validador admitía nombre de equipo de 255 y la columna es de 100 | Validadores de Equipment |
| 5 | ✅ Permite editar equipos eliminados (no filtra `DeletedAt`) | `UpdateEquipmentUseCase` |
| 6 | ✅ Valida antes de asignar el `id` de la ruta | `EquipmentController.UpdateEquipment` |
| 7 | 🟡 Corregido en los POST y en el PUT de equipos; el PUT de usuarios devuelve `Ok(CreatedAtAction(...))` | `UserController.UpdateUser` |
| 8 | 🟡 La validación de duplicado compara `p.Id == request.Id` en vez de `!=` | `UpdateProfileUseCase` |
| 9 | ⬜ Sin índice único para correo ni para (`ProfileId`, `PermissionId`) | Configuraciones EF |
| 10 | 🟡 Configuraciones creadas; falta la migración. `Restrict` en `Profile` rompe `ProfilePermissions.Clear()`; la clase de `ProfilePermission` se llama `PermissionConfigurations` | Configuraciones EF |
| 11 | 🟡 Usuarios ya ordena; falta `OrderBy` en equipos y un tamaño máximo | `GetEquipmentsUseCase` |
| 12 | ✅ Nombre y apellido: límites distintos al crear y editar | Validadores de User |
| 13 | ✅ El 500 expone el mensaje interno de la excepción | `GlobalExceptionHandler` |
| 18 | `OrderBy` después de `Skip`/`Take`: se pagina antes de ordenar | `GetMaintenanceOrderStatusUseCase` |
| 19 | No se puede asignar un perfil a un usuario desde la API | `CreateUserCommand`, `UpdateUserCommand` |

## Limpieza
| # | Problema |
|---|---|
| 14 | 🟡 Queda `WeatherForecast.cs` |
| 15 | `global.json` repetido en cada proyecto; basta uno junto a la solución (revisar que `Dockerfile` lo copie) |
| 16 | 🟡 Archivo renombrado; las carpetas siguen como `UserCases` |
| 17 | Versiones flotantes (`10.0.*`); considerar `Directory.Packages.props` |
