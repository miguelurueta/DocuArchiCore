# Estados

```mermaid
stateDiagram-v2
    [*] --> ClaimValidation
    ClaimValidation --> Success: claim ok + default existe
    ClaimValidation --> ClaimRequired: claim ausente
    Success --> [*]
    ClaimRequired --> [*]
    ClaimValidation --> NotFound: default ausente
    NotFound --> [*]
    ClaimValidation --> Unexpected: excepcion
    Unexpected --> [*]
```

