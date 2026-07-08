# Secuencia

```mermaid
sequenceDiagram
    autonumber
    participant Api as Endpoint contexto historico
    participant Admin as IRespuestaHistoricalDocumentExtractionAdminService
    participant Service as IRespuestaHistoricalDocumentExtractionService
    participant Repo as IRespuestaHistoricalDocumentIndexRepository
    participant Factory as RequestFactory
    participant Adapter as DocumentProcessingAdapter
    participant DocProc as IDocumentProcessingService
    participant Mapper as ResultMapper
    participant DB as MySQL

    Api->>Admin: RunAsync(context, options)
    Admin->>Service: ProcessDocumentAsync(document, options.UsuarioId)
    Service->>Repo: Obtener indice por respuesta/anexo
    Repo->>DB: SELECT ra_context_history_document_index
    DB-->>Repo: Document index
    Repo-->>Service: RespuestaHistoricalDocumentIndex
    Service->>Factory: FromDocumentIndex(index, options)
    Factory-->>Service: RespuestaHistoricalDocumentProcessingRequest
    Service->>Adapter: ProcessAsync(request, cancellationToken)
    Adapter->>DocProc: CreateJobAsync(contract)
    DocProc->>DB: INSERT ra_docproc_job / ra_docproc_event
    DB-->>DocProc: docproc_job_id
    DocProc-->>Adapter: accepted job
    Adapter->>DocProc: GetJobAsync(docproc_job_id)
    DocProc-->>Adapter: status DocProc
    Adapter->>Mapper: FromStatus(status)
    Mapper-->>Adapter: Resultado normalizado
    Adapter-->>Service: RespuestaHistoricalDocumentProcessingResult
    Service->>Repo: UpdateExtractionAsync(status, metadata_json)
    Repo->>DB: UPDATE ra_context_history_document_index
    Service-->>Admin: Resultado historico
    Admin-->>Api: AppResponses existente
```
