# Diagrama De Clases

```mermaid
classDiagram
  class RespuestaHistoricalContextIndexacionController {
    +ExtraerDocumentos(request)
    +Estado(query)
    +ReintentarFallidos(request)
  }

  class IRespuestaHistoricalDocumentExtractionAdminService {
    +RunAsync(request, alias, usuarioId, requestId)
  }

  class IRespuestaHistoricalDocumentExtractionService {
    +RunBatchAsync(stableSourceIds, options)
  }

  class IRespuestaHistoricalContextPersistenceRepository {
    +SearchByRangeAsync(...)
    +SearchByStableSourceIdsAsync(...)
    +CountFragmentsByDocumentContextIdsAsync(...)
    +DeleteFragmentsByDocumentContextIdAsync(...)
  }

  class RespuestaHistoricalDocumentExtractionRunRequestDto {
    +IdRespuestaRadicado
    +DesdeIdRespuestaRadicado
    +HastaIdRespuestaRadicado
    +StableSourceIds
    +Estados
    +MaxDocumentos
    +BatchSize
    +DryRun
    +Force
    +Reason
  }

  class RespuestaHistoricalDocumentExtractionRunResponseDto {
    +RequestId
    +OperationId
    +Processed
    +Ready
    +PendingOcr
    +Unsupported
    +Failed
    +Skipped
    +FragmentCount
    +Items
    +Warnings
  }

  class RespuestaHistoricalDocumentExtractionRunItemDto {
    +StableSourceId
    +IdRespuestaRadicado
    +IdDocumento
    +Gabinete
    +Extension
    +ExtractionStatus
    +ErrorCode
    +FragmentCount
  }

  RespuestaHistoricalContextIndexacionController --> IRespuestaHistoricalDocumentExtractionAdminService
  RespuestaHistoricalContextIndexacionController --> RespuestaHistoricalDocumentExtractionRunRequestDto
  RespuestaHistoricalContextIndexacionController --> RespuestaHistoricalDocumentExtractionRunResponseDto
  IRespuestaHistoricalDocumentExtractionAdminService --> IRespuestaHistoricalDocumentExtractionService
  IRespuestaHistoricalDocumentExtractionAdminService --> IRespuestaHistoricalContextPersistenceRepository
  IRespuestaHistoricalDocumentExtractionService --> IRespuestaHistoricalContextPersistenceRepository
  RespuestaHistoricalDocumentExtractionRunResponseDto --> RespuestaHistoricalDocumentExtractionRunItemDto
```

## Dependencias Principales

- Controller depende de servicios, no de repositorios.
- Admin service coordina seleccion y deduplicacion.
- Extractor ejecuta lectura, calidad textual, fragmentacion y persistencia.
- Repository encapsula acceso a `ra_context_history_*`.
