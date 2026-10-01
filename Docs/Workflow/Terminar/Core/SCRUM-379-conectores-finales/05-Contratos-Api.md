# Contrato API verificado

| Verbo | Ruta completa | Autorización | Entrada | Salida |
|---|---|---|---|---|
| `POST` | `/api/workflow/tareas/{idTarea:long}/terminaciones` | `[Authorize]` (Bearer configurado por la API), claim `IdUsuarioWorkflow`; el resolver usa `defaulaliaswf` | `CompleteWorkflowTaskRequestDto`, header `Idempotency-Key` | `AppResponses<CompleteWorkflowTaskResponseDto>` |

No hay política o rol nombrado en el método/controller.

## Request

```json
{
  "tokenVersion": 2595,
  "idConector": 9
}
```

`tokenVersion > 0`; exactamente una forma de selección: manual (`idConector > 0` y campos gestionados vacíos) o formalmente gestionada (`idConector` nulo y ambos strings no vacíos). Campos JSON desconocidos se rechazan. La selección gestionada pasa el controller, pero el resolver concreto actual responde preparación no disponible.

## Response Final

```json
{
  "idTareaCerrada": 977,
  "idTareaSucesora": null,
  "radicacionActualizada": false,
  "modoConsistencia": 1,
  "idAuditoria": 381,
  "idEstadoCreado": 2596,
  "tipo": "Final"
}
```

## Estados y códigos

| HTTP | Códigos funcionales posibles |
|---|---|
| 200 | `completed` o `replayed` en `meta.status` |
| 400 | `WORKFLOW_REQUEST_INVALID` |
| 401 | Producido por autenticación antes del método |
| 403 | `WORKFLOW_TASK_ACCESS_DENIED` |
| 404 | `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE` |
| 409 | conector, destino gestionado, concurrencia o idempotencia |
| 422 | reglas, tipo no soportado, configuración de evento, final ausente o ambigua |
| 500 | `WORKFLOW_TRANSACTION_UNEXPECTED_ERROR` |
| 503 | atomicidad o preparación no disponible |

La fábrica de errores entrega mensaje sanitizado, `errors[]`, `meta.status`, `requestId` y versión `1.0`.
