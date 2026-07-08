# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Models | `Models/GestionCorrespondencia/AgentContext/ContextoHistorico` | `RespuestaHistoricalDocumentExtractionStatuses` | Agrega `LowQuality` | Estado normalizado | Constante `low_quality` | Modelo interno |
| MiApp.Repository | `Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico` | `ExistsFragmentHashAsync` | Detectar duplicados por hash | `fragmentHash`, alias, requestId | `AppResponses<bool>` | Idempotencia |
| MiApp.Services | `DocumentExtraction/DocumentProcessing/Persistence` | `RespuestaHistoricalDocumentFragmentQualityGuard` | Rechazar texto corrupto | Texto extraido | Resultado de calidad | Calidad |
| MiApp.Services | `DocumentExtraction/DocumentProcessing/Persistence` | `RespuestaHistoricalDocumentProcessingPersistenceService` | Persistir estados, metadata, fragmentos y eventos | Request interno | Resultado de persistencia | Persistencia |
| MiApp.Services | `DocumentExtraction/DocumentProcessing/Mappers` | `RespuestaHistoricalDocumentProcessingResultMapper` | Mapear `warning/low_quality` a `low_quality` | Estado Document Processing | Estado historico | Compatibilidad |
| DocuArchi.Api | `Infrastructure/DependencyInjection` | `AddRespuestaHistoricalContext` | Registrar servicios internos | `IServiceCollection` | DI scoped | Composicion |

## Persistencia

El repository nuevo/modificado usa `DapperCrudEngine` mediante helper existente `QueryRecordsAsync` y filtros por `fragment_hash`. No se agrega SQL concatenado con valores de entrada.

## Observabilidad

Eventos agregados por el servicio:

- `ctx_hist_docproc_result_received`
- `ctx_hist_doc_quality_rejected`
- `ctx_hist_fragment_persisted`
- `ctx_hist_fragment_skipped`
- `ctx_hist_status_updated`

Los eventos incluyen identificadores operativos y no almacenan contenido documental completo en payload diagnostico.
