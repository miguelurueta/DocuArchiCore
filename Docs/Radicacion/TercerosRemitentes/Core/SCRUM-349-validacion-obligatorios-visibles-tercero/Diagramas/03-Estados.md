# Estados

```mermaid
stateDiagram-v2
    [*] --> MetadataCargada
    MetadataCargada --> CampoEvaluado
    CampoEvaluado --> NoExigible: Visible_Campo != 1
    CampoEvaluado --> NoExigible: Obligatorio_Campo != 1
    CampoEvaluado --> NoExigible: es primary key
    CampoEvaluado --> Exigible: Visible_Campo == 1 y Obligatorio_Campo == 1
    Exigible --> ErrorRequired: valor ausente
    Exigible --> Valido: valor presente
    NoExigible --> Valido
    Valido --> Persistible
    ErrorRequired --> [*]
    Persistible --> [*]
```
