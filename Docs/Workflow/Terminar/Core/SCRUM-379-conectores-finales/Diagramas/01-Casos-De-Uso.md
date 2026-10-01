# Casos de uso implementados

```mermaid
flowchart TD
  EXT_USUARIO[EXT:Usuario Workflow]
  UC_VALIDAR[CONCEPT:Validar request claim e idempotencia]
  UC_PREPARAR[CONCEPT:Preparar tarea conector y final unica]
  UC_CLASIFICAR{CONCEPT:Destino coincide con actividad final}
  UC_NORMAL[CONCEPT:Completar transicion Normal]
  UC_FINAL[CONCEPT:Completar transicion Final]
  UC_REPLAY[CONCEPT:Reproducir resultado idempotente]
  UC_ERROR[CONCEPT:Responder error sanitizado]
  EXT_USUARIO --> UC_VALIDAR
  UC_VALIDAR --> UC_PREPARAR
  UC_PREPARAR --> UC_CLASIFICAR
  UC_CLASIFICAR -->|No| UC_NORMAL
  UC_CLASIFICAR -->|Si| UC_FINAL
  UC_NORMAL --> UC_REPLAY
  UC_FINAL --> UC_REPLAY
  UC_VALIDAR -->|Invalido| UC_ERROR
  UC_PREPARAR -->|No disponible| UC_ERROR
```

Trazabilidad: `WorkflowTaskTerminationsController.cs`, `WorkflowTerminationPreparationResolver.cs` y `CompleteWorkflowTaskService.cs`. Los casos, precondiciones y errores están detallados en `../02-Modelo-De-Requerimientos.md`.

