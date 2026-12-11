# Documentación de Mantenimiento

Sistema de órdenes de mantenimiento de equipos. Proyecto de entrenamiento en .NET 10 con Clean Architecture.

**Estados usados en toda la documentación:** ✅ Implementado · 🟡 Parcial · ⬜ Pendiente

| Carpeta | Documento | Contenido |
|---|---|---|
| product | [Visión](product/vision.md) | Objetivo, perfiles y alcance |
| product | [Glosario](product/glossary.md) | Términos de negocio y su nombre en código |
| product | [Roadmap](product/roadmap.md) | Funcionalidad futura e ideas |
| requirements | [Funcionales](requirements/functional.md) | Qué debe hacer el sistema |
| requirements | [No funcionales](requirements/non-functional.md) | Calidad, seguridad, operación |
| requirements | [Casos de uso](requirements/use-cases/README.md) | Catálogo, permisos y plantilla |
| architecture | [Visión general](architecture/overview.md) | Capas y dependencias |
| architecture | [Modelo de dominio](architecture/domain-model.md) | Entidades y relaciones |
| architecture | [Seguridad](architecture/security.md) | JWT, refresh token y permisos |
| architecture | [Decisiones (ADR)](architecture/adr/README.md) | Por qué se decidió cada cosa |
| design | [Módulos](design/modules.md) | Diseño y avance de la administración de módulos |
| api | [Convenciones](api/conventions.md) | Rutas, respuestas y errores |
| development | [Puesta en marcha](development/getting-started.md) | Ejecución con Docker |
| development | [Configuración](development/configuration.md) | Variables de entorno y secretos |
| development | [Base de datos](development/database.md) | Migraciones |
| development | [Pruebas](development/testing.md) | Tipos y proyectos de prueba |
| development | [Estándares](development/coding-standards.md) | Convenciones de código |
| development | [Deuda técnica](development/technical-debt.md) | Defectos y pendientes conocidos |

## Mantenimiento de la documentación

- Un cambio de comportamiento actualiza su documento en el mismo commit.
- Una decisión importante se registra como ADR nuevo. Un ADR aceptado no se reescribe: se reemplaza por otro.
