# Requisitos no funcionales

| ID | Categoría | Requisito | Estado |
|---|---|---|---|
| RNF-01 | Portabilidad | Ejecución, pruebas y migraciones en Docker Desktop (el equipo bloquea las DLL locales) | ✅ |
| RNF-02 | Seguridad | Contraseñas con PBKDF2 y sal aleatoria | ✅ |
| RNF-03 | Seguridad | Ningún secreto en el repositorio | ⬜ |
| RNF-04 | Seguridad | Ninguna respuesta expone la contraseña ni su hash | ⬜ |
| RNF-05 | Errores | Formato `ProblemDetails` en todos los errores | 🟡 |
| RNF-06 | Mantenibilidad | Dependencias hacia el dominio, según Clean Architecture | ✅ |
| RNF-07 | Calidad | Cada caso de uso tiene pruebas | ⬜ |
| RNF-08 | Rendimiento | Todo listado pagina, con tamaño máximo | 🟡 |
| RNF-09 | Observabilidad | Logging estructurado y health checks | ⬜ |
