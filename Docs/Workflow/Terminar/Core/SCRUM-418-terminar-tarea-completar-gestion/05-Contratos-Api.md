# Contratos API

## GET política

| Campo | Contrato |
|---|---|
| Verbo y ruta | `GET /api/radicacion/estados/{idEstadoRadicado:long}/politica-terminacion` |
| Acción | `RadicationCompletionPolicyController.GetPolicy(long, CancellationToken)` |
| Autorización | `[Authorize]`; claims `defaulalias`, `usuarioid`; `defaulaliaswf` requerido efectivamente para modos Workflow |
| Entrada | Route `idEstadoRadicado`, entero positivo; sin body |
| Salida | `AppResponses<RadicationCompletionPolicyDto>` |
| HTTP declarado | 200, 400, 401, 403, 404, 409, 500, 503 |
| Efecto | Sólo lectura; no cambia tarea, Radicación, respuesta ni auditoría |

En modo gestionado, `workflow` contiene `taskId`, `tokenVersion` y `managedDestinationPreview { destinationLabel, previewToken }`; `nextAction.commandUri` apunta al POST canónico. No expone IDs destino, respuesta, plantilla ni alias.

## POST confirmación

| Campo | Contrato |
|---|---|
| Verbo y ruta | `POST /api/workflow/tareas/{idTarea:long}/terminaciones` |
| Acción | `WorkflowTaskTerminationsController.CompleteAsync(long, CompleteWorkflowTaskRequestDto, string?, CancellationToken)` |
| Autorización | `[Authorize]`; claims `IdUsuarioWorkflow` y `emp`; Services usa además claims de alias/identidad |
| Headers | `Idempotency-Key` obligatorio; `Content-Type: application/json` |
| Entrada gestionada | `{ tokenVersion, policyVersion, managedDestinationPreviewToken }`; `idConector` debe estar ausente |
| Entrada manual | `{ tokenVersion, idConector }`; política y token gestionado deben estar ausentes |
| Salida | `AppResponses<CompleteWorkflowTaskResponseDto>` |
| HTTP declarado | 200, 400, 401, 403, 404, 409, 422, 500, 503 |

`CompleteWorkflowTaskResponseDto` contiene `idTareaCerrada`, `idTareaSucesora`, `radicacionActualizada`, `modoConsistencia`, `idAuditoria`, `idEstadoCreado`, `tipo` y `notificacion`. En modo gestionado la notificación queda `NotRequested`; la estructura permanece por compatibilidad del endpoint compartido.

## Validaciones y sanitización

- `[JsonUnmappedMemberHandling.Disallow]` rechaza propiedades desconocidas en el request.
- `tokenVersion > 0` y exactamente una forma de selección son obligatorios.
- El payload hash incluye únicamente las cuatro propiedades normalizadas del request; la clave se toma exclusivamente del header.
- La etiqueta del preview es informativa; el POST no confía en ella ni la recibe.
- Los errores públicos contienen código, mensaje seguro y `requestId`; no contienen SQL, stack trace, token, Authorization ni connection string.
