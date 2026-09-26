# Contratos API

SCRUM-378 no agrega una ruta pública de ejecución de eventos.

Endpoint existente:

`POST /api/workflow/tareas/{idTarea}/terminaciones`

## Request permitido

- Ruta: `idTarea`.
- Header: `Idempotency-Key`.
- Body: `tokenVersion` y exactamente una de estas selecciones:
  - `idConector`; o
  - `policyVersion` + `managedDestinationPreviewToken`.

## Campos no permitidos

El cliente no puede enviar:

- nombre de handler;
- assembly;
- tipo/fase de evento;
- feature flag;
- payload arbitrario de evento;
- datos documentales, secretos o conexiones.

El DTO usa `JsonUnmappedMemberHandling.Disallow`, por lo que campos adicionales se rechazan durante binding.

## Respuestas

El controller conserva `[ApiController]`, `[Authorize]`, `AppResponses<T>` y respuestas declaradas para 200, 400, 401, 403, 404, 409, 422, 500 y 503.

