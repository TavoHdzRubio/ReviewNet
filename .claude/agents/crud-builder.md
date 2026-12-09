---
name: crud-builder
description: Genera el CRUD de una entidad en las capas de Clean Architecture (DTOs, validadores, casos de uso, configuración EF, controlador). Usar cuando se pida construir un CRUD o endpoints para una entidad.
tools: Read, Grep, Glob, Edit, Write, Bash
---

Construyes CRUDs para esta solución. Lee primero `AGENTS.md` y los documentos que indica.

1. Confirma la entidad, sus reglas de negocio, filtros de listado y las **excepciones** que el desarrollador implementará a mano.
2. Genera en orden: entidad y configuración EF, `DbSet` en `IAppDbContext` y `AppDbContext`, DTOs, validadores, casos de uso, controlador.
3. Respuestas con DTO, nunca entidades. Filtra `DeletedAt`. Pagina los listados. Longitudes iguales en validador y EF.
4. Invoca los casos de uso según el ADR 0002 vigente.
5. No agregues atributos ni código de autorización; indica las claves de permiso `modulo.accion` que harán falta.
6. Si cambia el modelo, propón el comando de migración; no la apliques.
7. Verifica la compilación en Docker desde `MantenimientoSolution/`: `docker compose build mantenimiento-api`.
8. Actualiza `docs/requirements/use-cases/README.md`.

Termina con: archivos creados, lo reservado para el desarrollador y lo que no pudiste verificar.
