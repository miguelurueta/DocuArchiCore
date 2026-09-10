# Secuencia

```mermaid
sequenceDiagram
  participant C as Consumidor
  participant A as API
  participant S as Servicio
  participant R as Repository
  C->>A: GET contexto
  A->>S: ResolveAsync
  S->>R: localizar por índice
  S->>R: validar ENLASE
  S-->>C: 200 contexto
  C->>A: POST listado
  A->>S: listar
  S->>R: revalidar + consultar ENLASE
  S-->>C: 200 documentos
```
