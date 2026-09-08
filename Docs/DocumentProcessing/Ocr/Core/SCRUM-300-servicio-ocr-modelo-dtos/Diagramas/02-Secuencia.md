# Secuencia

```mermaid
sequenceDiagram
  participant DP as Document Processing
  participant R as IOcrConfigurationResolver
  participant Repo as IOcrConfigurationRepository
  participant DB as ra_ocr_*
  participant Job as IOcrJobRepository

  DP->>R: ResolveAsync(request)
  R->>Repo: GetActiveProfileAsync(alias, sourceKind, extension)
  Repo->>DB: SELECT perfiles activos
  R->>Repo: GetActiveEngineAsync(alias, engineConfigId)
  Repo->>DB: SELECT motor activo
  R-->>DP: snapshot efectivo
  DP->>R: CreatePreparedJobAsync(request)
  R->>Job: Insert ra_ocr_job selected_config_json
  Job-->>R: ocrJobId
```
