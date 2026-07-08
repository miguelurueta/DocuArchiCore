# Secuencia

```mermaid
sequenceDiagram
    participant CH as Contexto Historico
    participant PS as PersistenceService
    participant SM as StatusMapper
    participant QG as QualityGuard
    participant DR as DocumentIndexRepository
    participant ER as EventRepository

    CH->>PS: PersistAsync(request)
    PS->>SM: MapStatus(DocumentProcessingStatus)
    PS->>ER: ctx_hist_docproc_result_received
    alt status ready
        PS->>QG: Evaluate(ExtractedText)
        alt texto aceptado
            PS->>DR: UpdateExtractionAsync(ready)
            PS->>DR: ExistsFragmentHashAsync(fragment_hash)
            PS->>DR: InsertFragmentAsync(fragment)
            PS->>ER: ctx_hist_fragment_persisted
        else texto rechazado
            PS->>DR: UpdateExtractionAsync(low_quality)
            PS->>ER: ctx_hist_doc_quality_rejected
        end
    else status no listo
        PS->>DR: UpdateExtractionAsync(mapped_status)
        PS->>ER: ctx_hist_fragment_skipped
    end
    PS-->>CH: PersistenceResult
```
