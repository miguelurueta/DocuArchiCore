# Diagrama - Secuencia

```mermaid
sequenceDiagram
    participant Caller as API contexto
    participant Gov as GovernanceService
    participant Repo as ContextoHistoricoRepository
    participant Events as GobiernoEventos

    Caller->>Gov: Evaluar contexto historico
    Gov->>Repo: Consultar candidatos autorizados
    Repo-->>Gov: Candidatos + metadata
    Gov->>Gov: Calcular estado, scores y advertencias
    Gov->>Events: Registrar evento sanitizado
    Gov-->>Caller: Estado, scores, warnings y evidencia
```

