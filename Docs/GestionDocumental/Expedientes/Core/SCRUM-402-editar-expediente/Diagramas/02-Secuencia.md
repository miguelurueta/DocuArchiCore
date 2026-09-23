# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as Controller
    participant UC as EditarExpedienteUseCase
    participant Repo as ExpedienteWriteRepository
    participant DB as MySQL

    FE->>API: PUT /api/gestion-expedientes/{id}
    API->>UC: ExecuteAsync(id, request)
    UC->>Repo: GetForEditAsync(id)
    Repo->>DB: SELECT expediente_archivo
    UC->>UC: permisos, estado, propietario, auto-registro
    UC->>Repo: ResolveLookupAsync(...)
    UC->>Repo: UpdateAsync(command)
    Repo->>DB: UPDATE expediente_archivo
    Repo->>DB: INSERT ra_log_expediente
    Repo-->>UC: ExpedienteEditResult
    UC-->>API: AppResponses<EditarExpedienteResponseDto>
    API-->>FE: 200/4xx/5xx
```
