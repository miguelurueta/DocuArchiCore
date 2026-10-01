# Secuencia atómica de ejecución

```mermaid
sequenceDiagram
  actor EXT_USUARIO as EXT:Usuario Workflow
  participant SVC as CODE:CompleteWorkflowTaskService
  participant UOW as CONCEPT:IWorkflowTransitionUnitOfWork
  participant STATE as CODE:IWorkflowStateRepository
  participant OUTBOX as CODE:WorkflowOutboxIntentFactory
  participant DB as CONCEPT:Workflow DB
  EXT_USUARIO->>SVC: CompleteAsync(CompleteWorkflowTaskCommand, CancellationToken)
  SVC->>UOW: ExecuteAsync(topologia, operacion, CancellationToken)
  UOW->>DB: begin transaction
  SVC->>DB: reservar idempotencia y bloquear estado activo
  alt replay con mismo hash
    DB-->>SVC: resultado canonico
  else conflicto o tarea modificada
    DB-->>SVC: fallo tipado y rollback
  else ejecucion nueva
    SVC->>DB: cerrar estado por CAS
    SVC->>STATE: CreateStateAsync(Int64, TrustedWorkflowStateInstruction, Scope, CancellationToken)
    STATE->>DB: insertar estado bajo la misma tarea
    SVC->>DB: actualizar DA si aplica y crear auditoria
    SVC->>OUTBOX: CreatePosteriorIntents(contexto, eventos, instante)
    SVC->>DB: persistir intents y completar idempotencia
    UOW->>DB: commit
    SVC-->>EXT_USUARIO: Completed
  end
```

<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskService.CompleteAsync(MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowStateRepository.CreateStateAsync(System.Int64,MiApp.Repository.Repositorio.Workflow.Terminar.TrustedWorkflowStateInstruction,MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope,System.Threading.CancellationToken) : System.Threading.Tasks.Task<System.Int64> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.WorkflowOutboxIntentFactory.CreatePosteriorIntents(MiApp.Models.Models.Workflow.Terminar.WorkflowEventContext,System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowEventCatalogEntry>,System.DateTimeOffset) : System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowOutboxIntent> -->

Final usa fases `BeforeFinalization` y `AfterFinalization`; Normal usa `BeforeTransition` y `AfterTransition`. El dispatcher de outbox no forma parte de esta llamada HTTP. Con el registro DI actual, catálogo y outbox están deshabilitados: catálogo vacío e intents no vacíos rechazados.
