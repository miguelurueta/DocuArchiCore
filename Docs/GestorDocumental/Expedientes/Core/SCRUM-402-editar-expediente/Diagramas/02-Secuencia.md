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
    alt idResponsable positivo
        UC->>Repo: ResolveResponsibleAsync(idResponsable)
        Repo-->>UC: nombre + identificación únicos o null
    else idResponsable null
        UC->>UC: preservar responsable histórico
    end
    UC->>Repo: UpdateAsync(command)
    Repo->>DB: BEGIN + UPDATE condicional
    Repo->>DB: INSERT ra_log_expediente + COMMIT
    Repo-->>UC: ExpedienteEditResult
    UC-->>API: AppResponses<EditarExpedienteResponseDto>
    API-->>FE: 200/4xx/5xx
```

`ExpedienteEditResult` usa `CodigoUnico` cargado antes de escribir; el repositorio no realiza `GetForEditAsync` después de `COMMIT`.
