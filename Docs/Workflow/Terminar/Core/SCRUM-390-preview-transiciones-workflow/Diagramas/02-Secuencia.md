# Secuencia real

Convención: `[CODE]` es código resoluble; `[EXTERNAL]` es externo; `[CONCEPT]` es conceptual.

```mermaid
sequenceDiagram
actor U as EXTERNAL UsuarioWorkflow
participant M as CONCEPT AuthenticationMiddleware
participant C as CODE WorkflowTransitionPreviewController
participant S as CODE ConsultarTransicionesDisponiblesService
participant A as CODE WorkflowPreviewAuthorizationService
participant T as CODE WorkflowTaskPreviewRepository
participant R as CODE TransitionConnectorResolver
participant P as CODE WorkflowTaskTerminationsController
participant W as CODE WorkflowTerminationPreparationResolver
participant DB as EXTERNAL WorkflowDatabase
U->>M: GET /api/workflow/tareas/idTarea/transiciones
alt principal ausente o inválido
M-->>U: HTTP 401
else principal autenticado
M->>C: GetAsync(idTarea long, cancellationToken CancellationToken)
C->>S: ConsultarAsync(idTarea long, cancellationToken CancellationToken)
S->>A: ResolveAsync(cancellationToken CancellationToken)
alt identidad denegada o incompleta
S-->>C: WorkflowPreviewServiceResult error
else identidad autorizada
S->>T: FindSelectedActiveAsync(taskId long, workflowAlias string, cancellationToken CancellationToken)
alt no activa, ajena o ambigua
S-->>C: 404, 403 o 409
else tarea autorizada
S->>R: ResolveSelectionAsync(context, cancellationToken)
R->>T: Releer estado y comprobar datos dinámicos y actividad de flujo
R-->>S: Resultado canónico validado, deduplicado y ordenado
S-->>C: success con tokenVersion long = StateId activo
C-->>U: AppResponses WorkflowTransitionPreviewDto
U->>P: POST terminaciones con el mismo tokenVersion e idConector
P->>W: ResolveAsync command
W->>DB: releer tarea activa y comparar StateId == tokenVersion
alt versión vigente
DB-->>W: tarea autorizada y vigente
W->>R: ResolveSelectionAsync(context, cancellationToken)
R-->>W: Conectores vigentes; exigir ID elegido y requisitos actuales
else estado cambiado o tarea cerrada
DB-->>W: rechazo tipado sin escritura
end
end
end
end
```

<!-- CODE-REF: DocuArchi.Api.Controllers.Workflow.Terminar.WorkflowTransitionPreviewController.GetAsync(long,CancellationToken) : Task<ActionResult<AppResponses<WorkflowTransitionPreviewDto>>> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.ConsultarTransicionesDisponiblesService.ConsultarAsync(long,CancellationToken) : Task<WorkflowPreviewServiceResult> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.WorkflowPreviewAuthorizationService.ResolveAsync(CancellationToken) : Task<WorkflowPreviewAuthorizationResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTaskPreviewRepository.FindSelectedActiveAsync(long,string,CancellationToken) : Task<IReadOnlyList<WorkflowPreviewTaskRow>> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTaskPreviewRepository.ResolveConnectorSourceAsync(long,string,string,CancellationToken) : Task<IReadOnlyList<WorkflowPreviewSourceRow>> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowConnectorPreviewRepository.FindRouteAsync(int,int,int,string,CancellationToken) : Task<IReadOnlyList<WorkflowPreviewRouteConnectorRow>> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowConnectorPreviewRepository.FindFlowAsync(int,int,int,string,CancellationToken) : Task<IReadOnlyList<WorkflowPreviewFlowConnectorRow>> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.TransitionConnectorResolver.ResolveSelectionAsync(TransitionResolutionContext,CancellationToken) : Task<TransitionConnectorSelectionResult> -->
