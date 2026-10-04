# Casos de uso implementados

```mermaid
flowchart LR
  EXT_USUARIO[EXT:Usuario Workflow] --> CODE_API[CODE:WorkflowTaskTerminationsController]
  CODE_API --> CODE_COMPLETE[CODE:CompleteWorkflowTaskService]
  CODE_COMPLETE --> CONCEPT_TRANSACCION[CONCEPT:Transición atómica]
  CONCEPT_TRANSACCION --> CONCEPT_ROLLOUT{CONCEPT:Rollout habilitado}
  CONCEPT_ROLLOUT --> CODE_DISABLED[CODE:DisabledWorkflowTaskNotificationDispatcher]
  CONCEPT_ROLLOUT --> CODE_DISPATCHER[CODE:WorkflowTaskNotificationDispatcher]
  CODE_DISPATCHER --> CODE_CONTEXT[CODE:IWorkflowTaskNotificationContextRepository]
  CODE_DISPATCHER --> CODE_RECIPIENTS[CODE:IWorkflowTaskNotificationRecipientRepository]
  CODE_DISPATCHER --> CODE_EMAIL[CODE:IServiceDespachoCorreo]
  CODE_EMAIL --> CONCEPT_OUTBOX[CONCEPT:Outbox durable]
  CONCEPT_OUTBOX --> EXT_WORKER[EXT:Worker del servicio de correo]
```

Los casos cubiertos son terminación normal individual, grupal, final sin tarea sucesora, replay idempotente y alarma de correo no bloqueante. Detalle de precondiciones/alternativas: `../02-Modelo-De-Requerimientos.md`.
