# Diagrama UML - Secuencia tecnica

## Convencion

- Participantes `<<external>>`: actores externos no resolubles contra codigo.
- Participantes `<<conceptual>>`: tabla, transaccion o concepto operativo; no se resuelven contra codigo.
- Participantes sin estereotipo externo/conceptual: clase o interfaz real, respaldada por la tabla de referencias.
- Las firmas en mensajes usan `Metodo(parametro: Tipo): Retorno` y deben coincidir con codigo compilado cuando aparecen en `Referencias verificables`.

```plantuml
@startuml
autonumber

actor "Cliente HTTP" as Cliente <<external>>
participant "WorkflowTaskTerminationsController" as Controller
participant "IClaimValidationService" as Claims
participant "IMapper" as Mapper <<external>>
participant "ICompleteWorkflowTaskService" as Service
participant "IWorkflowTerminationPreparationResolver" as Prep
participant "ITransitionConnectorResolver" as ConnectorResolver
participant "ITransitionRuleValidator" as RuleValidator
participant "IWorkflowAtomicTopologyGate" as Topology
participant "IWorkflowEventCatalog" as Catalog
participant "IWorkflowBeforeTransitionPipeline" as BeforePipe
participant "IWorkflowTransitionUnitOfWork" as Uow
participant "IWorkflowIdempotencyRepository" as Idem
participant "IWorkflowTaskTransitionRepository" as TaskRepo
participant "IWorkflowSuccessorTaskRepository" as SuccessorRepo
participant "IWorkflowRadicacionTransitionRepository" as RadRepo
participant "IWorkflowTerminationAuditRepository" as AuditRepo
participant "IWorkflowOutboxIntentFactory" as OutboxFactory
participant "IWorkflowOutboxRepository" as OutboxRepo
database "estados_tarea_workflow" as Estados <<conceptual>>
database "workflow_terminaciones_idempotencia" as IdemTable <<conceptual>>
database "workflow_event_outbox" as OutboxTable <<conceptual>>

Cliente -> Controller : CompleteAsync(idTarea: long,\nrequest: CompleteWorkflowTaskRequestDto,\nidempotencyKey: string?,\ncancellationToken: CancellationToken)

alt idTarea <= 0 OR request null OR seleccion invalida
  Controller --> Cliente : 400 WORKFLOW_INVALID_REQUEST
else Idempotency-Key vacio
  Controller --> Cliente : 400 WORKFLOW_INVALID_REQUEST
else claim IdUsuarioWorkflow invalido
  Controller -> Claims : ValidateClaim<string>("IdUsuarioWorkflow")
  Controller --> Cliente : 403 WORKFLOW_TASK_ACCESS_DENIED
else request valido
  Controller -> Mapper : Map<CompleteWorkflowTaskCommand>(request, options)
  Controller -> Service : CompleteAsync(command: CompleteWorkflowTaskCommand,\ncancellationToken: CancellationToken)

  Service -> Prep : ResolveAsync(command, cancellationToken)
  alt preparacion AccessDenied / TaskNotFound / Deferred / ManagedDestinationUnavailable / PreparationUnavailable
    Service --> Controller : CompleteWorkflowTaskServiceResult.Failure(status)
    Controller --> Cliente : 403/404/409/503
  else Ready
    Service -> ConnectorResolver : ResolveAsync(context, cancellationToken)
    alt conector no unico o sin permiso
      Service --> Controller : ConnectorUnavailable
      Controller --> Cliente : 409 WORKFLOW_CONNECTOR_NOT_AVAILABLE
    else conector permitido
      Service -> RuleValidator : ValidateAsync(connector, requirements, cancellationToken)
      alt reglas no permiten
        Service --> Controller : RuleValidationFailed
        Controller --> Cliente : 422 WORKFLOW_RULE_VALIDATION_FAILED
      else reglas permiten
        Service -> Topology : ResolveAsync(request, cancellationToken)
        alt topologia no elegible
          Service --> Controller : AtomicityUnavailable
          Controller --> Cliente : 503 WORKFLOW_ATOMICITY_UNAVAILABLE
        else topologia elegible
          Service -> Catalog : ResolveAsync(beforeContext, BeforeTransition, Validation, cancellationToken)
          alt catalogo Before invalido
            Service --> Controller : RuleValidationFailed
            Controller --> Cliente : 422 WORKFLOW_RULE_VALIDATION_FAILED
          else catalogo Before valido
            Service -> BeforePipe : ValidateAsync(beforeContext, entries, cancellationToken)
            alt veto Before
              Service --> Controller : RuleValidationFailed
              Controller --> Cliente : 422 WORKFLOW_RULE_VALIDATION_FAILED
            else Allowed
              Service -> Uow : ExecuteAsync(topology, callback, cancellationToken)
              activate Uow
              Uow -> Idem : ReserveAsync(key, payloadHash, scope, cancellationToken)
              Idem -> IdemTable : INSERT/SELECT FOR UPDATE
              alt idempotencia conflicto
                Service --> Controller : IdempotencyConflict
                Controller --> Cliente : 409
              else replay completado
                Service --> Controller : Replayed + CompleteWorkflowTaskResult
                Controller --> Cliente : 200 meta.status=replayed
              else proceder
                Uow -> TaskRepo : LockActiveAsync(taskId, tokenVersion, scope, cancellationToken)
                TaskRepo -> Estados : SELECT activo FOR UPDATE
                alt sin activo, token viejo, usuario distinto o contexto no coincide
                  Service --> Controller : 403/404/409
                else lock adquirido
                  Uow -> TaskRepo : CloseAsync(lockedTask, scope, cancellationToken)
                  TaskRepo -> Estados : UPDATE FECHA_FIN, duraciones
                  Uow -> SuccessorRepo : CreateAsync(taskId, successor, scope, cancellationToken)
                  SuccessorRepo -> Estados : INSERT estado activo sucesor misma tarea
                  Uow -> RadRepo : UpdateIfRequiredAsync(topology, transition, scope, cancellationToken)
                  Uow -> AuditRepo : CreateAsync(audit, scope, cancellationToken)
                  Uow -> Catalog : ResolveAsync(afterContext, AfterTransition, Integration, cancellationToken)
                  Uow -> Catalog : ResolveAsync(afterContext, CompensableIntegration, Compensation, cancellationToken)
                  alt catalogo posterior invalido
                    Service --> Controller : EventConfigurationInvalid
                    Controller --> Cliente : 422 WORKFLOW_EVENT_CONFIGURATION_INVALID
                  else posterior valido
                    Uow -> OutboxFactory : CreatePosteriorIntents(afterContext, posteriorEvents, occurredAtUtc)
                    Uow -> OutboxRepo : PersistAsync(intents, scope, cancellationToken)
                    OutboxRepo -> OutboxTable : INSERT idempotente dentro transaccion
                    Uow -> Idem : CompleteAsync(reservation, payloadHash, closedStateId, result, scope, cancellationToken)
                    Idem -> IdemTable : UPDATE estado COMPLETED + resultado_canonico
                    deactivate Uow
                    Service --> Controller : Completed + CompleteWorkflowTaskResult
                    Controller --> Cliente : 200 meta.status=completed
                  end
                end
              end
            end
          end
        end
      end
    end
  end
end

@enduml
```

## Camino diagnostico implementado para destino virtual en flujo

```plantuml
@startuml
actor "Cliente HTTP" as Cliente <<external>>
participant "WorkflowTerminationPreparationResolver" as Prep
participant "IWorkflowActivityDestinationPolicyResolver" as Policy

Cliente -> Prep : ResolveAsync(command: CompleteWorkflowTaskCommand,\ncancellationToken: CancellationToken)
Prep -> Policy : ResolveAsync(destinationActivityId: int,\nworkflowAlias: string,\ncancellationToken: CancellationToken)
alt policy != Ordinary AND task.FlowId > 0
  Prep --> Cliente : ManagedDestinationUnavailable
else policy Ordinary OR task.FlowId == 0
  Prep --> Cliente : Ready o falla funcional posterior
end
@enduml
```

## Referencias verificables

| Marcador | Repo | Clase o interfaz | Metodo | Parametros | Retorno |
|---|---|---|---|---|---|
| CODE | DocuArchi.Api | DocuArchi.Api.Controllers.Workflow.Terminar.WorkflowTaskTerminationsController | CompleteAsync | System.Int64;MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto;System.String;System.Threading.CancellationToken | System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto>>> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.ICompleteWorkflowTaskService | CompleteAsync | MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.IWorkflowTerminationPreparationResolver | ResolveAsync | MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.ITransitionConnectorResolver | ResolveAsync | MiApp.Models.Models.Workflow.Terminar.TransitionResolutionContext;System.Threading.CancellationToken | System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.ResolvedTransitionConnector>> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.ITransitionRuleValidator | ValidateAsync | MiApp.Models.Models.Workflow.Terminar.ResolvedTransitionConnector;System.Collections.Generic.IReadOnlySet<System.String>;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.ConnectorRuleValidationResult> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowAtomicTopologyGate | ResolveAsync | MiApp.Repository.Repositorio.Workflow.Terminar.TrustedWorkflowTopologyRequest;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTopologyGateResult> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.IWorkflowEventCatalog | ResolveAsync | MiApp.Models.Models.Workflow.Terminar.WorkflowEventContext;MiApp.Models.Models.Workflow.Terminar.WorkflowEventPhase;MiApp.Models.Models.Workflow.Terminar.WorkflowEventCapability;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.WorkflowEventCatalogResolution> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.IWorkflowBeforeTransitionPipeline | ValidateAsync | MiApp.Models.Models.Workflow.Terminar.WorkflowEventContext;System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowEventCatalogEntry>;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.BeforeTransitionResult> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowIdempotencyRepository | ReserveAsync | MiApp.Models.Models.Workflow.Terminar.WorkflowIdempotencyKey;MiApp.Models.Models.Workflow.Terminar.WorkflowPayloadHash;MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowIdempotencyReservation> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowTaskTransitionRepository | LockActiveAsync | System.Int64;System.Int64;MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTaskLockResult> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowTaskTransitionRepository | CloseAsync | MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTaskLockResult;MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTaskCloseResolution> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowSuccessorTaskRepository | CreateAsync | System.Int64;MiApp.Repository.Repositorio.Workflow.Terminar.TrustedWorkflowSuccessorInstruction;MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope;System.Threading.CancellationToken | System.Threading.Tasks.Task<System.Int64> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowOutboxRepository | PersistAsync | System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowOutboxIntent>;MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope;System.Threading.CancellationToken | System.Threading.Tasks.Task |
