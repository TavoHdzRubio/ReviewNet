# Instrucciones para agentes de IA

Sistema de órdenes de mantenimiento: API en .NET 10 con Clean Architecture, en `MantenimientoSolution/`. Es un **proyecto de entrenamiento**: el desarrollador está aprendiendo, así que explica brevemente las decisiones no obvias.

## Reglas obligatorias
1. **Docker siempre.** No ejecutes `dotnet run`, `dotnet test`, `dotnet build` ni `dotnet ef` en el anfitrión. Comandos en `docs/development/getting-started.md` y `database.md`.
2. **JWT, refresh token y permisos los implementa el desarrollador.** No escribas ni modifiques ese código salvo petición explícita; puedes explicar y revisar.
3. **Respeta las excepciones de cada petición.** Si el desarrollador reserva una consulta LINQ o un caso de prueba, no lo implementes:
   - Consulta: deja `// TODO(manual): <qué debe lograr>` y `throw new NotImplementedException();`.
   - Prueba: crea el método con `[Fact(Skip = "TODO(manual): <qué debe comprobar>")]`.
   - Lista al final todo lo reservado. No des la solución si no la piden.
4. Si falta una regla de negocio, pregunta; no la inventes.
5. Nunca escribas secretos en archivos versionados.
6. No hagas commits ni push sin que se pida.
7. No apliques migraciones a la base de datos sin confirmación.

## Antes de escribir código
- `docs/architecture/overview.md`
- `docs/development/coding-standards.md`
- `docs/api/conventions.md`
- `docs/architecture/adr/README.md` (un ADR "Propuesto" aún no se aplica)

No copies los defectos listados en `docs/development/technical-debt.md`.

## Agentes
Definidos en `.claude/agents/`. Claude Code los carga automáticamente. Con otra herramienta, abre el archivo del agente y sigue sus instrucciones (ignora el encabezado entre `---`).

| Agente | Para qué |
|---|---|
| `crud-builder` | Generar un CRUD completo |
| `test-writer` | Escribir pruebas |
| `code-reviewer` | Revisar cambios sin modificarlos |
| `mentor` | Explicar y guiar sin escribir tu código |
| `docs-keeper` | Sincronizar la documentación con el código |
