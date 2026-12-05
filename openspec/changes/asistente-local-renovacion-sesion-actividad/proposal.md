## Why

Solicitud local 94593736e0584129a4a26c50d028bed7: HTTP 401 SESSION_REQUIRED, sin causa específica ausente/vencida en el log actual. El timeout del servidor se renueva por HTTP, no por edición del formulario: una persona puede perder sesión mientras trabaja sin enviar consultas.

## What Changes

- Renovar con POST /local/session {reanudar:true} existente mientras hay interacción reciente y documento visible.
- Conservar timeout de servidor, bootstrap de un uso, cookie/Origin/CSRF y rechazo de sesiones vencidas.
- Al recibir 401 detener renovación y explicar reinicio, conservando campos para copiar. No reejecutar operaciones de negocio.
- Probar actividad/inactividad/visibilidad/vencimiento y abrir sesión nueva para el operador.

## Capabilities

### New Capabilities
- `asistente-local-renovacion-sesion-actividad`: continuidad de autenticación durante edición activa.

### Modified Capabilities
Ninguna especificación publicada.

## Impact

Solo HTML/JS inline del asistente. Sin nuevo endpoint ni cambio de contrato/error HTTP, TTL servidor, PS, DB, C#, SQL o CI. Carpeta propia, SCRUM pendiente; antecedente recuperación de sesión/menús auto incrementales.
