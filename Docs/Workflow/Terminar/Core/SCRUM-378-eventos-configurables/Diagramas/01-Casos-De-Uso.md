# Diagrama UML - Casos de uso

## Convencion

- Actor externo: `actor ... <<external>>`; no se resuelve contra codigo.
- Elemento conceptual: `rectangle/usecase ... <<conceptual>>`; no se resuelve contra codigo.
- Elemento implementado: nombre de clase/interfaz real en la tabla de trazabilidad.
- Todo simbolo implementado en `Referencias verificables` debe existir en codigo y es validado por prueba automatica.

```plantuml
@startuml
left to right direction

actor "Cliente HTTP autenticado" as Cliente <<external>>
actor "Worker outbox" as Worker <<external>>

rectangle "DocuArchi.Api" as Api {
  usecase "Terminar tarea Workflow normal\nPOST /api/workflow/tareas/{idTarea}/terminaciones" as UC1
  usecase "Rechazar contrato HTTP invalido\n400" as UC2
  usecase "Rechazar usuario sin claim valido\n403" as UC3
}

rectangle "MiApp.Services" as Services {
  usecase "Preparar plan confiable de transicion" as UC4
  usecase "Validar conector y reglas" as UC5
  usecase "Ejecutar BeforeTransition solo lectura" as UC6
  usecase "Ejecutar mutacion atomica" as UC7
  usecase "Crear intents posteriores" as UC8
  usecase "Despachar outbox" as UC9
}

rectangle "MiApp.Repository" as Repo {
  usecase "Bloquear estado activo" as UC10
  usecase "Cerrar estado activo" as UC11
  usecase "Crear estado sucesor activo" as UC12
  usecase "Reservar/completar idempotencia" as UC13
  usecase "Persistir/claim outbox" as UC14
}

Cliente --> UC1
UC1 --> UC2 : idTarea <= 0\nbody nulo\nseleccion invalida\nIdempotency-Key faltante
UC1 --> UC3 : claim IdUsuarioWorkflow invalido
UC1 --> UC4
UC4 --> UC5
UC5 --> UC6
UC6 --> UC7 : Allowed
UC6 --> UC2 : Veto -> 422
UC7 --> UC10
UC7 --> UC13
UC7 --> UC11
UC7 --> UC12
UC7 --> UC8
UC8 --> UC14
Worker --> UC9
UC9 --> UC14

note right of UC4
  Si destino virtual USUARIORESPONSABLE o
  USUARIORESPONSABLERADICADOR y FlowId > 0:
  ManagedDestinationUnavailable -> HTTP 409.
end note

@enduml
```

## Casos de uso implementados

| Caso | Actor | Precondiciones | Flujo principal | Alternos y errores | Resultado |
|---|---|---|---|---|---|
| Terminar tarea Workflow normal | Cliente HTTP autenticado | JWT valido, claim `IdUsuarioWorkflow` entero positivo, `Idempotency-Key`, `tokenVersion`, seleccion manual por `idConector` | Controller valida contrato, compone `CompleteWorkflowTaskCommand`, service prepara plan, valida conector/reglas/eventos previos, abre UoW, reserva idempotencia, bloquea estado activo, cierra estado, crea sucesor, audita, persiste outbox y completa idempotencia | 400 contrato invalido; 403 claim/usuario no coincide; 404 tarea inactiva/token no actual; 409 conector/destino no disponible; 422 reglas o eventos vetan; 503 topologia/preparacion no elegible; 500 error inesperado sanitizado | `200 AppResponses<CompleteWorkflowTaskResponseDto>` con `meta.status=completed` |
| Repetir request idempotente completado | Cliente HTTP autenticado | Mismo `Idempotency-Key`, mismo hash de payload, resultado canonico completado | Service detecta replay al reservar o al consultar replay cuando la tarea ya no esta activa | Si el hash difiere: conflicto de idempotencia | `200 AppResponses<CompleteWorkflowTaskResponseDto>` con `meta.status=replayed` |
| Vetar BeforeTransition | Configuracion interna de eventos | Catalogo devuelve eventos aprobados `BeforeTransition` con capacidad `Validation` y handler registrado | Pipeline ejecuta handlers secuencialmente antes de abrir transaccion durable | Handler faltante, evento no aprobado, plugin o fase/capacidad invalida -> error funcional sanitizado | No se escribe WF/DA/idempotencia/outbox; HTTP 422 |
| Persistir evento posterior | Servicio de terminacion | Transicion atomica lista y catalogo posterior aprobado | Factory crea payload minimo y repository persiste intents dentro de la misma transaccion | Configuracion posterior invalida -> aborta la transaccion con estado `EventConfigurationInvalid` | Intents `AfterTransition`/`CompensableIntegration` quedan pendientes para dispatch |
| Despachar outbox | Worker outbox | Tabla outbox habilitada y mensaje `Pending` o `RetryScheduled` disponible | Repository reclama con lease, registry resuelve handler allowlist, handler ejecuta, repository marca resultado | Handler faltante o fase invalida -> `DeadLetter`; excepcion handler -> `RetryScheduled`; sin mensajes -> `null` | `WorkflowEventDispatchResult?` |
| Diagnostico destino virtual en flujo | Cliente HTTP autenticado | Tarea con `FlowId > 0` y destino `USUARIORESPONSABLE` o `USUARIORESPONSABLERADICADOR` | Resolver identifica politica virtual | Implementacion actual bloquea antes de UoW con `ManagedDestinationUnavailable` | HTTP 409, cero mutacion |

## Referencias verificables

| Marcador | Repo | Clase o interfaz | Metodo | Parametros | Retorno |
|---|---|---|---|---|---|
| CODE | DocuArchi.Api | DocuArchi.Api.Controllers.Workflow.Terminar.WorkflowTaskTerminationsController | CompleteAsync | System.Int64;MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto;System.String;System.Threading.CancellationToken | System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto>>> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.ICompleteWorkflowTaskService | CompleteAsync | MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.IWorkflowTerminationPreparationResolver | ResolveAsync | MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.IWorkflowBeforeTransitionPipeline | ValidateAsync | MiApp.Models.Models.Workflow.Terminar.WorkflowEventContext;System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowEventCatalogEntry>;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.BeforeTransitionResult> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.IWorkflowOutboxDispatcher | DispatchNextAsync | System.String;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.WorkflowEventDispatchResult> |
