# Deuda técnica

Detectada y revisada por lectura del código el 2026-12-10; no se reprodujo en ejecución.

**Estado:** ✅ Resuelto · 🟡 Parcial · ⬜ Pendiente (sin marca = pendiente)

## Prioridad alta
| # | Problema | Dónde |
|---|---|---|
| 1 | 🟡 Contraseña de `sa` en git: ya se quitó del archivo (sin commit). Falta cambiarla, porque sigue en el historial | `MantenimientoApi/appsettings.json` |
| 2 | ✅ `UserResponse` con perfil, proyección compartida y validaciones de `ProfileId` | `Users` |
| 3 | ✅ La regla ya funciona. Mejora posible: `AnyAsync` en lugar de cargar los usuarios | `DeleteProfileUseCase` |

## Prioridad media
| # | Problema | Dónde |
|---|---|---|
| 4 | ✅ El validador admitía nombre de equipo de 255 y la columna es de 100 | Validadores de Equipment |
| 5 | ✅ Permite editar equipos eliminados (no filtra `DeletedAt`) | `UpdateEquipmentUseCase` |
| 6 | ✅ Valida antes de asignar el `id` de la ruta | `EquipmentController.UpdateEquipment` |
| 7 | ✅ `CreatedAtAction` y respuestas del PUT | Controladores |
| 8 | 🟡 Nombre y `UpdatedAt` resueltos; la cuenta de usuarios sigue cargando `Users` con `Include` en lugar de `CountAsync` | `UpdateProfileUseCase` |
| 9 | 🟡 Índices definidos; falta crear y aplicar la migración | Configuraciones EF |
| 10 | 🟡 Configuraciones corregidas; falta crear y aplicar la migración | Configuraciones EF |
| 11 | 🟡 Orden y máximo de 100 listos; falta escribir la consulta de paginación | Casos de uso de listado |
| 12 | ✅ Nombre y apellido: límites distintos al crear y editar | Validadores de User |
| 13 | ✅ El 500 expone el mensaje interno de la excepción | `GlobalExceptionHandler` |
| 18 | ✅ `OrderBy` después de `Skip`/`Take`: se paginaba antes de ordenar | `GetMaintenanceOrderStatusUseCase` |
| 19 | ✅ Perfil asignable al crear y editar usuarios |
| 20 | `GET /api/Profile/{id}` devuelve la entidad con sus relaciones; es probable que falle por un ciclo al serializar (visto por lectura, sin reproducir) | `GetProfileByIdUseCase` |
| 21 | El `PUT` responde un `CreatedAtAction` dentro de `Ok` y el `POST` devuelve la petición en vez del perfil | `ProfileController` |

## Limpieza
| # | Problema |
|---|---|
| 14 | ✅ Plantillas eliminadas |
| 15 | `global.json` repetido en cada proyecto; basta uno junto a la solución (revisar que `Dockerfile` lo copie) |
| 16 | ✅ Carpetas renombradas a `UseCases` |
| 17 | 🟡 EF Core fijo en `10.0.16` (igual que `dotnet-ef` en `Dockerfile.migrations`; subirlos juntos). Queda `Swashbuckle.AspNetCore` flotante (`10.*`); considerar `Directory.Packages.props` |
