# Diseño: administración de módulos

Un módulo agrupa los permisos de los endpoints que actúan sobre una entidad. Este documento cubre su administración y los cambios que arrastra a perfiles y listados.

## Avance

| Paso | Estado |
|---|---|
| Verificar que la rama no esté atrasada | ✅ 2026-12-10 (`feature/authentication`, 0 commits por detrás) |
| Aclaraciones | ✅ Respondidas |
| Diseño | ✅ Aprobado ([decisiones finales](#decisiones-finales)) |
| Implementación (sin base de datos) | ✅ La API compila en Docker |
| Archivo de migración `20261210214205_IndiceUnicoNombreModulo` | ✅ Generado y aplicado |
| Pruebas escritas | ✅ |
| Documentación y Postman | ✅ |
| Consultas LINQ (desarrollador) | ✅ Las [7 consultas](#consultas-que-escribirás) escritas |
| Revisión de las consultas | ✅ Correcciones aplicadas |
| Ejecución de pruebas | ✅ 2026-12-10: 46 de Application y 3 de Infrastructure en verde |
| Aplicar migración (desarrollador) | ✅ Aplicada |
| Verificación manual contra SQL Server | ⬜ |

## 0. Alcance y decisiones

| Tema | Decisión |
|---|---|
| Nombre único | Entre módulos con `DeletedAt` vacío, al crear y al editar (sin contarse a sí mismo). Los inactivos reservan su nombre. Se recortan espacios y no se distingue mayúsculas |
| Borrado | Lógico en el módulo y en sus permisos; físico en `ProfilePermission`. **No procede (409) si el módulo tiene permisos del sistema (`IsSystem`) no borrados** ([diseño de permisos](permissions.md)) |
| Perfiles sin permisos | Permitido al borrar un módulo |
| Permisos borrados | Crear y editar perfiles los rechaza |
| `Active = false` | Sin cascada. La autorización futura lo tendrá en cuenta |
| Respuestas | Incluyen `permissionCount` |
| Listados | **Todos** devuelven `items` y `totalCount`, incluidos los actuales |
| Duplicados | 409 con una excepción nueva |
| Ruta | `/api/modules`; la entidad es `Module` |
| Pruebas | ADR 0004 aprobado: SQLite en memoria |
| Migración | El agente genera el archivo; el desarrollador la aplica |
| Consultas LINQ | Las escribe el desarrollador |
| Seguridad de los endpoints | Pendiente para otra sesión |

### Choques con decisiones anteriores

| Choque | Consecuencia |
|---|---|
| Perfiles sin permisos contra RN-05 ("un perfil tiene al menos un permiso") | Se acepta la excepción: RN-05 se exige al crear y editar, no al borrar un módulo. Se anota en `functional.md` |
| Cambiar los listados actuales contra "las consultas las escribo yo" | Contar el total es una consulta. Se concentra en un solo método de paginación que, hasta que se escriba, hace que los listados respondan 500 |
| Rechazar permisos borrados contra "las consultas las escribo yo" | Crear y editar perfiles, que hoy funcionan, responderán 500 hasta que se escriba la consulta |
| Cambiar los listados actuales | Rompe el contrato: la respuesta deja de ser un arreglo. Afecta a Postman y a cualquier consumidor |
| ADR 0004 aprobado | Pasa a "Aceptado", pero aquí solo se implementa la parte de Application. Las pruebas de API quedan fuera |

### Supuestos (corrígelos si no aplican)
- `description` es opcional; si falta, se guarda vacía.
- Un permiso inactivo pero no borrado sí se puede asignar a un perfil.
- `permissionCount` cuenta los permisos no borrados, activos o no.
- Un permiso inexistente o borrado al guardar un perfil responde 400. Hoy, al crear se ignora en silencio y al editar falla con 500.
- Borrar un módulo no cambia `UpdatedAt` de los perfiles afectados.

## 1. Arquitectura y patrones

Se mantiene Clean Architecture y la invocación actual: el controlador recibe el caso de uso concreto y su validador (ADR 0002 sigue en "Propuesto").

| Patrón | Dónde | Para qué |
|---|---|---|
| Un caso de uso por operación | `Application/Modules/UseCases` | Una sola responsabilidad por clase |
| DTO de entrada y salida (Command, Query, Response) | `Application/Modules/DTOs` | No exponer entidades |
| Objeto de consultas | `ModuleQueries`, `ProfileQueries` | Reunir las consultas, no repetirlas y que sepas dónde escribirlas |
| Respuesta paginada genérica | `Application/Common` | Un solo contrato y un solo método para todos los listados |
| Unidad de trabajo (`DbContext`) | Borrado | Un único `SaveChangesAsync` es una transacción: o se aplica todo o nada |
| Borrado lógico | `DeletedAt` | Conservar historial |

**Descartados por ahora:**
- **Repositorios:** `IAppDbContext` ya cumple ese papel.
- **Eventos de dominio para la cascada:** hay un solo origen y un solo efecto; añadirían indirección sin beneficio.
- **Filtro global de EF para `DeletedAt`:** evitaría olvidos, pero cambia el comportamiento de todas las consultas existentes. Conviene decidirlo en un cambio aparte.

### Estructura prevista

| Proyecto | Elementos |
|---|---|
| Application / `Common` | `PagedResponse`, valores y reglas de paginación, método de paginación, `ConflictException` |
| Application / `Modules` | DTOs, validadores, 5 casos de uso, `ModuleQueries`, `ModuleNameRules` |
| Application / `Profiles` | `ProfileQueries`, `ProfilePermissionRules`; ajuste en crear y editar |
| Infrastructure | Índice único en `ModuleConfigurations` y su migración |
| API | `ModulesController`; mapeo 409 y niveles de log en `GlobalExceptionHandler` |
| tests | Proyecto `Application.UnitTests` |

## 2. Flujos

### Petición general
```mermaid
flowchart LR
    C[Cliente] --> CT[ModulesController]
    CT --> V{¿Válida?}
    V -- No --> E400[400]
    V -- Sí --> UC[Caso de uso]
    UC --> DB[(Base de datos)]
    UC -- excepción --> GH[GlobalExceptionHandler]
    GH --> PD[ProblemDetails]
    UC -- éxito --> R[200, 201 o 204]
```

### Crear y editar
```mermaid
flowchart TD
    A([POST o PUT]) --> B[Recortar el nombre]
    B --> C{¿Datos válidos?}
    C -- No --> E400[400]
    C -- Sí --> D{¿Es edición?}
    D -- Sí --> F{¿Existe y no está borrado?}
    F -- No --> E404[404]
    F -- Sí --> G{¿Nombre usado por otro módulo?}
    D -- No --> G
    G -- Sí --> E409[409]
    G -- No --> H[Guardar]
    H --> I{¿Falló el índice único?}
    I -- Sí --> E409
    I -- No --> J([201 al crear, 200 al editar])
```

La comprobación previa da el mensaje claro; el índice único cubre el caso de dos peticiones simultáneas que la superan a la vez.

### Borrar
```mermaid
flowchart TD
    A([DELETE]) --> B{¿Id mayor que cero?}
    B -- No --> E400[400]
    B -- Sí --> C[Cargar módulo, permisos y relaciones con perfiles]
    C --> D{¿Existe y no está borrado?}
    D -- No --> E404[404]
    D -- Sí --> E[Marcar el módulo con DeletedAt]
    E --> F[Marcar sus permisos vigentes con la misma fecha]
    F --> G[Eliminar físicamente sus filas de ProfilePermission]
    G --> H[Un solo SaveChanges]
    H --> I([204])
```

Los permisos que ya estaban borrados conservan su fecha, pero sus filas en `ProfilePermission` también se eliminan.

### Listar y consultar
```mermaid
flowchart TD
    A([GET]) --> B{¿Parámetros válidos?}
    B -- No --> E400[400]
    B -- Sí --> C{¿Lleva id?}
    C -- Sí --> D{¿Existe y no está borrado?}
    D -- No --> E404[404]
    D -- Sí --> F([200 con el módulo])
    C -- No --> G[Filtrar, excluir borrados y ordenar por nombre]
    G --> H[Contar el total]
    H --> I[Tomar la página pedida]
    I --> J([200 con items y totalCount])
```

### Guardar un perfil (cambio)
```mermaid
flowchart TD
    A([POST o PUT de perfil]) --> B[Validaciones actuales]
    B --> C{¿Algún permiso no existe o está borrado?}
    C -- Sí --> E400[400 con los ids rechazados]
    C -- No --> D([Continúa como hoy])
```

## 3. Datos

No se crean tablas. Las tres implicadas ya existen (migración `Autenticacion`).

```mermaid
erDiagram
    Module ||--o{ Permission : agrupa
    Permission ||--o{ ProfilePermission : asignado
    Profile ||--o{ ProfilePermission : tiene
    Module {
        int Id PK
        nvarchar100 Name "único si no está borrado"
        nvarchar250 Description
        bit Active
        datetime2 CreatedAt
        datetime2 UpdatedAt
        datetime2 DeletedAt
    }
```

**Único cambio de esquema:** índice único sobre `Module.Name` con filtro `DeletedAt IS NULL`, en la migración `IndiceUnicoNombreModulo`. Falla al aplicarse si ya hay dos módulos vigentes con el mismo nombre.

El rechazo de duplicados sin distinguir mayúsculas depende de la intercalación (*collation*) de tu base. Se asume una que no las distingue (terminada en `CI_AS`), la habitual en SQL Server.

### ¿Conviene agregar campos a `Module`?
No por ahora.

| Candidato | Valoración |
|---|---|
| `Code` (identificador estable, p. ej. `modules`) | Útil para formar las claves `modulo.accion` sin depender del nombre. Decidirlo al diseñar permisos |
| `CreatedBy`, `UpdatedBy`, `DeletedBy` | Valiosos, pero sin autenticación no hay usuario que registrar |
| `RowVersion` | Evita que dos ediciones se pisen. Añadirlo si habrá varios administradores |
| Orden o icono para menús | Solo cuando el frontend lo pida |

## 4. Errores y logs

| Situación | Excepción u origen | Código |
|---|---|---|
| Datos inválidos | FluentValidation | 400 |
| Permiso no asignable | `InvalidOperationException` | 400 |
| Módulo inexistente o borrado | `NotFoundException` | 404 |
| Nombre repetido | `ConflictException` (nueva) | 409 |
| Consulta aún sin escribir | `NotImplementedException` | 500 |
| No controlado | Cualquier otra | 500 sin detalle interno |

- Los errores de validación conservan el formato actual (lista de FluentValidation), para no mezclar dos estilos.
- Duplicados de usuarios y perfiles siguen en 400; moverlos a 409 queda fuera de este alcance.

### Logs

| Evento | Nivel | Datos |
|---|---|---|
| Módulo creado o editado | Information | Id del módulo |
| Módulo borrado | Information | Id, permisos marcados, relaciones eliminadas |
| Perfil rechazado por permisos | Warning | Ids rechazados |
| Excepción esperada (4xx) | Warning | Mensaje y ruta, sin traza |
| Excepción no controlada (500) | Error | Excepción completa |

Hoy el manejador registra todo como Error con el texto "excepción no controlada", incluso un 404. No se registran cuerpos de petición. El usuario que hizo la operación se añadirá con la autenticación.

## 5. Contratos

### Endpoints

| Método y ruta | Entrada | Éxito | Errores | Clave de permiso futura |
|---|---|---|---|---|
| `GET /api/modules` | `name`, `active`, `pageNumber`, `pageSize` | 200 página de módulos | 400 | `modules.list` |
| `GET /api/modules/{id}` | `id` | 200 módulo | 400, 404 | `modules.read` |
| `POST /api/modules` | Cuerpo de creación | 201 con `Location` y módulo | 400, 409 | `modules.create` |
| `PUT /api/modules/{id}` | `id` y cuerpo de edición | 200 módulo | 400, 404, 409 | `modules.update` |
| `DELETE /api/modules/{id}` | `id` | 204 | 400, 404 | `modules.delete` |

### Entradas

| DTO | Campo | Tipo | Regla |
|---|---|---|---|
| `CreateModuleCommand` | `name` | texto | Obligatorio, máx. 100 |
| | `description` | texto | Opcional, máx. 250 |
| | `active` | booleano | Opcional, por defecto `true` |
| `UpdateModuleCommand` | `id` | entero | De la ruta, mayor que 0 |
| | `name`, `description` | texto | Igual que al crear |
| | `active` | booleano | **Obligatorio**, para que omitirlo no reactive un módulo |
| `GetModulesQuery` | `name` | texto | Opcional, coincidencia parcial, máx. 100 |
| | `active` | booleano | Opcional. Sin valor devuelve activos e inactivos |
| | `pageNumber` | entero | Por defecto 1, mínimo 1 |
| | `pageSize` | entero | Por defecto 10, entre 1 y 100 |
| `GetModuleByIdQuery`, `DeleteModuleCommand` | `id` | entero | Mayor que 0 |

Un número de página tan grande que el desplazamiento no quepa en un entero también responde 400.

### Salidas

`ModuleResponse`

| Campo | Tipo |
|---|---|
| `id` | entero |
| `name`, `description` | texto |
| `active` | booleano |
| `permissionCount` | entero |
| `createdAt` | fecha UTC |
| `updatedAt` | fecha UTC o nulo |

`PagedResponse<T>`

| Campo | Tipo | Significado |
|---|---|---|
| `items` | lista de `T` | Registros de la página |
| `totalCount` | entero | Registros que cumplen el filtro, sin paginar |

Una página posterior a la última devuelve `items` vacío con el `totalCount` correcto.

### Listados actuales que cambian

| Endpoint | Elemento |
|---|---|
| `GET /api/Equipment` | `EquipmentResponse` |
| `GET /api/User` | `UserResponse` |
| `GET /api/Profile` | `ProfileResponse` |
| `GET /api/maintenance-order-statuses` | `MaintenanceOrderStatusResponse` |

Al adaptarlos se corrige de paso la deuda #18 (los estados se ordenan después de paginar).

## 6. Pruebas

### Cómo funciona SQLite en memoria
**No hace falta otra implementación de la base de datos.** Se usa el mismo `AppDbContext`: recibe sus opciones por el constructor, así que en las pruebas se le indica SQLite en lugar de SQL Server. Los casos de uso solo conocen `IAppDbContext` y no notan la diferencia.

Lo único nuevo es una clase auxiliar en el proyecto de pruebas que:

1. Abre una conexión a `:memory:`. La base existe mientras la conexión siga abierta.
2. Crea las tablas a partir del modelo (`EnsureCreated`): usa tus configuraciones y datos semilla, **no** las migraciones.
3. Entrega contextos nuevos sobre esa conexión.
4. Al cerrar la conexión, la base desaparece. Cada prueba tiene la suya.

```mermaid
flowchart LR
    T[Prueba] --> H[Clase auxiliar]
    H --> CN[(SQLite en memoria)]
    H --> X1[Contexto 1: preparar]
    H --> X2[Contexto 2: ejecutar el caso de uso]
    H --> X3[Contexto 3: comprobar]
    X1 --> CN
    X2 --> CN
    X3 --> CN
```

Usar contextos distintos evita falsos positivos: un mismo contexto recuerda los objetos en memoria y puede ocultar un `Include` o un `SaveChanges` que falta.

| Diferencia con SQL Server | Efecto |
|---|---|
| Las comparaciones distinguen mayúsculas | La regla de duplicados sin distinguirlas se verifica a mano contra SQL Server |
| No aplica longitudes máximas | Se prueban en los validadores |
| No ejecuta las migraciones | La migración se verifica al aplicarla |
| Traduce algunas consultas de otro modo | Una prueba en verde no garantiza la traducción en SQL Server |

### Casos

| Área | Casos |
|---|---|
| Crear | Correcto; nombre repetido; nombre de un módulo borrado se puede reutilizar; el inactivo reserva su nombre; recorta espacios |
| Editar | Correcto; inexistente; borrado; nombre de otro módulo; conservar el propio nombre |
| Borrar | Marca módulo y permisos; conserva la fecha de permisos ya borrados; elimina relaciones; no toca otros módulos; un perfil queda sin permisos; inexistente o ya borrado |
| Consultar | Correcto con `permissionCount` sin borrados; inexistente |
| Listar | Filtra por nombre; excluye borrados; ordena; pagina con `totalCount`; página fuera de rango |
| Perfiles | Crear y editar rechazan permisos borrados o inexistentes y aceptan los vigentes |
| Listados actuales | Cada uno devuelve su `totalCount` |
| Validadores | Nombre vacío, en blanco o de 101; descripción de 251; página 0; tamaño 0 y 101; `active` ausente al editar |

El código 409 y el rechazo de duplicados con otras mayúsculas se verifican a mano contra la API, con tu autorización, porque escriben datos. Como no hay CRUD de permisos, para probar la cascada contra SQL Server habrá que insertar permisos con SQL.

`Dockerfile.tests` ejecuta todos los proyectos de prueba de la solución mediante el servicio `unit-tests` de `compose.yaml`.

## 7. Recomendaciones

- **Los endpoints quedan abiertos.** No expongas la API fuera de tu equipo hasta implementar la autorización.
- Al implementar la autorización, decide si un módulo inactivo bloquea sus permisos y anótalo en `security.md`, que hoy no menciona los módulos.
- Hallazgos en perfiles, por lectura del código y sin reproducir, fuera de este alcance:
  - `GET /api/Profile/{id}` devuelve la entidad con sus relaciones; es probable que falle por un ciclo al serializar cuando el perfil tiene permisos.
  - El `PUT` responde un `CreatedAtAction` envuelto en `Ok`.
  - El `POST` devuelve la petición en vez del perfil creado.
- Unificar más adelante los errores de validación en `ValidationProblemDetails`.
- Una asignación de permiso simultánea al borrado de su módulo podría dejar una relación huérfana. El riesgo es bajo y la autorización debe ignorar permisos borrados.

## Plan de implementación

1. Paginación común, `ConflictException` y manejador de errores.
2. Módulos: DTOs, validadores, consultas, casos de uso y controlador.
3. Índice único y archivo de migración (sin aplicarlo).
4. Restricción de permisos en perfiles.
5. Respuesta paginada en los listados actuales.
6. Proyecto de pruebas y servicio de Docker.
7. Documentación y colección de Postman.
8. Compilar en Docker y avisarte.

Las pruebas se escriben en el paso 6 y se ejecutan cuando tus consultas estén revisadas.

### Consultas que escribirás
Cada una quedará con `// TODO(manual)` y `NotImplementedException`.

Las rutas son relativas a `MantenimientoSolution/Mantenimiento.Application/`.

| # | Método y archivo | Debe lograr | La usan |
|---|---|---|---|
| 1 | `ToPagedResponseAsync` en `Common/Pagination/PaginationQueryableExtensions.cs` | Contar el total y traer la página pedida | Los 5 listados |
| 2 | `BuildList` en `Modules/ModuleQueries.cs` | Excluir borrados, filtrar por nombre y por `active` (opcional), ordenar y proyectar con `permissionCount` | Listar |
| 3 | `FindResponseByIdAsync`, mismo archivo | Proyectar un módulo no borrado | Consultar, editar |
| 4 | `NameExistsAsync`, mismo archivo | Saber si otro módulo no borrado usa el nombre | Crear, editar |
| 5 | `FindForUpdateAsync`, mismo archivo | Traer el módulo no borrado, con seguimiento | Editar |
| 6 | `FindForDeleteAsync`, mismo archivo | Módulo, permisos y sus relaciones, con seguimiento | Borrar |
| 7 | `FindUnavailablePermissionIdsAsync` en `Profiles/ProfileQueries.cs` | Dados unos ids, devolver los inexistentes o borrados | Crear y editar perfiles |

Las operaciones sobre objetos ya cargados en memoria (como marcar los permisos) ya están implementadas. En los listados actuales se conservaron tus filtros y solo se conectaron a la paginación común.

### Cómo comprobar cada una
Orden sugerido: 1, después 2 a 6 y al final 7. Desde `MantenimientoSolution/`:

| Consultas | Comando | Pruebas que cubren |
|---|---|---|
| 1 | `docker compose run --rm --build unit-tests --filter "FullyQualifiedName~PagedListingTests"` | Los 4 listados actuales |
| 1 a 6 | `docker compose run --rm --build unit-tests --filter "FullyQualifiedName~Modules"` | Módulos |
| 7 | `docker compose run --rm --build unit-tests --filter "FullyQualifiedName~ProfilePermissionRestrictionTests"` | Perfiles |
| Todas | `docker compose run --rm --build unit-tests` | Toda la solución |

## Decisiones finales

1. La consulta de paginación la escribe el desarrollador.
2. Los listados actuales usan los mismos límites (1, 10, máximo 100) y en perfiles `page` pasó a llamarse `pageNumber`.
