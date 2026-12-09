# Estándares de código

- Código en inglés; documentación y mensajes al usuario en español.
- *File-scoped namespaces*, `Nullable` habilitado, sufijo `Async` en métodos asíncronos propios (excepto `Handle`).
- Propagar `CancellationToken`.
- Organización en Application: `<Modulo>/{DTOs, UseCases, Validators}`.
- Nombres: `Create<Entidad>Command`, `Get<Entidad>sQuery`, `<Entidad>Response`, `<Accion><Entidad>UseCase`, `<Peticion>Validator`.
  - 🟡 `Equipment` usa `...Request`; `Users` y `Profiles` aún usan la carpeta `UserCases`. Lo nuevo sigue las reglas de arriba.
- Consultas de solo lectura: `AsNoTracking` y proyección a DTO con `Select`.
- Filtrar `DeletedAt == null` en toda lectura y actualización.
- Las longitudes de los validadores coinciden con las configuraciones de EF.

## Git
- Ramas `feature/...`, `fix/...`, `docs/...`; integrar a `main` por pull request.
- Commits pequeños; se sugiere [Conventional Commits](https://www.conventionalcommits.org/es/).
