# Diseño: administración de permisos

Un permiso controla el acceso a una funcionalidad registrada de la aplicación. Los permisos se agrupan en módulos (un módulo = una entidad). Este documento cubre su administración (CRUD), el catálogo de métodos de petición y su relación con módulos y perfiles.

## Avance

| Paso | Estado |
|---|---|
| Verificar que la rama no esté atrasada | ✅ 2026-12-11 (`feature/authentication`: 0 atrás respecto a su remoto y a `main`) |
| Aclaraciones | ✅ Respondidas (19 + supuestos + campos adicionales) |
| Diseño | ✅ Versión 2 aprobada (catálogo de métodos, `IsSystem`, filtro por método) |
| Implementación (sin base de datos) | ✅ 2026-12-11: la API compila en Docker |
| Archivo de migración `20261211234805_AgregarMetodosYProteccionPermisos` | ✅ Generado, **sin aplicar** |
| Pruebas escritas | ✅ 170 en total; las de permisos y métodos dependen de tus consultas |
| Documentación y Postman | ✅ `functional.md`, `domain-model.md`, `testing.md`, glosario y colecciones `Permissions` y `Request Methods` |
| Consultas LINQ (desarrollador) | ⬜ [10 consultas](#consultas-que-escribirás) con `TODO(manual)` |
| Revisión de las consultas | ⬜ |
| Ejecución de pruebas | ⬜ |
| Aplicar migración (desarrollador) | ⬜ |
| Verificación manual contra SQL Server | ⬜ |

## 0. Alcance y decisiones

| Tema | Decisión |
|---|---|
| Nombre único | Dentro del mismo módulo, entre permisos con `DeletedAt` vacío, al crear y al editar (sin contarse a sí mismo). Entre módulos distintos puede repetirse. Se recortan espacios y no se distingue mayúsculas. Los inactivos reservan su nombre |
| `Key` único | Entre **todos** los permisos no borrados, inactivos incluidos. Formato `modulo.accion` en minúsculas |
| Método y `Route` | El método sale a un catálogo (`RequestMethod`). `Route` guarda solo la plantilla (p. ej. `/api/modules/{id}`). La combinación (método, `Route`) es única entre permisos no borrados, inactivos incluidos |
| Catálogo de métodos | Fijo y no administrable: se siembra con la base (`HasData`). Solo se puede listar |
| `Key`, `Route`, método | Editables, con las mismas validaciones al editar (salvo en permisos del sistema, ver abajo) |
| Módulo destino | Debe existir y no estar borrado (404) ni inactivo (400). Se valida al crear y cuando el permiso cambia de módulo |
| Cambio de módulo | Permitido. Se vuelve a validar el nombre en el módulo destino |
| Borrado | Lógico (`DeletedAt`) y se eliminan físicamente sus filas de `ProfilePermission`. Puede dejar perfiles sin permisos (excepción a RN-05, igual que en módulos) |
| `Active = false` | Sin cascada: no toca las asignaciones a perfiles |
| Permisos del sistema (`IsSystem`) | Ver [sección propia](#permisos-del-sistema-issystem) |
| Listado | Filtros opcionales y combinables: `name` (parcial), `moduleId`, `methodId`, `active`. Orden: nombre del módulo y luego nombre del permiso |
| Respuestas | Incluyen `moduleName`, `methodId`, `methodName`, `isSystem` y `profileCount` |
| Auditoría | `CreatedBy`, `UpdatedBy`, `DeletedBy` y `RowVersion` se agregan ahora. Los tres primeros quedan nulos hasta que exista la autenticación. `RowVersion` queda solo en la base |
| `UpdatedAt` | Se mantiene tal cual: al crear se llena con la fecha de creación |
| Rutas | `/api/permissions` y `/api/request-methods` |
| Paginación | Se reutiliza `ToPagedResponseAsync` que ya escribiste |
| Migración | Una sola (columnas, tabla del catálogo con sus datos, índices y claves foráneas); el agente genera el archivo y el desarrollador la aplica |
| Consultas LINQ | Las escribe el desarrollador. Quedan con `// TODO(manual)` y `NotImplementedException` |
| Seguridad de los endpoints | Pendiente para otra sesión |

### Permisos del sistema (`IsSystem`)

Un permiso del sistema protege funciones imprescindibles (por ejemplo, administrar permisos o perfiles). Si alguien lo desactivara, borrara o le cambiara la `Key`, podría quedar bloqueada la administración de toda la aplicación. Por eso, lo habitual es tratarlo como **protegido**.

Tus tres preguntas, con lo que se suele hacer:

| Pregunta | Lo habitual | Propuesta aquí |
|---|---|---|
| ¿Es editable el campo `IsSystem`? | No por la API. Solo lo fijan los datos iniciales (*seed*) o una migración; si un cliente pudiera cambiarlo, la protección sería falsa | No aparece en los DTO de entrada. Al crear siempre es `false`. Solo se ve en la respuesta |
| ¿Se puede desactivar? | No. Un permiso desactivado deja de concederse y puede bloquear a todos | No: `Active` debe seguir en `true` (409) |
| ¿Un módulo con al menos un permiso del sistema se puede borrar? | No. Borrarlo marcaría el permiso como borrado y rompería lo que protege | No: se rechaza con 409 mientras tenga permisos del sistema no borrados |

Para ser coherentes, un permiso del sistema además:

- **No se puede borrar** (409).
- **No cambia `Key`, `Route`, método ni módulo** (409 si el cuerpo trae otro valor; si trae el mismo, se acepta, porque el `PUT` reenvía todos los campos). Los endpoints llevarán esa clave escrita en el código.
- **Sí se pueden editar `Name` y `Description`**: son etiquetas y no afectan a la autorización.

Hoy no hay forma de crear permisos del sistema desde la API. Quedan para el *seed* de la sesión de autorización. En las pruebas se crean directamente en la base.

### Choques con decisiones anteriores y consecuencias

| Tema | Hallazgo |
|---|---|
| **Método separado** contra tus respuestas 1 y 2 de la ronda anterior (formato `"<MÉTODO> <ruta>"`) | **Sí contradice** esas dos respuestas: `Route` ya no lleva el método, y la regla única pasa de `Route` a (método, `Route`). El diseño anterior queda reemplazado. Equivale a lo que descartaba como "separar en dos columnas" |
| `RowVersion` solo en la base (supuesto 4) | Cambia mi propuesta: el `PUT` no exige `rowVersion` ni se devuelve. Consecuencia: **no protege** contra una edición hecha con datos viejos que pise a otra posterior. Solo detecta cambios concurrentes entre la lectura y el guardado dentro de la misma petición |
| `IsSystem` bloquea editar `Key`/`Route` contra tu respuesta 4 (son editables) | Choque parcial: siguen siendo editables, **salvo** en permisos del sistema |
| `IsSystem` bloquea borrar un módulo contra `modules.md` ("Borrado: lógico en el módulo y en sus permisos") | **Modifica un módulo ya aprobado**: `DeleteModuleUseCase` y sus pruebas deben tocarse. Hoy no hay permisos del sistema, así que nada cambia en la práctica, pero el código y `modules.md` se actualizan |
| Nuevo endpoint de métodos contra "las consultas las escribo yo" | Se suma una consulta nueva (la del listado). Sigue el mismo patrón con `TODO(manual)` |
| `MethodId` obligatorio contra las pruebas existentes | `TestData.AddPermissionAsync` y las pruebas de módulos y perfiles que insertan permisos deben ajustarse (el método 1, GET, queda sembrado por `EnsureCreated`) |
| Auditoría ahora contra `modules.md`, que la difería "sin autenticación" | No es un choque: era una recomendación. `Permission` tendrá columnas que `Module` no tiene; los tres campos `...By` quedan en `NULL` hasta la autenticación |
| `Key` editable contra la autorización futura | Cambiar la `Key` de un permiso deja inaccesible el endpoint que la use. Se acepta; se mitiga con un log Warning y con `IsSystem` para los imprescindibles |
| Borrado con efecto en perfiles contra RN-05 | Se acepta la excepción, igual que en módulos. Se amplía la nota en `functional.md` |
| Una sola migración contra los cambios de esquema | Sigue siendo una, pero ahora más delicada: añade una columna obligatoria con clave foránea. Ver [antes de aplicarla](#antes-de-aplicar-la-migración) |

### Supuestos (confirma o corrige)

Confirmados por ti en la ronda anterior (se mantienen): editar dentro de un módulo ya inactivo se permite (solo se exige módulo activo al crear y al cambiar de módulo); `DeletedBy`; `...By` como `int?` con clave foránea a `User` y `Restrict`; `moduleId` inexistente en el listado devuelve página vacía; `description` opcional; un permiso inactivo se puede asignar a un perfil; borrar un permiso no cambia `UpdatedAt` de los perfiles; pruebas completas sin `Skip`, ejecutadas tras revisar tus consultas.

Nuevos, por confirmar:

1. **Nombre del catálogo.** `RequestMethod` (tabla y entidad) y `/api/request-methods`. Evito `HttpMethod` porque choca con `System.Net.Http.HttpMethod`.
2. **Valores sembrados:** GET, POST, PUT, PATCH y DELETE (ids 1 a 5). Sin HEAD ni OPTIONS.
3. **`methodId` inexistente** al crear o editar responde 404, igual que `moduleId`.
4. **Formato de `Route`:** empieza con `/`, sin espacios, `?` ni `#`, máximo 200. Se guarda como llega (con su mayúscula/minúscula) y se compara sin distinguirlas, según la intercalación.
5. **Las negativas por `IsSystem`** responden 409 (el estado del recurso lo impide), no 400.
6. **Módulos y `IsSystem`:** desactivar un módulo con permisos del sistema **sí** se permite (sin cascada); solo se bloquea borrarlo.
7. **`RowVersion`** se configura como token de concurrencia (EF lo incluye en el `UPDATE`) y una colisión dentro de la misma petición responde 409.
8. **El catálogo no lleva auditoría ni borrado lógico**, como `MaintenanceOrderStatus`. Sin `GET` por id, porque no lo pediste.
9. **Filtro por método** en el listado de permisos: **incluido** (`methodId`, opcional), por tu decisión.

Todos confirmados el 2026-12-11, junto con las reglas de `IsSystem`.

### Decisiones tomadas al implementar

- **Colisión de `RowVersion`:** se convierte en 409 dentro de `PermissionRules.SaveAsync`, no en el manejador global de errores. Así no se toca `GlobalExceptionHandler`.
- **`IsSystem` en el borrado:** crear no lo admite y editar lo ignora (el DTO no lo tiene), de modo que ningún cliente puede fijarlo.
- **Pruebas en SQLite:** `TestDatabase` usa un contexto de pruebas que le pide a SQLite un valor aleatorio para `RowVersion` (SQLite no lo genera como SQL Server).

## 1. Arquitectura y patrones

Se mantiene Clean Architecture, la organización por funcionalidad y la invocación actual: el controlador recibe el caso de uso concreto y su validador.

| Patrón | Dónde | Para qué |
|---|---|---|
| Un caso de uso por operación | `Application/Permissions/UseCases`, `Application/RequestMethods/UseCases` | Una sola responsabilidad por clase |
| DTO de entrada y salida | `.../DTOs` | No exponer entidades |
| Objeto de consultas | `PermissionQueries`, `RequestMethodQueries` | Reunir las consultas y que sepas dónde escribirlas |
| Reglas compartidas | `PermissionRules` | Unicidad (nombre, `Key`, método + `Route`), módulo y método destino y protección de permisos del sistema, usadas por crear y editar |
| Tabla de catálogo sembrada | `RequestMethod` con `HasData` | Valores fijos y no administrables, igual que los estados de orden |
| Respuesta paginada genérica | `Application/Common` (existente) | Un solo contrato de listados |
| Unidad de trabajo (`DbContext`) | Borrado | Un solo `SaveChangesAsync` = transacción |
| Borrado lógico | `DeletedAt` | Conservar historial |
| Índice único como red de seguridad | Configuración EF | Cubrir dos peticiones simultáneas que superan la comprobación previa |

**Descartados por ahora:** repositorios (`IAppDbContext` ya cumple ese papel), eventos de dominio, filtro global de EF para `DeletedAt` y una clase base de auditoría compartida con `Module` (cuando `Module` también tenga auditoría).

### Estructura prevista

| Proyecto | Elementos |
|---|---|
| Domain | Campos nuevos en `Permission`; entidad `RequestMethod` |
| Application / `Permissions` | DTOs, validadores, 5 casos de uso, `PermissionQueries`, `PermissionRules` |
| Application / `RequestMethods` | `GetRequestMethodsQuery`, `RequestMethodResponse`, validador, `GetRequestMethodsUseCase`, `RequestMethodQueries` |
| Application / `Modules` | Ajuste en `DeleteModuleUseCase` (permisos del sistema) y `ModuleQueries` |
| Application / `Interfaces` | `DbSet<RequestMethod>` en `IAppDbContext` |
| Infrastructure | `RequestMethodConfigurations` (con datos), cambios en `PermissionConfigurations`, `DbSet` en `AppDbContext`, una migración |
| API | `PermissionsController`, `RequestMethodsController` |
| tests | Casos en `Application.UnitTests/Permissions` y `RequestMethods`; ajustes en `TestData` y en pruebas de módulos |

## 2. Flujos

### Petición general
```mermaid
flowchart LR
    C[Cliente] --> CT[Controlador]
    CT --> V{"¿Válida?"}
    V -- No --> E400[400]
    V -- Sí --> UC[Caso de uso]
    UC --> DB[(Base de datos)]
    UC -- excepción --> GH[GlobalExceptionHandler]
    GH --> PD[ProblemDetails]
    UC -- éxito --> R["200, 201 o 204"]
```

### Crear un permiso
```mermaid
flowchart TD
    A([POST]) --> B["Recortar texto"]
    B --> C{"¿Datos válidos?"}
    C -- No --> E400[400]
    C -- Sí --> D{"¿Módulo existe y no está borrado?"}
    D -- No --> E404[404]
    D -- Sí --> M{"¿Módulo activo?"}
    M -- No --> E400b[400]
    M -- Sí --> X{"¿Método existe en el catálogo?"}
    X -- No --> E404b[404]
    X -- Sí --> N{"¿Nombre usado en ese módulo?"}
    N -- Sí --> E409[409]
    N -- No --> K{"¿Key usada?"}
    K -- Sí --> E409
    K -- No --> R{"¿Método y Route usados?"}
    R -- Sí --> E409
    R -- No --> H["Guardar con IsSystem en falso"]
    H --> I{"¿Falló un índice único?"}
    I -- Sí --> E409
    I -- No --> J([201 con Location])
```

### Editar un permiso
```mermaid
flowchart TD
    A([PUT]) --> B{"¿Datos válidos?"}
    B -- No --> E400[400]
    B -- Sí --> C{"¿Existe y no está borrado?"}
    C -- No --> E404[404]
    C -- Sí --> S{"¿Es del sistema?"}
    S -- Sí --> P{"¿Cambia Key, Route, método, módulo o Active a falso?"}
    P -- Sí --> E409s[409]
    P -- No --> N
    S -- No --> D{"¿Cambia de módulo?"}
    D -- Sí --> F{"¿Destino existe y no está borrado?"}
    F -- No --> E404b[404]
    F -- Sí --> G{"¿Destino activo?"}
    G -- No --> E400b[400]
    G -- Sí --> X
    D -- No --> X{"¿Método existe en el catálogo?"}
    X -- No --> E404c[404]
    X -- Sí --> N{"¿Nombre usado por otro permiso del módulo?"}
    N -- Sí --> E409[409]
    N -- No --> K{"¿Key o método y Route usados por otro?"}
    K -- Sí --> E409
    K -- No --> H[Guardar]
    H --> I{"¿Falló índice o concurrencia?"}
    I -- Sí --> E409
    I -- No --> J([200 con el permiso])
```

### Borrar un permiso
```mermaid
flowchart TD
    A([DELETE]) --> B{"¿Id mayor que cero?"}
    B -- No --> E400[400]
    B -- Sí --> C[Cargar permiso y sus relaciones con perfiles]
    C --> D{"¿Existe y no está borrado?"}
    D -- No --> E404[404]
    D -- Sí --> S{"¿Es del sistema?"}
    S -- Sí --> E409[409]
    S -- No --> E[Marcar DeletedAt y UpdatedAt]
    E --> F[Eliminar físicamente sus filas de ProfilePermission]
    F --> H[Un solo SaveChanges]
    H --> I([204])
```

### Borrar un módulo (cambio)
```mermaid
flowchart TD
    A([DELETE módulo]) --> B[Cargar módulo, permisos y relaciones]
    B --> C{"¿Existe y no está borrado?"}
    C -- No --> E404[404]
    C -- Sí --> S{"¿Tiene permisos del sistema no borrados?"}
    S -- Sí --> E409[409]
    S -- No --> D[Flujo actual de borrado]
```

### Listar y consultar permisos
```mermaid
flowchart TD
    A([GET]) --> B{"¿Parámetros válidos?"}
    B -- No --> E400[400]
    B -- Sí --> C{"¿Lleva id?"}
    C -- Sí --> D{"¿Existe y no está borrado?"}
    D -- No --> E404[404]
    D -- Sí --> F([200 con el permiso, su módulo y su método])
    C -- No --> G["Excluir borrados y aplicar filtros name, moduleId, methodId, active"]
    G --> O["Ordenar por módulo y luego por nombre"]
    O --> H[Contar el total]
    H --> I[Tomar la página pedida]
    I --> J([200 con items y totalCount])
```

### Listar métodos
```mermaid
flowchart TD
    A([GET request-methods]) --> B{"¿Parámetros válidos?"}
    B -- No --> E400[400]
    B -- Sí --> G["Filtrar por name parcial, si viene"]
    G --> O[Ordenar por nombre]
    O --> H[Contar el total]
    H --> I[Tomar la página pedida]
    I --> J([200 con items y totalCount])
```

## 3. Datos

Una tabla nueva (`RequestMethod`) y cambios en `Permission`.

```mermaid
erDiagram
    Module ||--o{ Permission : agrupa
    RequestMethod ||--o{ Permission : clasifica
    Permission ||--o{ ProfilePermission : asignado
    Profile ||--o{ ProfilePermission : tiene
    User |o--o{ Permission : audita
    RequestMethod {
        int Id PK "sembrado: 1 a 5"
        nvarchar10 Name "único"
    }
    Permission {
        int Id PK
        nvarchar100 Name "único por módulo si no está borrado"
        nvarchar250 Description
        nvarchar200 Route "plantilla; único con MethodId si no está borrado"
        nvarchar100 Key "único si no está borrado"
        bit Active
        bit IsSystem "nuevo, por defecto falso"
        int ModuleId FK
        int MethodId FK "nuevo, obligatorio"
        datetime2 CreatedAt
        datetime2 UpdatedAt
        datetime2 DeletedAt
        int CreatedBy FK "nuevo, nulo"
        int UpdatedBy FK "nuevo, nulo"
        int DeletedBy FK "nuevo, nulo"
        rowversion RowVersion "nuevo"
    }
```

### Cambios de esquema (una sola migración)

| Cambio | Detalle |
|---|---|
| Tabla `RequestMethod` | `Id` y `Name` (máx. 10, índice único). Datos: 1 GET, 2 POST, 3 PUT, 4 PATCH, 5 DELETE |
| `Permission.MethodId` | `int` obligatorio, clave foránea a `RequestMethod`, `Restrict` |
| `Permission.IsSystem` | `bit` obligatorio, por defecto falso |
| Índice único (`ModuleId`, `Name`) | Filtro `DeletedAt IS NULL` |
| Índice único (`MethodId`, `Route`) | Filtro `DeletedAt IS NULL` |
| Índice único `Key` | **Ya existe**, sin cambios |
| `RowVersion` | Columna `rowversion`, token de concurrencia, no expuesta |
| `CreatedBy`, `UpdatedBy`, `DeletedBy` | `int` nulos, clave foránea a `User`, `Restrict` |

El rechazo de duplicados sin distinguir mayúsculas depende de la intercalación (*collation*) de tu base; se asume una terminada en `CI_AS`.

### Antes de aplicar la migración
Comprueba con consultas de solo lectura:

1. **¿La tabla `Permission` tiene filas?** `MethodId` es obligatorio y una fila existente no tiene método. Si hay filas, avísame **antes** de aplicar: ajusto la migración para asignarles un método. Si no hay, no hay problema.
2. Que no haya pares (`ModuleId`, `Name`) repetidos entre permisos con `DeletedAt` vacío.

### ¿Conviene agregar más campos?

| Candidato | Valoración |
|---|---|
| `RowVersion`, `CreatedBy`, `UpdatedBy`, `DeletedBy`, `IsSystem`, `MethodId` | Incluidos (tu decisión) |
| Auditoría en `RequestMethod` | No: es un catálogo fijo |

## 4. Errores y logs

| Situación | Excepción u origen | Código |
|---|---|---|
| Datos inválidos (formato de `Key` o `Route`, longitudes) | FluentValidation | 400 |
| Módulo destino inactivo | `InvalidOperationException` | 400 |
| Permiso inexistente o borrado | `NotFoundException` | 404 |
| Módulo destino o método inexistente o borrado | `NotFoundException` | 404 |
| Nombre repetido en el módulo, `Key` repetida o método y `Route` repetidos | `ConflictException` | 409 |
| Permiso del sistema: borrar, desactivar o cambiar `Key`, `Route`, método o módulo | `ConflictException` | 409 |
| Borrar un módulo con permisos del sistema | `ConflictException` | 409 |
| Colisión de `RowVersion` en la misma petición | `DbUpdateConcurrencyException` convertida a `ConflictException` | 409 |
| Consulta aún sin escribir | `NotImplementedException` | 500 |
| No controlado | Cualquier otra | 500 sin detalle interno |

- Los mensajes de conflicto dicen **qué** campo choca y con qué valor.
- Los errores de validación conservan el formato actual (lista de FluentValidation).
- Si dos peticiones simultáneas superan la comprobación previa, el índice único rechaza la segunda y se vuelve a consultar para responder 409 con el mensaje claro (mismo patrón que `ModuleNameRules`).

### Logs

| Evento | Nivel | Datos |
|---|---|---|
| Permiso creado | Information | Id, `Key`, módulo |
| Permiso editado | Information | Id |
| `Key`, `Route` o método modificados | **Warning** | Id, valor anterior y nuevo (puede dejar un endpoint sin acceso) |
| Cambio de módulo | Information | Id, módulo origen y destino |
| Permiso borrado | Information | Id, relaciones con perfiles eliminadas |
| Intento de modificar o borrar un permiso del sistema, o un módulo que los contiene | Warning | Id |
| Excepción esperada (4xx) | Warning | Mensaje y ruta, sin traza |
| Excepción no controlada (500) | Error | Excepción completa |

No se registran cuerpos de petición. El usuario que hizo la operación se añadirá con la autenticación.

## 5. Contratos

### Endpoints

| Método y ruta | Entrada | Éxito | Errores | Clave de permiso futura |
|---|---|---|---|---|
| `GET /api/permissions` | `name`, `moduleId`, `methodId`, `active`, `pageNumber`, `pageSize` | 200 página de permisos | 400 | `permissions.list` |
| `GET /api/permissions/{id}` | `id` | 200 permiso | 400, 404 | `permissions.read` |
| `POST /api/permissions` | Cuerpo de creación | 201 con `Location` y permiso | 400, 404, 409 | `permissions.create` |
| `PUT /api/permissions/{id}` | `id` y cuerpo de edición | 200 permiso | 400, 404, 409 | `permissions.update` |
| `DELETE /api/permissions/{id}` | `id` | 204 | 400, 404, 409 | `permissions.delete` |
| `GET /api/request-methods` | `name`, `pageNumber`, `pageSize` | 200 página de métodos | 400 | `request-methods.list` |
| `DELETE /api/modules/{id}` (existente) | `id` | 204 | 400, 404, **409 nuevo** | `modules.delete` |

### Entradas

| DTO | Campo | Tipo | Regla |
|---|---|---|---|
| `CreatePermissionCommand` | `name` | texto | Obligatorio, máx. 100 |
| | `description` | texto | Opcional, máx. 250 |
| | `route` | texto | Obligatorio, máx. 200, empieza con `/`, sin espacios, `?` ni `#` |
| | `methodId` | entero | Obligatorio, mayor que 0, debe existir en el catálogo |
| | `key` | texto | Obligatorio, máx. 100, formato `modulo.accion` en minúsculas |
| | `active` | booleano | Opcional, por defecto `true` |
| | `moduleId` | entero | Obligatorio, mayor que 0 |
| `UpdatePermissionCommand` | `id` | entero | De la ruta, mayor que 0 |
| | `name`, `description`, `route`, `methodId`, `key`, `moduleId` | | Igual que al crear (todos se reenvían) |
| | `active` | booleano | **Obligatorio**, para que omitirlo no reactive un permiso |
| `GetPermissionsQuery` | `name` | texto | Opcional, coincidencia parcial, máx. 100 |
| | `moduleId` | entero | Opcional, mayor que 0 |
| | `methodId` | entero | Opcional, mayor que 0 |
| | `active` | booleano | Opcional |
| | `pageNumber` | entero | Por defecto 1, mínimo 1 |
| | `pageSize` | entero | Por defecto 10, entre 1 y 100 |
| `GetPermissionByIdQuery`, `DeletePermissionCommand` | `id` | entero | Mayor que 0 |
| `GetRequestMethodsQuery` | `name` | texto | Opcional, coincidencia parcial, máx. 10 |
| | `pageNumber`, `pageSize` | entero | Igual que en permisos |

Formato de `Key`: segmentos en minúsculas, dígitos o guiones, separados por puntos, al menos dos (`modules.create`, `maintenance-orders.list`). Se rechaza `Modules.Create`.

Ejemplos de `Route` válidos: `/api/modules`, `/api/modules/{id}`. Ya no lleva el método; ese va en `methodId`.

`isSystem` no se acepta en ninguna entrada. Si el cuerpo lo trae, se ignora.

### Salidas

`PermissionResponse` (el listado y el detalle usan el mismo DTO)

| Campo | Tipo |
|---|---|
| `id` | entero |
| `name`, `description` | texto |
| `route`, `key` | texto |
| `methodId` | entero |
| `methodName` | texto |
| `active` | booleano |
| `isSystem` | booleano |
| `moduleId` | entero |
| `moduleName` | texto |
| `profileCount` | entero (perfiles que lo tienen asignado) |
| `createdAt` | fecha UTC |
| `updatedAt` | fecha UTC o nulo |

`RequestMethodResponse`

| Campo | Tipo |
|---|---|
| `id` | entero |
| `name` | texto |

Los campos `createdBy`, `updatedBy`, `deletedBy` y `rowVersion` **no se exponen**: los tres primeros serían siempre nulos y el último no se usa en el contrato.

Las páginas se devuelven como `PagedResponse<T>`: `items` y `totalCount` (total sin paginar). Una página posterior a la última devuelve `items` vacío con el total correcto.

## 6. Pruebas

Mismo enfoque que módulos: SQLite en memoria con el `AppDbContext` real (ADR 0004), contextos distintos para preparar, ejecutar y comprobar, y las clases `TestDatabase` y `TestData` existentes. `EnsureCreated` incluye los datos sembrados, así que los 5 métodos existen en todas las pruebas.

| Diferencia con SQL Server | Efecto |
|---|---|
| Las comparaciones distinguen mayúsculas | Los duplicados sin distinguirlas se verifican a mano contra SQL Server |
| `RowVersion` no se genera sola | La colisión de concurrencia **no** se puede probar en SQLite. Se prueba a mano |
| No ejecuta las migraciones ni aplica longitudes | Las longitudes se prueban en los validadores; la migración se verifica al aplicarla |

| Área | Casos |
|---|---|
| Crear | Correcto con `isSystem` en falso aunque el cuerpo lo traiga; recorta espacios; mismo nombre en otro módulo permitido; nombre repetido en el mismo módulo; nombre de un permiso borrado reutilizable; el inactivo reserva nombre, `Key` y (método, `Route`); `Key` repetida; mismo `Route` con otro método permitido; mismo método y `Route` repetidos (409); módulo inexistente (404), borrado (404) e inactivo (400); método inexistente (404) |
| Editar | Correcto; inexistente; borrado; conservar los propios valores; nombre, `Key` o (método, `Route`) de otro permiso; cambio de módulo con nombre libre y ocupado; cambio a módulo inexistente, borrado e inactivo; editar sin cambiar de módulo dentro de un módulo inactivo; método inexistente |
| Permisos del sistema | Se pueden editar `Name` y `Description`; rechazan (409) cambiar `Key`, `Route`, método o módulo, poner `Active` en falso y borrarlos; reenviar los mismos valores se acepta |
| Borrar | Marca `DeletedAt`; elimina relaciones con perfiles; no toca otros permisos ni perfiles; un perfil queda sin permisos; inexistente o ya borrado |
| Borrar módulo (ajuste) | Con un permiso del sistema vigente responde 409 y no cambia nada; un permiso del sistema ya borrado no bloquea; las pruebas actuales siguen en verde |
| Consultar | Correcto con `moduleName`, `methodName`, `isSystem` y `profileCount`; inexistente; borrado |
| Listar | Cada filtro por separado y combinados; `name` parcial; excluye borrados; orden por módulo y luego nombre; paginación con `totalCount`; página fuera de rango; `moduleId` inexistente devuelve vacío |
| Listar métodos | Devuelve los 5 ordenados por nombre; filtro parcial; paginación con `totalCount`; página fuera de rango |
| Validadores | Nombre vacío, en blanco o de 101; descripción de 251; `Key` con mayúsculas, sin punto o de 101; `Route` sin `/` inicial, con espacio, con `?` o de 201; `methodId` y `moduleId` en 0; `active` ausente al editar; página 0; tamaño 0 y 101 |

Verificación manual contra SQL Server, con tu autorización porque escribe datos: duplicados con otras mayúsculas, colisión de `RowVersion`, y que los índices únicos rechacen la segunda de dos peticiones simultáneas.

## 7. Recomendaciones

- **Los endpoints quedan abiertos.** No expongas la API fuera de tu equipo hasta implementar la autorización.
- **Problema del huevo y la gallina.** Cuando exista la autorización, para crear permisos hará falta el permiso `permissions.create`. Conviene un *seed* con los permisos de administración (marcados `IsSystem`) y un perfil administrador. Decídelo al diseñar la autorización.
- **`Key` es un contrato con el código.** Tratar su edición como excepción. Valora mover el catálogo de claves a una clase de constantes.
- **`RowVersion` solo en la base** no evita pisar ediciones hechas con datos viejos. Si habrá varios administradores, expónlo después en el `PUT` (cambio de contrato).
- **Permisos y endpoints reales.** Nada impide registrar un permiso cuya ruta no corresponde a un endpoint existente. A futuro, una prueba que compare los permisos esperados con las rutas de los controladores evitaría desajustes.
- Decidir si un módulo inactivo bloquea los permisos que contiene y anotarlo en `security.md`.
- Cuando `Module` incorpore auditoría, extraer una clase base compartida.
- Unificar más adelante los errores de validación en `ValidationProblemDetails`.
- Una asignación de permiso a un perfil simultánea al borrado del permiso podría dejar una relación huérfana. Riesgo bajo; la autorización debe ignorar permisos borrados.

## Plan de implementación

1. Entidades (`Permission`, `RequestMethod`), configuraciones EF (con datos del catálogo) y `IAppDbContext`.
2. Permisos: DTOs, validadores, `PermissionRules`, `PermissionQueries`, casos de uso y controlador.
3. Métodos de petición: DTOs, validador, `RequestMethodQueries`, caso de uso y controlador.
4. Ajuste de `DeleteModuleUseCase` y de `modules.md`.
5. Archivo de migración único (sin aplicarlo).
6. Pruebas nuevas y ajuste de `TestData` y de las pruebas existentes de módulos y perfiles.
7. Documentación (`functional.md`, `domain-model.md`, `testing.md`, glosario) y colección de Postman.
8. Compilar en Docker y avisarte.

Pasos 1 a 8 hechos. Las pruebas de permisos y métodos se ejecutan en verde cuando tus consultas estén escritas y revisadas.

### Consultas que escribirás
Cada una quedará con `// TODO(manual)` y `NotImplementedException`.

Las rutas son relativas a `MantenimientoSolution/Mantenimiento.Application/`.

| # | Método y archivo | Debe lograr | La usan |
|---|---|---|---|
| 1 | `BuildList` en `Permissions/PermissionQueries.cs` | Excluir borrados, aplicar `name` (parcial), `moduleId` y `active`, ordenar por nombre del módulo y luego del permiso, y proyectar con `moduleName`, `methodName`, `isSystem` y `profileCount` | Listar |
| 2 | `FindResponseByIdAsync`, mismo archivo | Proyectar un permiso no borrado con su módulo, su método y `profileCount` | Consultar, crear, editar |
| 3 | `NameExistsAsync`, mismo archivo | Saber si otro permiso no borrado del mismo módulo usa el nombre | Crear, editar |
| 4 | `KeyExistsAsync`, mismo archivo | Saber si otro permiso no borrado usa la `Key` | Crear, editar |
| 5 | `MethodRouteExistsAsync`, mismo archivo | Saber si otro permiso no borrado usa la misma combinación de método y `Route` | Crear, editar |
| 6 | `FindForUpdateAsync`, mismo archivo | Traer el permiso no borrado, con seguimiento | Editar |
| 7 | `FindForDeleteAsync`, mismo archivo | Permiso no borrado con sus relaciones con perfiles, con seguimiento | Borrar |
| 8 | `FindModuleForPermissionAsync` en `Modules/ModuleQueries.cs` | Traer el módulo no borrado (con su `Active`) para validar el destino | Crear, editar |
| 9 | `ExistsAsync` en `RequestMethods/RequestMethodQueries.cs` | Saber si existe un método con ese id | Crear, editar |
| 10 | `BuildList`, mismo archivo | Filtrar por nombre parcial, ordenar por nombre y proyectar a `RequestMethodResponse` | Listar métodos |

La paginación (`ToPagedResponseAsync`) ya está escrita y se reutiliza. Las operaciones sobre objetos ya cargados en memoria (marcar el borrado, eliminar relaciones, asignar campos, comprobar `IsSystem`, incluida la comprobación en `DeleteModuleUseCase`) las implemento yo.

### Cómo comprobar cada una
Desde `MantenimientoSolution/`:

| Consultas | Comando |
|---|---|
| 1 a 8 | `docker compose run --rm --build unit-tests --filter "FullyQualifiedName~Permissions"` |
| 9 y 10 | `docker compose run --rm --build unit-tests --filter "FullyQualifiedName~RequestMethods"` |
| Todas | `docker compose run --rm --build unit-tests` |

## Decisiones finales

Pendientes de tu revisión del diseño. En particular, confirma o corrige los [9 supuestos nuevos](#supuestos-confirma-o-corrige) y las reglas de [`IsSystem`](#permisos-del-sistema-issystem).
