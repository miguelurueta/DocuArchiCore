## Why

La grabación muestra Generar paquete SQL deshabilitado incluso con revisión marcada. El plan no aplicable por IDs nuevos sin reserva se distingue al comienzo de revisión, pero no explica cómo continuar junto al botón.

## What Changes

- Mostrar estado y causa junto a Generar paquete SQL, con menús pendientes y acción para volver a sus reservas.
- Mantener bloqueo de borrador y respetar confirmaciones exigidas por el plan vigente.
- Preservar datos al volver; exigir preparar de nuevo y revisar el plan resultante.
- Probar HTTP y navegador con snapshot sintético, exportación real de archivos y rechazo de bypass, sin DB.

## Capabilities

### New Capabilities
- `asistente-local-explicar-bloqueo-sql`: explicación y recuperación del bloqueo de exportación.

### Modified Capabilities
Ninguna especificación publicada.

## Impact

Solo frontend plantillas.js. Servidor/SQL/autorización sin cambios. Antecedentes: asistente-local-plantillas-portables-rbac, asistente-local-validacion-campos. Documentación propia por cambio, SCRUM pendiente.
