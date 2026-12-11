# Modelo de dominio

```mermaid
erDiagram
    Module ||--o{ Permission : agrupa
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
- `MaintenanceOrder.UserId` no distingue entre quien crea la orden y el técnico asignado. ⬜ Por definir junto con RN-07.
- Las entidades hoy solo tienen propiedades (modelo anémico). Las reglas con estado, como las transiciones de una orden, conviene ubicarlas en la entidad.
