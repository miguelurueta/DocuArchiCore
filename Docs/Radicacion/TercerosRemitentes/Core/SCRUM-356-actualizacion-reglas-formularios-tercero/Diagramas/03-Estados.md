# Estados

```mermaid
stateDiagram-v2
    [*] --> RequestRecibido
    RequestRecibido --> MetadataCargada
    MetadataCargada --> CamposMapeados
    CamposMapeados --> Success
    RequestRecibido --> ErrorValidacion
    MetadataCargada --> ErrorRepository
    Success --> [*]
    ErrorValidacion --> [*]
    ErrorRepository --> [*]
```
