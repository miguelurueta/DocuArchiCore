## Why

La grabación del operador muestra un motivo vacío al preparar destino: el servidor rechaza, pero la UI solo muestra un error genérico sin identificar el campo. Hay restricciones HTML que no se ejecutan porque las acciones son botones fuera de formularios.

## What Changes

- Validar campos por acción antes de enviar peticiones; mensajes junto al campo y foco después de habilitar controles.
- Conservar reservas opcionales para borrador y validar pareja ID/referencia cuando se capture.
- Validar constructor y perfil según condiciones activas, sin cambiar el contrato HTTP ni restricciones del servidor.
- Pruebas de navegador con casos vacíos/incorrectos/válidos y documentación incremental propia.

## Capabilities

### New Capabilities
- `asistente-local-validacion-campos`: validación accesible por campo en plantillas portables.

### Modified Capabilities
Ninguna especificación publicada.

## Impact

Frontend HTML/JS del asistente local. Sin cambios de APIs, SQL, DB, C#, CI o asignaciones productivas. Antecedentes: asistente-local-plantillas-portables-rbac y asistente-local-recuperacion-sesion-recarga.
