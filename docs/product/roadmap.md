# Roadmap

## Base (en curso)
| # | Entregable | Estado |
|---|---|---|
| 1 | CRUD de equipos | ✅ |
| 2 | Catálogo de estados de orden (consulta) | ✅ |
| 3 | CRUD de usuarios | 🟡 |
| 4 | CRUD de perfiles (sin controlador) | 🟡 |
| 5 | Módulos y permisos (solo entidades) | ⬜ |
| 6 | Inicio de sesión, JWT y refresh token | ⬜ |
| 7 | Autorización por permiso | ⬜ |
| 8 | Órdenes de mantenimiento | ⬜ |
| 9 | Frontend React + TypeScript | ⬜ |

## Ideas de funcionalidad
Ordenadas de menor a mayor dificultad sugerida. Ninguna está comprometida.

| Funcionalidad | Qué es | Qué practicas |
|---|---|---|
| Áreas y ubicaciones | Convertir `Equipment.Area` en catálogo jerárquico | Migración con datos existentes, relaciones |
| Ciclo de vida de la orden | Asignar, iniciar, completar, cancelar con reglas | Dominio con comportamiento y sus pruebas |
| Bitácora de trabajo | El técnico registra actividades y horas | Agregados, consultas con `Include` |
| Historial de cambios | Quién cambió qué y cuándo | Interceptores de `SaveChanges` |
| Tablero de indicadores | Órdenes por estado, MTTR, MTBF | LINQ de agregación y proyección |
| Planes preventivos | Generar órdenes automáticamente por periodicidad | `BackgroundService`, manejo de fechas |
| Refacciones e inventario | Consumo de piezas por orden | Transacciones y concurrencia (`rowversion`) |
| Evidencias | Adjuntar fotos o documentos a la orden | Carga de archivos y almacenamiento |
| Notificaciones | Aviso al asignar o vencer una orden | Eventos de dominio, correo, resiliencia |

**Sugerencia:** después de la base, empieza por *Ciclo de vida de la orden*. Es lo que más justifica Clean Architecture.
