# Secuencia real de preview y confirmación

## Convención

- `[CODE]`: participante C# comprobado estructuralmente.
- `[EXTERNAL]`: actor o infraestructura externa.
- `[CONCEPT]`: frontera transaccional o decisión conceptual.

```mermaid
sequenceDiagram
  actor UI as [EXTERNAL] UsuarioAutenticado
  participant PC as [CODE] RadicationCompletionPolicyController
  participant PS as [CODE] RadicationCompletionPolicyService
  participant GW as [CODE] WorkflowTerminationPolicyGateway
  participant MR as [CODE] WorkflowManagedDestinationResolver
  participant PR as [CODE] WorkflowManagedDestinationRepository
  participant TS as [CODE] ManagedDestinationPreviewTokenService
  participant TC as [CODE] WorkflowTaskTerminationsController
  participant Prep as [CODE] WorkflowTerminationPreparationResolver
  participant CS as [CODE] CompleteWorkflowTaskService
  participant DB as [EXTERNAL] MySqlCompartido
  UI->>PC: GetPolicy(long idEstadoRadicado, CancellationToken)
  PC->>PS: GetAsync(long, int, string, string?, string, CancellationToken)
  PS->>GW: ResolveAsync(WorkflowTerminationPolicyRequest, CancellationToken)
  GW->>MR: ResolveAsync(WorkflowManagedDestinationRequest, CancellationToken)
  MR->>PR: ResolveRadicacionAsync(long, long, int, string, CancellationToken)
  MR->>PR: ResolveResponseAsync(long, string, string, CancellationToken)
  alt actor posee la respuesta
    MR->>PR: HasPendingApprovalAsync(long, string, CancellationToken)
  else actor radicador distinto
    MR-->>MR: omitir aprobación; conservar respuesta funcional
  end
  MR->>PR: ResolveDestinationAsync(int, int, string, string, CancellationToken)
  MR-->>GW: WorkflowManagedDestinationResolution
  GW->>TS: Issue(WorkflowManagedDestinationResolution)
  PC-->>UI: policy con tokenVersion long = StateId y previewToken opaco separado
  UI->>TC: CompleteAsync(long, request con el mismo tokenVersion, Idempotency-Key, CancellationToken)
  TC->>CS: CompleteAsync(CompleteWorkflowTaskCommand, CancellationToken)
  alt replay COMPLETED con mismo hash
    CS-->>TC: CompleteWorkflowTaskServiceResult Replayed
  else intención nueva
    CS->>Prep: ResolveAsync(CompleteWorkflowTaskCommand, CancellationToken)
    Prep->>DB: releer tarea activa y comparar StateId == tokenVersion
    Prep->>TS: Validate(string token)
    Prep->>MR: ResolveAsync(WorkflowManagedDestinationRequest, CancellationToken)
    Prep-->>CS: TrustedWorkflowTerminationPreparation
    CS->>DB: BEGIN; reserve; lock tarea; comparar otra vez StateId == tokenVersion
    alt versión vigente
      CS->>DB: close; insert successor; radicación 0 a 2; audit; complete
    else versión obsoleta o tarea cerrada
      DB-->>CS: rechazo tipado; ROLLBACK sin escritura
    end
    alt todas las cardinalidades son exactas
      DB-->>CS: COMMIT
      CS-->>TC: CompleteWorkflowTaskServiceResult Completed
    else conflicto o fila inesperada
      DB-->>CS: ROLLBACK
      CS-->>TC: fallo funcional sanitizado
    end
  end
  TC-->>UI: AppResponses<CompleteWorkflowTaskResponseDto>
```

Trazabilidad: controllers en `DocuArchi.Api/Controllers/*/Terminar`; Services en `MiApp.Services/Service/*/Terminar`; consultas y stores en `MiApp.Repository/Repositorio/Workflow/Terminar`.

<!-- CODE-REF: DocuArchi.Api.Controllers.Radicacion.Terminar.RadicationCompletionPolicyController.GetPolicy(long,CancellationToken) : Task<ActionResult<AppResponses<RadicationCompletionPolicyDto>>> -->
<!-- CODE-REF: MiApp.Services.Service.Radicacion.Terminar.RadicationCompletionPolicyService.GetAsync(long,int,string,string?,string,CancellationToken) : Task<AppResponses<RadicationCompletionPolicyDto>> -->
<!-- CODE-REF: MiApp.Services.Service.Radicacion.Terminar.WorkflowTerminationPolicyGateway.ResolveAsync(WorkflowTerminationPolicyRequest,CancellationToken) : Task<WorkflowTerminationPolicyResolution> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.WorkflowManagedDestinationResolver.ResolveAsync(WorkflowManagedDestinationRequest,CancellationToken) : Task<WorkflowManagedDestinationResolution> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowManagedDestinationRepository.ResolveRadicacionAsync(long,long,int,string,CancellationToken) : Task<WorkflowManagedRepositoryResult<WorkflowManagedRadicacionRow>> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowManagedDestinationRepository.ResolveResponseAsync(long,string,string,CancellationToken) : Task<WorkflowManagedRepositoryResult<WorkflowManagedResponseRow>> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowManagedDestinationRepository.HasPendingApprovalAsync(long,string,CancellationToken) : Task<bool> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowManagedDestinationRepository.ResolveDestinationAsync(int,int,string,string,CancellationToken) : Task<WorkflowManagedRepositoryResult<WorkflowManagedDestinationRow>> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.ManagedDestinationPreviewTokenService.Issue(WorkflowManagedDestinationResolution) : string -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.ManagedDestinationPreviewTokenService.Validate(string) : ManagedDestinationPreviewTokenValidation -->
<!-- CODE-REF: DocuArchi.Api.Controllers.Workflow.Terminar.WorkflowTaskTerminationsController.CompleteAsync(long,CompleteWorkflowTaskRequestDto,string?,CancellationToken) : Task<ActionResult<AppResponses<CompleteWorkflowTaskResponseDto>>> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.WorkflowTerminationPreparationResolver.ResolveAsync(CompleteWorkflowTaskCommand,CancellationToken) : Task<TrustedWorkflowTerminationPreparation> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskService.CompleteAsync(CompleteWorkflowTaskCommand,CancellationToken) : Task<CompleteWorkflowTaskServiceResult> -->
