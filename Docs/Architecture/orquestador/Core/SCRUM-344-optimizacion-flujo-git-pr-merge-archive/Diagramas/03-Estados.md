# Estados

```mermaid
stateDiagram-v2
    [*] --> NotStarted
    NotStarted --> Active: orchestrate:new
    Active --> InReview: PR creado
    InReview --> Published: publish
    Published --> Archived: archive
    Archived --> [*]
```
