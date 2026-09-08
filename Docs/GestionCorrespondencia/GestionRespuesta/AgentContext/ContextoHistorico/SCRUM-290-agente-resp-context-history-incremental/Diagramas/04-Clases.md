# Clases

```mermaid
classDiagram
    class IRespuestaHistoricalIncrementalService {
      +RunIncrementalBatchAsync(options)
      +RunReconciliationBatchAsync(options)
    }

    class RespuestaHistoricalIncrementalService
    class IRespuestaHistoricalIncrementalSourceRepository {
      +GetNewByIdBatchAsync(options)
      +GetUpdatedAtBatchAsync(options)
      +GetReconciliationWindowAsync(options)
    }

    class RespuestaHistoricalIncrementalOptions
    class RespuestaHistoricalReconciliationOptions
    class RespuestaHistoricalIncrementalSourceRow
    class RespuestaHistoricalIncrementalBatchResult

    IRespuestaHistoricalIncrementalService <|.. RespuestaHistoricalIncrementalService
    RespuestaHistoricalIncrementalService --> IRespuestaHistoricalIncrementalSourceRepository
    RespuestaHistoricalIncrementalService --> RespuestaHistoricalIncrementalOptions
    RespuestaHistoricalIncrementalService --> RespuestaHistoricalReconciliationOptions
    RespuestaHistoricalIncrementalService --> RespuestaHistoricalIncrementalBatchResult
    IRespuestaHistoricalIncrementalSourceRepository --> RespuestaHistoricalIncrementalSourceRow
```

## Dependencias Reutilizadas

| Dependencia | Uso |
|---|---|
| `IRespuestaHistoricalBackfillSourceRepository` | Reutiliza resolucion documental principal/anexos. |
| `IRespuestaHistoricalContextCheckpointRepository` | Lee y actualiza checkpoint. |
| `IRespuestaHistoricalContextIndexRepository` | Persiste contexto historico. |
| `IRespuestaHistoricalDocumentIndexRepository` | Consulta y persiste documentos por `stable_source_id`/hash. |
| `IRespuestaHistoricalContextEventRepository` | Registra eventos del proceso. |
| `IRespuestaHistoricalIndexOperationRepository` | Registra operacion de lote. |

