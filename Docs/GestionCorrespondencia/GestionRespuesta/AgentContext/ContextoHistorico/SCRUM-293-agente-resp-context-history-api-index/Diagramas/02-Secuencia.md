# Secuencia

```mermaid
sequenceDiagram
    participant O as Operador tecnico
    participant C as IndexacionController
    participant S as IndexacionAdminService
    participant B as Backfill/IncrementalService
    participant R as Repositories
    participant DB as BD contexto historico

    O->>C: POST/GET indexacion/*
    C->>C: valida Authorize, permiso, defaulalias, usuarioid
    C->>S: request + contexto admin
    S->>S: valida limites y force/reason
    S->>B: ejecuta caso de uso batch si aplica
    B->>R: persiste/consulta operaciones, eventos, checkpoints
    R->>DB: DapperCrudEngine + QueryOptions
    DB-->>R: resultado
    R-->>B: AppResponses
    B-->>S: resultado batch
    S-->>C: AppResponses DTO operativo
    C-->>O: respuesta sanitizada
```
