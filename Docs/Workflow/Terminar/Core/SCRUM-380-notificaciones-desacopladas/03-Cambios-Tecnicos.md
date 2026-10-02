# Cambios técnicos

## Flujo implementado

```text
[Cliente autenticado]
        |
        v
[WorkflowTaskTerminationsController.CompleteAsync]
  valida idTarea, selección, Idempotency-Key,
  claims IdUsuarioWorkflow y emp
        |
        v
[CompleteWorkflowTaskService.CompleteAsync]
        |
        v
{¿transición y reglas válidas?} -- No --> [error HTTP existente; sin correo]
        |
       Sí
        v
[IWorkflowTransitionUnitOfWork.ExecuteAsync]
  cierra estado + crea estado nuevo/final + auditoría + resultado canónico
        |
        v
{¿commit exitoso?} -- No --> [rollback; sin correo]
        |
       Sí
        v
{¿correo habilitado?} -- No --> [HTTP 200; NotRequested]
        |
       Sí
        v
[WorkflowTaskNotificationDispatcher.DispatchAsync]
        |
        +--> [ContextRepository.ResolveAsync]
        +--> {Individual?} --> [ResolveIndividualAsync]
        |          \-- No --> [ResolveGroupAsync]
        +--> [MessageComposer.Compose]
        +--> [RequestFactory.Create]
        |
        v
[IServiceDespachoCorreo.SolicitarEnvioAsync]
  valida + resuelve remitente por empresa + persiste outbox + publica
        |
        v
{¿aceptación durable?}
  Sí --> [HTTP 200 + IDs de correo]
  No --> [HTTP 200 + alarma sanitizada; sin rollback]
```

La aplicación no espera que el worker entregue el mensaje. `FromEmail`, proveedor y tipo se envían nulos para que el servicio de correo aplique el catálogo empresarial. La fábrica fija `NOTIFICACION_TAREA_WORKFLOW`, `workflow_tarea` y claves derivadas de tarea/estado.

## Finalización

La búsqueda de la actividad final existente no se sustituyó. `Final` crea el estado final con `IWorkflowStateRepository.CreateStateAsync`; no construye una tarea sucesora. La notificación referencia `workflow_tarea:{TaskId}:estado:{CreatedStateId}`.
