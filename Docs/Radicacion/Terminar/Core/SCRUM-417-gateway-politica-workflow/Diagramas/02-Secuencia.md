# Secuencia

```mermaid
sequenceDiagram
    actor U as Usuario
    participant C as Controller existente
    participant P as RadicationCompletionPolicyService
    participant G as WorkflowTerminationPolicyGateway
    participant A as AuthorizationService
    participant T as TaskPreviewRepository
    participant R as RadicacionPreparationRepository
    U->>C: GET política(idEstadoRadicado)
    C->>P: GetPolicyAsync(contexto confiable)
    P->>G: ResolveAsync(request interno)
    G->>A: ResolveIdentityAsync
    G->>T: GetSelectedTaskAsync
    G->>R: GetByWorkflowTaskAsync
    G-->>P: tarea + URI autorizada
    P-->>C: AppResponses DTO
    C-->>U: 200 o error tipado
```
