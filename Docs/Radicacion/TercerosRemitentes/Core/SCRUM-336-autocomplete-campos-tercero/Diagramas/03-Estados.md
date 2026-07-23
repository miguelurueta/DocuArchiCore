# Estados

```mermaid
stateDiagram-v2
    [*] --> RequestRecibido
    RequestRecibido --> ClaimInvalido: falta defaulalias
    RequestRecibido --> Metadata: claim valido
    Metadata --> CampoInvalido: no pertenece
    Metadata --> NoAplica: sin autocomplete
    Metadata --> Consulta: campo valido
    Consulta --> Success: opciones o lista vacia
    Consulta --> ErrorRepositorio
    ClaimInvalido --> [*]
    CampoInvalido --> [*]
    NoAplica --> [*]
    ErrorRepositorio --> [*]
    Success --> [*]
```
