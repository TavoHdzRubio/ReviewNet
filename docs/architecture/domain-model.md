# Modelo de dominio

```mermaid
erDiagram
    Module ||--o{ Permission : agrupa
    RequestMethod ||--o{ Permission : clasifica
    Profile ||--o{ ProfilePermission : tiene
    Permission ||--o{ ProfilePermission : asignado
    Profile |o--o{ User : clasifica
    User ||--o{ MaintenanceOrder : registra
    Equipment ||--o{ MaintenanceOrder : recibe
    MaintenanceOrderStatus ||--o{ MaintenanceOrder : estado
    MaintenanceOrderTypes ||--o{ MaintenanceOrder : tipo
```

## Notas
- Datos semilla: estados (Pendiente, En Proceso, Completada) y tipos (Preventivo, Correctivo).
- Las relaciones de `MaintenanceOrder` y la de `User` con `Profile` usan `DeleteBehavior.Restrict`.
- `Module.Name` tiene un índice único entre módulos no eliminados (migración `IndiceUnicoNombreModulo`).
- Al eliminar un módulo, sus permisos se marcan como eliminados y sus filas de `ProfilePermission` se borran ([diseño](../design/modules.md)).
- `RequestMethod` es un catálogo fijo sembrado con la base (GET, POST, PUT, PATCH, DELETE); no se administra y solo se lista.
- `Permission.Route` guarda solo la plantilla (`/api/modules/{id}`); el método está en `MethodId`. Son únicos entre permisos no eliminados: (`MethodId`, `Route`), (`ModuleId`, `Name`) y `Key`. Migración `AgregarMetodosYProteccionPermisos` ([diseño](../design/permissions.md)).
- `Permission.IsSystem` marca permisos protegidos; solo lo fijan los datos iniciales, nunca la API.
- `Permission` tiene `CreatedBy`, `UpdatedBy` y `DeletedBy` (clave foránea a `User`) y `RowVersion`. Los tres primeros quedan nulos hasta que exista la autenticación; `RowVersion` no se expone en la API.
- `MaintenanceOrder.UserId` no distingue entre quien crea la orden y el técnico asignado. ⬜ Por definir junto con RN-07.
- Las entidades hoy solo tienen propiedades (modelo anémico). Las reglas con estado, como las transiciones de una orden, conviene ubicarlas en la entidad.
