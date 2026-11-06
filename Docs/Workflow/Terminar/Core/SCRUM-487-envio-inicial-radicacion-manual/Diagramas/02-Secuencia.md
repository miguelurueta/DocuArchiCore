# SCRUM-487 — 02-Secuencia.md

Convención: code_ referencia un tipo real [code]; external_ identifica un actor fuera del código [external]; concept_ representa un estado o condición, con motivo explícito en el contrato [concept].

```mermaid
sequenceDiagram
actor external_actor as Actor autenticado [external]
participant code_controller as WorkflowTaskTerminationsController [code]
participant code_motor as CompleteWorkflowTaskService [code]
participant code_preparacion as WorkflowTerminationPreparationResolver [code]
participant code_contexto as WorkflowRadicacionManualContextRepository [code]
participant code_store as DapperCrudWorkflowRadicacionTransitionStore [code]
external_actor->>code_controller: CompleteAsync(idTarea: long, request: MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto, idempotencyKey: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto>>>
code_controller->>code_motor: CompleteAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult>
alt Intencion previamente confirmada
code_motor-->>code_controller: Resultado canonico sin preparar DA [concept]
else Intencion nueva
code_motor->>code_preparacion: ResolveAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation>
code_preparacion->>code_contexto: ConsultarVinculosBasicosRadicacionAsync(idTarea: long, aliasRadicacion: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Repository.Repositorio.Workflow.Terminar.ContextoRadicacionManual>>
alt Vinculo DA unico existente
code_preparacion->>code_contexto: ConsultarPrimerosEstadosWorkflowAsync(idTarea: long, aliasWorkflow: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<long>>
end
alt Origen inicial activo
code_preparacion->>code_contexto: ConsultarVinculosRadicacionAsync(idTarea: long, idUsuarioGestion: int, aliasRadicacion: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Repository.Repositorio.Workflow.Terminar.ContextoRadicacionManual>>
code_preparacion->>code_preparacion: Comparar vinculo y validar actor, permiso, plantilla, tipo y ruta [concept]
code_preparacion-->>code_motor: Plan DA solo si autorizacion y vinculo siguen validos [concept]
else Workflow puro o posterior valido
code_preparacion-->>code_motor: Plan sin UPDATE DA ni lectura ampliada [concept]
else Pendiente, ambiguo o contexto incompleto
code_preparacion-->>code_motor: Rechazo tipado antes de escrituras [concept]
end
alt Preparacion y requisitos aceptados
code_motor->>code_motor: Gate, reserva, bloqueo, cierre y creacion existentes [concept]
alt Plan inicial manual con DA
Note over code_motor,code_store: Una conexion y transaccion, Serializable MySQL solo en envio inicial manual
code_motor->>code_store: Repositorio DA delega la escritura preparada [concept]
code_store->>code_contexto: RevalidarContextoInicialAsync(topology: MiApp.Models.Models.Workflow.Terminar.WorkflowAtomicTopology, contexto: MiApp.Repository.Repositorio.Workflow.Terminar.ContextoConfiableEnvioInicialRadicacion, scope: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task
alt Snapshot o rango difieren
code_contexto-->>code_store: Concurrencia con causa DA y rollback [concept]
else Mismos hechos autorizados
code_store-->>code_motor: DA 0 a 2, exactamente una fila [concept]
end
else Plan ordinario sin DA
code_motor->>code_motor: Conservar transicion Workflow existente [concept]
end
code_motor-->>code_controller: Resultado tras commit conjunto o rechazo tras rollback [concept]
else Preparacion rechazada
code_motor-->>code_controller: Fallo tipado con diagnostico seguro [concept]
end
end
```

Trazabilidad contrastada: `DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs`, `MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs`, `MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs`, `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowRadicacionManualContextRepository.cs`, `MiApp.Repository/Repositorio/Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs`
