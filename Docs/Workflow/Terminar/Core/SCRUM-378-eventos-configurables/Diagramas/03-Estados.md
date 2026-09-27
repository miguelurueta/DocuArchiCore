# Diagrama UML - Estados

## Convencion

- Estados con prefijo `WF` representan filas o decisiones de `estados_tarea_workflow`.
- Estados con prefijo `IDEM` representan `workflow_terminaciones_idempotencia`.
- Estados con prefijo `OUTBOX` representan `workflow_event_outbox`.
- Los estados son conceptuales; las clases/metodos que los producen se validan en `Referencias verificables`.

```plantuml
@startuml
state "Request recibido" as REQ
state "Contrato HTTP valido" as HTTP_OK
state "Preparacion Ready" as PREP_READY
state "Before permitido" as BEFORE_OK
state "Transaccion abierta" as TX
state "IDEM Reserved" as IDEM_RESERVED
state "WF estado activo bloqueado" as WF_LOCKED
state "WF estado cerrado\nFECHA_FIN != null" as WF_CLOSED
state "WF sucesor activo\nmisma id_Tarea" as WF_SUCCESSOR
state "OUTBOX Pending" as OUTBOX_PENDING
state "IDEM Completed" as IDEM_COMPLETED
state "Respuesta 200 completed" as OK

[*] --> REQ
REQ --> HTTP_OK : ruta/body/header/claim validos
REQ --> [*] : 400/403
HTTP_OK --> PREP_READY : ResolveAsync Ready
HTTP_OK --> [*] : 404/409/503
PREP_READY --> BEFORE_OK : catalogo Before valido y Allowed
PREP_READY --> [*] : 409/422/503
BEFORE_OK --> TX : ExecuteAsync(topology,...)
TX --> IDEM_RESERVED : ReserveAsync Proceed
TX --> [*] : Replay -> 200 replayed\nConflict -> 409
IDEM_RESERVED --> WF_LOCKED : LockActiveAsync Acquired
WF_LOCKED --> WF_CLOSED : CloseAsync Closed
WF_CLOSED --> WF_SUCCESSOR : CreateAsync successorStateId
WF_SUCCESSOR --> OUTBOX_PENDING : PersistAsync(intents)
OUTBOX_PENDING --> IDEM_COMPLETED : CompleteAsync(...)
IDEM_COMPLETED --> OK
OK --> [*]

state "OUTBOX Leased" as OUTBOX_LEASED
state "OUTBOX Succeeded" as OUTBOX_SUCCEEDED
state "OUTBOX RetryScheduled" as OUTBOX_RETRY
state "OUTBOX DeadLetter" as OUTBOX_DEAD

OUTBOX_PENDING --> OUTBOX_LEASED : ClaimNextAsync
OUTBOX_RETRY --> OUTBOX_LEASED : next_attempt_utc <= now
OUTBOX_LEASED --> OUTBOX_SUCCEEDED : MarkSucceededAsync
OUTBOX_LEASED --> OUTBOX_RETRY : MarkRetryAsync
OUTBOX_LEASED --> OUTBOX_DEAD : MarkDeadLetterAsync
@enduml
```

## Reglas de estado implementadas

| Estado / transicion | Regla real | Archivo que la respalda |
|---|---|---|
| Request invalido | `idTarea <= 0`, body nulo, seleccion no exclusiva o falta `Idempotency-Key` devuelve `InvalidRequest` | `DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs` |
| Claim invalido | `IdUsuarioWorkflow` faltante/no entero/no positivo devuelve `AccessDenied` | `DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs` |
| Preparacion no lista | Tarea no seleccionada/activa, usuario distinto, token distinto, conector no unico o politica incompleta salen antes de UoW. En SCRUM-378 el destino virtual de flujo tambien salia por no implementado; SCRUM-410 cambia esa decision. | `MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs` |
| Cierre WF | `DapperCrudWorkflowTaskTransitionStore.CloseAsync` actualiza `FECHA_FIN`, `Duracion_Seleccion_Fin`, `TOTAL_DURACION_ACTIVIDAD` filtrando por `id_Estado`, `id_Tarea`, `ESTADO_TAREA=0` y `FECHA_FIN IS NULL` | `MiApp.Repository/Repositorio/Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs` |
| Sucesor WF | `DapperCrudWorkflowSuccessorTaskStore.InsertActiveStateAsync` inserta en `estados_tarea_workflow` con el mismo `Inicio_Tareas_Workflow_id_Tarea`, actividad/destino resueltos y contexto de flujo | `MiApp.Repository/Repositorio/Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs` |
| Outbox default | `DisabledWorkflowOutboxRepository.PersistAsync` permite lista vacia y falla si hay intents no configurados | `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowEventRepositories.cs` |

## Referencias verificables

| Marcador | Repo | Clase o interfaz | Metodo | Parametros | Retorno |
|---|---|---|---|---|---|
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowIdempotencyRepository | ReserveAsync | MiApp.Models.Models.Workflow.Terminar.WorkflowIdempotencyKey;MiApp.Models.Models.Workflow.Terminar.WorkflowPayloadHash;MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowIdempotencyReservation> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowIdempotencyRepository | CompleteAsync | MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowIdempotencyReservation;MiApp.Models.Models.Workflow.Terminar.WorkflowPayloadHash;System.Int64;MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskResult;MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope;System.Threading.CancellationToken | System.Threading.Tasks.Task |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowTaskTransitionRepository | LockActiveAsync | System.Int64;System.Int64;MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTaskLockResult> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowTaskTransitionRepository | CloseAsync | MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTaskLockResult;MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTaskCloseResolution> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowSuccessorTaskRepository | CreateAsync | System.Int64;MiApp.Repository.Repositorio.Workflow.Terminar.TrustedWorkflowSuccessorInstruction;MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope;System.Threading.CancellationToken | System.Threading.Tasks.Task<System.Int64> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowOutboxRepository | ClaimNextAsync | System.String;System.TimeSpan;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.WorkflowOutboxClaim> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowOutboxRepository | MarkSucceededAsync | MiApp.Models.Models.Workflow.Terminar.WorkflowOutboxClaim;MiApp.Models.Models.Workflow.Terminar.WorkflowEventDispatchResult;System.Threading.CancellationToken | System.Threading.Tasks.Task |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowOutboxRepository | MarkRetryAsync | MiApp.Models.Models.Workflow.Terminar.WorkflowOutboxClaim;MiApp.Models.Models.Workflow.Terminar.WorkflowEventDispatchResult;System.DateTimeOffset;System.Threading.CancellationToken | System.Threading.Tasks.Task |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowOutboxRepository | MarkDeadLetterAsync | MiApp.Models.Models.Workflow.Terminar.WorkflowOutboxClaim;MiApp.Models.Models.Workflow.Terminar.WorkflowEventDispatchResult;System.Threading.CancellationToken | System.Threading.Tasks.Task |
