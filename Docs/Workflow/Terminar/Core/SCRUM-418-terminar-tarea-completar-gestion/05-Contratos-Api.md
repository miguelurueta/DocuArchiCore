# Contratos API

Se documentan Autenticacion, Claims, Request, Response, Codigos HTTP, Codigos Funcionales, Compatibilidad y Sanitizacion.

## Preview

- Método HTTP y ruta: `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`.
- Controller/acción: `RadicationCompletionPolicyController`.
- Autenticación: Bearer; claims de usuario, Workflow y alias de bases.
- Feature flag: `RADICACION_TERMINATION_POLICY`.
- Request: parámetro route `idEstadoRadicado`.
- Response: `AppResponses<RadicationCompletionPolicyDto>` con `mode`, `policyVersion`, `taskId`, `tokenVersion`, `managedDestinationPreview.destinationLabel`, `previewToken` y URI canónica.

## Confirmación

- Método HTTP y ruta: `POST /api/workflow/tareas/{idTarea}/terminaciones`.
- Controller/acción: `WorkflowTaskTerminationsController`.
- Autenticación y claims: Bearer, usuario Gestión/Workflow y alias confiables.
- Headers: `Idempotency-Key` y `Content-Type: application/json`.
- Request: `{ tokenVersion, policyVersion, managedDestinationPreviewToken }`; no acepta IDs destino.
- Response success: `AppResponses<CompleteWorkflowTaskResultDto>`, HTTP 200; replay incluye `meta.status=replayed`.
- Códigos HTTP: 400 validación/token, 401/403 autenticación/autorización, 404 ausente, 409 concurrencia/idempotencia, 500 infraestructura.
- Códigos funcionales: catálogos `WORKFLOW_*` y `RADICATION_*`, con `UserMessage`.

## Compatibilidad y sanitización

La modalidad ManualConnector conserva request/response. Los errores incluyen `requestId` y no exponen SQL, rutas, stack trace, tokens, passwords, headers Authorization ni connection strings.
