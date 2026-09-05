# Contrato API

`POST /api/workflow/tareas/{idTarea}/terminaciones`

Headers obligatorios: `Authorization` e `Idempotency-Key`.
La identidad viene sólo del claim `IdUsuarioWorkflow`.

## Request

```json
{
  "tokenVersion": "version-servidor-observada",
  "idConector": 52
}
```

Para selección gobernada, usar `policyVersion` y `managedDestinationPreviewToken`.
Sólo una forma es válida. Se rechazan alias, destino, ruta, permisos y campos extra.

## Response

| Respuesta | Significado |
|---|---|
| 200 | Resultado canónico; un replay compatible lo conserva. |
| 400 | Ruta, cuerpo o header inválido. |
| 401 / 403 | No autenticado / no autorizado. |
| 404 | La tarea no existe o ya no está activa. |
| 409 | Token, conector, concurrencia o intención incompatibles. |
| 422 | Regla no satisfecha u operación diferida. |
| 500 | Falla sanitizada; conservar `requestId`. |
| 503 | Topología o preparación no disponible; no hubo escritura. |

## Codigos HTTP

200 confirma o reproduce el resultado canónico; 400, 401, 403, 404, 409, 422, 500 y
503 conservan la semántica de la tabla y el sobre `AppResponses<T>`.

## Codigos Funcionales

La respuesta de error expone, según el caso, `WORKFLOW_REQUEST_INVALID`,
`WORKFLOW_ACCESS_DENIED`, `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE`,
`WORKFLOW_CONNECTOR_UNAVAILABLE`, `WORKFLOW_RULE_VALIDATION_FAILED`,
`WORKFLOW_TASK_CONCURRENCY_CONFLICT`,
`WORKFLOW_IDEMPOTENCY_KEY_REUSED_WITH_DIFFERENT_PAYLOAD`,
`WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE` o el código técnico sanitizado.

## Sanitizacion

Las respuestas son `AppResponses<T>` con código estable, mensaje apto y `requestId`.
Nunca incluyen excepciones, SQL, claves de idempotencia ni tokens.

## Compatibilidad

Es un endpoint nuevo: no cambia payloads existentes. Los clientes deben conservar el
payload y `Idempotency-Key` al reintentar; no deben persistir ni registrar el token de
preview, la clave ni respuestas con datos sensibles.
