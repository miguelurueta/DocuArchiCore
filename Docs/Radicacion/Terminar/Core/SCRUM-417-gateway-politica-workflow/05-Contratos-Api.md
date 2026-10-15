# Contratos API

## Endpoint

- Método y ruta: `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`.
- Autenticación: bearer token obligatorio; `[Authorize]` se conserva.
- Claims: identidad Gestión y alias se extraen del contexto confiable; nunca del cliente.
- Request: sólo `idEstadoRadicado` positivo en ruta; no existe body.
- Response: `AppResponses<RadicationCompletionPolicyDto>` con `requestId`.

El DTO conserva `PolicyVersion`, `Mode`, `Action`, `Workflow` y `NextAction`. Para
`WorkflowConnectorSelection`, `workflow.taskId` y
`workflow.transitionsPreviewUri=/api/workflow/tareas/{idTarea}/transiciones` aparecen sólo después
de revalidar autorización y pertenencia.

## Codigos HTTP

Se conservan los códigos existentes del controller: éxito `200` y errores estructurales,
autorización, ausencia, conflicto, indisponibilidad o falla técnica según la factory institucional.

## Codigos Funcionales

Se mantienen los códigos del catálogo de política. La rama gestionada sin resolvedor devuelve
`WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`; no inventa destino, token o URI parcial.

## Sanitizacion

Los errores mantienen `Code`, `UserMessage` y `requestId`. No exponen `ex.Message`, stack trace,
SQL, alias, connection strings, claims completos, token ni rutas físicas.

## Compatibilidad

No cambian ruta, verbo, request, wrapper, nombres JSON ni OpenAPI público. El contexto ampliado es
un modelo interno y no puede ser enviado por frontend.

## Preview ejecutable `WorkflowManagedDestination` (SCRUM-418)

Cuando la política requiere respuesta, el gateway real devuelve `policyVersion`,
`workflow.taskId`, `workflow.tokenVersion` (`Int64` canónico), una etiqueta segura, un
`previewToken` opaco y temporal, y
`nextAction.commandUri=/api/workflow/tareas/{taskId}/terminar`.

El POST acepta exclusivamente una forma manual (`tokenVersion + idConector`) o una gestionada
(`tokenVersion + policyVersion + managedDestinationPreviewToken`). Rechaza propiedades
desconocidas. Usuario, grupo, actividad, ruta, plantilla, respuesta, aliases y destino nunca son
autoritativos desde HTTP. Al confirmar se recalcula la resolución y se compara el fingerprint
protegido.

Errores estables incluyen `WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID`,
`WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`, `WORKFLOW_RESPONSE_REQUIRED`,
`WORKFLOW_RESPONSE_INCOMPLETE` y `WORKFLOW_RESPONSE_APPROVAL_PENDING`; el `requestId` se normaliza
antes de incorporarlo al wrapper público.
