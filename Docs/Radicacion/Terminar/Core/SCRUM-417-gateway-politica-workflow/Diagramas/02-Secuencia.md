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

## Destino gestionado ejecutable

```mermaid
sequenceDiagram
    actor U as Usuario
    participant P as Política Radicación
    participant R as Resolvedor gestionado
    participant DP as Data Protection
    participant C as POST terminar
    U->>P: GET política
    P->>R: resolver tarea, respuesta, aprobaciones y destino
    R-->>P: etiqueta + plan confiable + fingerprint
    P->>DP: proteger contexto con TTL
    DP-->>P: previewToken opaco
    P-->>U: policyVersion + tokenVersion + token + commandUri
    U->>C: confirmación explícita
    C->>DP: validar token
    C->>R: recalcular desde persistencia
    Note over C,R: Sin IDs de destino autoritativos desde HTTP
```
