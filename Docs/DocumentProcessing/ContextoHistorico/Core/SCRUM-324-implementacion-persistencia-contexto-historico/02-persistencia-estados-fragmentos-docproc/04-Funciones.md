# Funciones

## IRespuestaHistoricalDocumentProcessingPersistenceService.PersistAsync

- Repo: `MiApp.Services`
- Ruta: `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/Persistence/IRespuestaHistoricalDocumentProcessingPersistenceService.cs`
- Firma: `Task<RespuestaHistoricalDocumentProcessingPersistenceResult> PersistAsync(RespuestaHistoricalDocumentProcessingPersistenceRequest request, CancellationToken cancellationToken)`
- Responsabilidad: persistir el resultado de Document Processing en Contexto Historico.
- Parametros: request interno con `IdRespuestaRadicado`, `DocumentContextId`, `OperationId`, `StableSourceId`, `DocprocJobId`, estado, texto, usuario, requestId y alias.
- Retorno: resultado con `Success`, `DocumentContextId`, `ExtractionStatus`, `FragmentCount`, `ContextSummaryUpdated`, `ErrorCode`, `UserMessage`.
- Errores: campos requeridos, fallo de update, fallo de duplicado, fallo de insercion de fragmento, excepcion inesperada sanitizada.

## RespuestaHistoricalDocumentFragmentQualityGuard.Evaluate

- Repo: `MiApp.Services`
- Firma: `RespuestaHistoricalDocumentFragmentQualityResult Evaluate(string? text)`
- Responsabilidad: decidir si texto extraido puede fragmentarse.
- Rechazos: `CTX_HIST_DOC_TEXT_EMPTY`, `CTX_HIST_DOC_TEXT_TOO_SHORT`, `CTX_HIST_DOC_TEXT_BINARY`, `CTX_HIST_DOC_TEXT_CORRUPT_RATIO`, `CTX_HIST_DOC_TEXT_REPETITIVE_NOISE`.

## IRespuestaHistoricalDocumentIndexRepository.ExistsFragmentHashAsync

- Repo: `MiApp.Repository`
- Firma: `Task<AppResponses<bool>> ExistsFragmentHashAsync(string fragmentHash, string defaultDbAlias, string requestId)`
- Responsabilidad: validar idempotencia antes de insertar en `ra_context_history_document_fragment`.
- Acceso a datos: `DapperCrudEngine` + filtros.

## RespuestaHistoricalDocumentProcessingResultMapper.MapStatus

- Repo: `MiApp.Services`
- Responsabilidad: mapear estados Document Processing a estados historicos.
- Cambio SCRUM-324: `warning` y `low_quality` se mapean a `low_quality`.
