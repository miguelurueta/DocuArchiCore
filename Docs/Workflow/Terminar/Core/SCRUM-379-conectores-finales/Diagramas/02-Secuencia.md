# Secuencia de preparación y clasificación

```mermaid
sequenceDiagram
  actor EXT_USUARIO as EXT:Usuario Workflow
  participant API as CODE:WorkflowTaskTerminationsController
  participant PREP as CODE:WorkflowTerminationPreparationResolver
  participant META as CODE:IWorkflowActivityMetadataRepository
  participant DB as CONCEPT:Workflow DB
  EXT_USUARIO->>API: POST /api/workflow/tareas/{idTarea}/terminaciones
  API->>PREP: ResolveAsync(CompleteWorkflowTaskCommand, CancellationToken)
  PREP->>DB: buscar estado seleccionado y conectores autorizados
  DB-->>PREP: tarea y conector efectivos
  PREP->>META: ResolveFinalByRouteAsync(Int32, String, CancellationToken)
  META->>DB: actividad_final igual a 1 con limite 2
  DB-->>META: Found Missing o Ambiguous
  alt final ausente o ambiguo
    PREP-->>API: FinalActivityMissing o FinalActivityAmbiguous
  else final unica
    PREP-->>API: TrustedWorkflowTerminationPreparation Normal o Final
  end
  API-->>EXT_USUARIO: resultado HTTP sanitizado
```

<!-- CODE-REF: DocuArchi.Api.Controllers.Workflow.Terminar.WorkflowTaskTerminationsController.CompleteAsync(System.Int64,MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto,System.String?,System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto>>> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.WorkflowTerminationPreparationResolver.ResolveAsync(MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowActivityMetadataRepository.ResolveFinalByRouteAsync(System.Int32,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowFinalActivityResolution> -->

La resolución de la actividad final ocurre antes de decidir Normal/Final; por tanto, ausencia o ambigüedad bloquean hoy ambos caminos. Trazabilidad: controller, resolver y repositorio de metadata enumerados en `diagram-contract.json`.

