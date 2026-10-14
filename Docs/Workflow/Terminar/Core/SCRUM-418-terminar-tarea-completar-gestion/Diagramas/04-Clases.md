# Clases y dependencias reales

## Convención

- `[CODE]`: tipo compilado comprobado por el contrato documental.
- `[EXTERNAL]`: dependencia fuera de los ensamblados revisados.
- `[CONCEPT]`: frontera sin clase propia.

```mermaid
classDiagram
  class RadicationCompletionPolicyController
  class RadicationCompletionPolicyService
  class WorkflowTerminationPolicyGateway
  class WorkflowManagedDestinationPolicyResolver
  class WorkflowManagedDestinationResolver
  class WorkflowManagedDestinationRepository
  class ManagedDestinationPreviewTokenService
  class WorkflowTaskTerminationsController
  class WorkflowTerminationPreparationResolver
  class CompleteWorkflowTaskService
  class WorkflowTaskTransitionRepository
  class WorkflowSuccessorTaskRepository
  class WorkflowRadicacionTransitionRepository
  class WorkflowTerminationAuditRepository
  RadicationCompletionPolicyController --> RadicationCompletionPolicyService
  RadicationCompletionPolicyService --> WorkflowTerminationPolicyGateway
  WorkflowTerminationPolicyGateway --> WorkflowManagedDestinationPolicyResolver
  WorkflowManagedDestinationPolicyResolver --> WorkflowManagedDestinationResolver
  WorkflowManagedDestinationPolicyResolver --> ManagedDestinationPreviewTokenService
  WorkflowManagedDestinationResolver --> WorkflowManagedDestinationRepository
  WorkflowTaskTerminationsController --> CompleteWorkflowTaskService
  CompleteWorkflowTaskService --> WorkflowTerminationPreparationResolver
  WorkflowTerminationPreparationResolver --> ManagedDestinationPreviewTokenService
  WorkflowTerminationPreparationResolver --> WorkflowManagedDestinationResolver
  CompleteWorkflowTaskService --> WorkflowTaskTransitionRepository
  CompleteWorkflowTaskService --> WorkflowSuccessorTaskRepository
  CompleteWorkflowTaskService --> WorkflowRadicacionTransitionRepository
  CompleteWorkflowTaskService --> WorkflowTerminationAuditRepository
```

Todos los nombres del diagrama son `[CODE]`. `[EXTERNAL] MySqlCompartido` y `[CONCEPT] TransaccionAtomica` se muestran en los diagramas de secuencia/uso, no como clases C#.

Trazabilidad: archivos homónimos bajo `DocuArchi.Api/Controllers`, `MiApp.Services/Service` y `MiApp.Repository/Repositorio`.

<!-- CODE-TYPE: MiApp.Services.Service.Radicacion.Terminar.WorkflowManagedDestinationPolicyResolver -->
<!-- CODE-TYPE: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTaskTransitionRepository -->
<!-- CODE-TYPE: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowSuccessorTaskRepository -->
<!-- CODE-TYPE: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowRadicacionTransitionRepository -->
<!-- CODE-TYPE: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTerminationAuditRepository -->
<!-- CODE-TYPE: MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto -->
<!-- CODE-TYPE: MiApp.DTOs.DTOs.Radicacion.Terminar.RadicationCompletionPolicyDto -->
<!-- CODE-TYPE: MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto -->
