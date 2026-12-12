# Requisitos funcionales

| ID | Requisito | Estado |
|---|---|---|
| RF-01 | Administrar equipos (alta, consulta, edición, baja lógica) | ✅ |
| RF-02 | Consultar estados de orden | ✅ |
| RF-03 | Administrar usuarios. El alta solo la hace un administrador | 🟡 falta restringir y asignar perfil |
| RF-04 | Administrar perfiles y sus permisos | 🟡 |
| RF-05 | Administrar módulos y permisos | 🟡 faltan las consultas de módulos ([diseño](../design/modules.md)) y de permisos ([diseño](../design/permissions.md)) |
| RF-06 | Iniciar sesión con correo y contraseña | ⬜ |
| RF-07 | Renovar la sesión con refresh token y cerrarla | ⬜ |
| RF-08 | Autorizar cada endpoint según los permisos del perfil | ⬜ |
| RF-09 | Administrar órdenes de mantenimiento | ⬜ reglas por definir |
| RF-10 | Recuperar contraseña | ⬜ etapa posterior |

## Reglas de negocio
| ID | Regla | Estado |
|---|---|---|
| RN-01 | El correo es único entre usuarios no eliminados | 🟡 sin índice en base de datos |
| RN-02 | La contraseña exige 8 caracteres, mayúscula, minúscula, número y símbolo | ✅ al crear |
| RN-03 | El nombre de perfil es único entre perfiles no eliminados | 🟡 solo al crear |
| RN-04 | No se elimina un perfil con usuarios asociados | 🟡 ver deuda técnica |
| RN-05 | Un perfil tiene al menos un permiso. Se exige al crear y editar; borrar un módulo puede dejarlo sin ninguno | ✅ |
| RN-06 | Las bajas son lógicas (`DeletedAt`) | ✅ |
| RN-07 | Reglas de órdenes: creación, asignación, transiciones, reapertura | ⬜ por definir |
| RN-08 | El nombre de módulo es único entre módulos no eliminados, sin distinguir mayúsculas ni espacios en los extremos | 🟡 falta la consulta y aplicar el índice |
| RN-09 | Eliminar un módulo elimina (baja lógica) sus permisos y borra físicamente su relación con los perfiles | 🟡 falta la consulta |
| RN-10 | Un perfil no admite permisos inexistentes o eliminados | 🟡 falta la consulta |
| RN-11 | El nombre de un permiso es único dentro de su módulo entre permisos no eliminados, sin distinguir mayúsculas ni espacios en los extremos. Puede repetirse entre módulos. Los inactivos reservan su nombre | 🟡 falta la consulta y aplicar el índice |
| RN-12 | La clave (`Key`, formato `modulo.accion`) es única entre permisos no eliminados | 🟡 falta la consulta (el índice ya existe) |
| RN-13 | La combinación de método y ruta es única entre permisos no eliminados. El método sale de un catálogo fijo (GET, POST, PUT, PATCH, DELETE) | 🟡 falta la consulta y aplicar el índice |
| RN-14 | Un permiso solo se crea o se mueve a un módulo existente, no eliminado (404) y activo (400) | 🟡 falta la consulta |
| RN-15 | Eliminar un permiso lo da de baja lógica y borra físicamente su relación con los perfiles. Puede dejar un perfil sin permisos (excepción a RN-05) | 🟡 falta la consulta |
| RN-16 | Un permiso del sistema (`IsSystem`) no se borra ni se desactiva, no cambia clave, ruta, método ni módulo y solo admite editar nombre y descripción. La API no crea ni modifica `IsSystem` | 🟡 falta la consulta |
| RN-17 | Un módulo con permisos del sistema no eliminados no se puede eliminar (409) | ✅ |
