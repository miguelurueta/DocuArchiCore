# Observabilidad

## RequestId

El controller toma `HttpContext.TraceIdentifier` y lo propaga al service. Los errores incluyen:

- `meta.RequestId`
- `message` con `requestId`
- `errors[].Code`

## Logs

Service:

- `terceros_formulario_success`
- `terceros_formulario_unexpected`

Controller:

- `terceros_formulario_controller_unexpected`

## Actualizacion SCRUM-356

No requiere logs nuevos. El flujo existente conserva `requestId`, `usuarioId`, `idScript`, `modo` y `durationMs`. Los errores se mantienen sanitizados por el factory existente.

Campos registrados:

- `requestId`
- `fase` / `stage` logico: `controller`, `validation`, `repository`, `success`, `unexpected`
- `usuarioId` cuando este disponible
- `idScript`
- `modo`
- `durationMs`

## Sanitizacion

El factory elimina:

- rutas Windows, UNC y Unix
- SQL
- stack traces
- tokens, passwords, bearer, cookies y connection strings
