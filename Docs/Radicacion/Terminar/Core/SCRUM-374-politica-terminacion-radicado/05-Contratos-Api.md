# Contrato API

`GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`

Requiere autenticación. Claims consumidos: `defaulalias`, `usuarioid` y opcionalmente `defaulaliaswf`.

## Autenticación y Claims

La operación exige JWT y `[Authorize]`. `defaulalias` y `usuarioid` son obligatorios y se validan antes de leer datos; `defaulaliaswf` es opcional.

## Request

Path parameter `idEstadoRadicado` positivo. No tiene cuerpo de request.

## Response

La respuesta usa `AppResponses<RadicationCompletionPolicyDto>`.

## Éxito — cierre declarativo

```json
{
  "success": true,
  "data": {
    "policyVersion": "1.0",
    "mode": "CloseRadication",
    "action": {
      "key": "close-radication",
      "label": "Terminar radicado",
      "requiresConfirmation": true,
      "confirmationMessage": "¿Confirma la terminación del radicado?"
    },
    "nextAction": { "operation": "CloseRadication" }
  },
  "meta": { "status": "ok", "requestId": "...", "responseVersion": "1.0" }
}
```

`nextAction.operation` no es un endpoint ni una autorización de ejecución; el comando se añadirá en el incremento que implemente la transacción.

## Codigos HTTP y Codigos Funcionales

| Código | HTTP | Significado |
|---|---:|---|
| `RADICACION_COMPLETION_POLICY_DISABLED` | 503 | Feature apagada. |
| `RADICACION_COMPLETION_POLICY_NOT_CONFIGURED` | 400 | Datos de terminación incompletos. |
| `RADICACION_COMPLETION_POLICY_CONFLICT` | 409 | Configuración contradictoria. |
| `RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE` | 404 | Estado inexistente o no disponible. |
| `RADICACION_COMPLETION_ACCESS_DENIED` | 403 | Sin pertenencia sobre el estado. |
| `WORKFLOW_TASK_NOT_ACTIVE` | 409 | Tarea no disponible. |
| `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` | 503 | No existe capacidad Workflow para destino gestionado. |

Todo error conserva `AppResponses<T>`, un `AppError` con `Code` y `UserMessage`, y `meta.requestId`.

## Compatibilidad

Es un endpoint nuevo y aditivo. `policyVersion` permite evolucionar los DTO sin que Frontend infiera reglas no declaradas.

## Sanitizacion

No se entregan SQL, aliases, tokens, secretos, rutas físicas ni `ex.Message` crudo. El texto de UI proviene de `UserMessage`.

## Compatibilidad SCRUM-417

El endpoint, verbo, route, wrapper y DTO público permanecen iguales. El contexto adicional usado
para autorizar Workflow es exclusivamente interno. En modo `WorkflowConnectorSelection`, una tarea
válida publica la URI canónica de preview ya existente. En modo `WorkflowManagedDestination`, la
ausencia de una capacidad compartida completa devuelve
`WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`; no se publica token, destino o comando parcial.
