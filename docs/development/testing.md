# Pruebas

## Proyectos
| Proyecto | Tipo | Qué prueba | Estado |
|---|---|---|---|
| `tests/Infrastructure.UnitTests` | Unitarias | Hashing; después generación de tokens | 🟡 |
| `tests/Application.UnitTests` | Unitarias | Casos de uso y validadores, con SQLite en memoria | 🟡 módulos, permisos, métodos de petición, perfiles (permisos) y listados. En SQLite el `RowVersion` lo genera un contexto de pruebas, así que la colisión de concurrencia no se prueba |
| `tests/Api.IntegrationTests` | Integración | HTTP, serialización, autorización 401/403, base de datos | ⬜ |
| `tests/Domain.UnitTests` | Unitarias | Reglas dentro de las entidades | ⬜ cuando haya reglas |
| `tests/ArchitectureTests` | Arquitectura | Que las capas respeten sus dependencias (NetArchTest o ArchUnitNET) | ⬜ opcional |

Estrategia de base de datos: [ADR 0004](../architecture/adr/0004-estrategia-pruebas.md).

## ¿Qué se prueba en Domain?
Comportamiento, no propiedades. Hoy las entidades solo tienen `get; set;`, así que no hay nada que valga la pena probar. Habrá pruebas cuando existan, por ejemplo:

- Transiciones de estado: una orden completada no vuelve a "En Proceso".
- Invariantes: no se crea una orden para un equipo inactivo.
- Cálculos: fecha del siguiente mantenimiento preventivo.
- *Value objects*: un correo o un código de equipo no admite formatos inválidos.

Son las pruebas más rápidas: sin base de datos ni mocks.

## Convenciones
- Nombre: `Metodo_Escenario_ResultadoEsperado`.
- Estructura Arrange, Act, Assert.
- Cada prueba es independiente y crea sus propios datos.
- Por caso de uso, como mínimo: camino feliz, no encontrado y cada regla de negocio.

## Ejecución
En Docker (ver [Puesta en marcha](getting-started.md)). El servicio `unit-tests` ejecuta todos los proyectos de prueba de `MantenimientoSolution.slnx`: un proyecto nuevo basta con agregarlo a la solución. Para ejecutar solo una parte, añade un filtro al final del comando, por ejemplo `--filter "FullyQualifiedName~Modules"`.

## Base de datos en las pruebas
`TestDatabase` (en `Application.UnitTests`) abre una base SQLite en memoria, crea las tablas desde el modelo con `EnsureCreated` (no desde las migraciones) y usa el mismo `AppDbContext` de la aplicación. Prepara, ejecuta y comprueba con contextos distintos.

SQLite distingue mayúsculas, no aplica longitudes máximas y traduce algunas consultas de otro modo: una prueba en verde no garantiza el comportamiento en SQL Server.
