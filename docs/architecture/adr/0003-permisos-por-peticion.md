# 0003 Permisos consultados en cada petición

**Estado:** Aceptado

## Contexto
Los permisos pueden viajar en el JWT o consultarse en el servidor.

## Decisión
El JWT identifica al usuario. Los permisos se consultan en la base de datos en cada petición.

## Consecuencias
- Revocar un permiso o desactivar un usuario surte efecto de inmediato.
- Una consulta adicional por petición: debe ser una sola proyección, sin cargar entidades completas.
- Si el rendimiento lo exige, un ADR nuevo puede introducir caché.
