# Casos De Uso

```mermaid
flowchart LR
    U[Usuario autenticado] --> F[Frontend Radicacion]
    F --> A[Solicitar fecha limite]
    A --> B{Tiene fechaBase?}
    B -->|No| C[Radicacion nueva]
    B -->|Si| D[Cambio tipo tramite radicado existente]
    C --> API[TramiteController]
    D --> API
    API --> S[FechaLimiteRespuestaService]
    S --> R[AppResponses FechaLimiteRespuestaDto]
```

