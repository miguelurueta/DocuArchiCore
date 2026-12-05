## Why

El ensayo aportado mide 145435 bytes/170 líneas; 139205 bytes (96%) son precondiciones. Comprueba 61 columnas y 81 condiciones de filas globales para cinco INSERT y dos UPDATE del catálogo OCR. La protección global produce archivos difíciles de revisar y conflictos por cambios ajenos.

## What Changes

- Derivar alcance de registros afectados y dependencias reales (ancestros, rutas, permisos, perfiles, actores y relaciones).
- Reutilizar el alcance para revalidación de exportación, SQL y clasificación de verificación posterior.
- Compactar comprobación de esquema y literales ASCII legibles; conservar codificación segura cuando sea necesaria.
- Mantener transacción, confirmaciones, AUTO_INCREMENT, equivalencia/replay y ROLLBACK. No cambiar la intención del catálogo seleccionado.
- Probar cambios ajenos permitidos y relacionados rechazados, tamaño no dependiente del catálogo ajeno, relaciones extra/impacto compartido y regresiones Docker/HTTP.

## Capabilities

### New Capabilities
- `asistente-local-sql-alcance-acotado`: SQL y revalidación limitados a la operación y dependencias.

### Modified Capabilities
Ninguna especificación publicada.

## Impact

Asistente local PS, tests y documentación propia, SCRUM pendiente. Sin API principal/C#/CI ni DML en bases reales. Cambia deliberadamente qué modificaciones provocan conflicto en APIs locales existentes: aplicar ERR-01..08 y evidenciar compatibilidad. Antecedente menús AUTO_INCREMENT y plantillas portables.
