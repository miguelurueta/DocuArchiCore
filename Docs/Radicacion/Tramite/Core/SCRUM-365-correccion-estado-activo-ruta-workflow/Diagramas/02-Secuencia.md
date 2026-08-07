# Secuencia

```mermaid
sequenceDiagram
    participant F as Frontend
    participant A as API
    participant S as Servicio Radicación
    participant R as Repo Radicación
    participant W as Repo Workflow
    F->>A: GET estado-activo
    A->>A: validar claims y requestId
    A->>S: usuario, alias GD, alias WF
    S->>R: estado activo (defaulalias)
    R-->>S: tarea y ruta configurada
    alt tarea positiva y alias WF válido
        S->>W: ID_TAREA (defaulaliaswf)
        W-->>S: ruta efectiva o null
    end
    S-->>A: AppResponses sanitizado
    A-->>F: 200/400/500
```
