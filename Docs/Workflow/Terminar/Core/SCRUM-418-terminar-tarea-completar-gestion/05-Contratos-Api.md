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

## Mecanismos independientes

| Valor | Tipo/origen | Finalidad | Validación en POST |
|---|---|---|---|
| `tokenVersion` | `long`, `StateId` activo; proviene del preview manual o de la política | Concurrencia optimista | Relectura y comparación exacta `task.StateId == tokenVersion`, también bajo bloqueo |
| `managedDestinationPreviewToken` | `string` opaco protegido, sólo modo gestionado | Integridad y vigencia del snapshot de destino | Data Protection, expiración, identidad, versión de política y fingerprint recalculado |
| `Idempotency-Key` | header `string` generado por intención | Replay seguro del mismo comando | Clave + hash canónico del payload; una clave con payload distinto se rechaza |

Estos valores no son intercambiables. Ninguno sustituye autenticación, autorización ni revalidación de propietario.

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
- `tokenVersion` debe ser JSON number `Int64`, `> 0`, y exactamente una forma de selección es obligatoria. Strings y hashes no son compatibles.
- El payload hash incluye únicamente las cuatro propiedades normalizadas del request; la clave se toma exclusivamente del header.
- La etiqueta del preview es informativa; el POST no confía en ella ni la recibe.
- Los errores públicos contienen código, mensaje seguro y `requestId`; no contienen SQL, stack trace, token, Authorization ni connection string.
