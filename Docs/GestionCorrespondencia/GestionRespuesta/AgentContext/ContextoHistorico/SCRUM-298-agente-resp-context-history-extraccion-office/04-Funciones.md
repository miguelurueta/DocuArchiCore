# Funciones

## IRespuestaHistoricalOfficeTextExtractor.ExtractAsync

- Repo: `MiApp.Services`
- Ruta: `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Office`
- Firma: `Task<RespuestaHistoricalOfficeTextExtractionResult> ExtractAsync(RespuestaHistoricalOfficeTextExtractionRequest request, CancellationToken cancellationToken = default)`
- Responsabilidad: extraer texto de `.docx`, `.xlsx` o `.doc`.
- Parametros: archivo, extension, `operationId`, `requestId`, `stableSourceId`, `documentContextId`, `idDocumento`, `maxChars`.
- Retorno: texto usable o error funcional con estado terminal sugerido.
- Errores: `CTX_HIST_DOC_OFFICE_DOCX_READER_FAILED`, `CTX_HIST_DOC_OFFICE_XLSX_READER_FAILED`, `CTX_HIST_DOC_LEGACY_DOC_CONVERTER_UNAVAILABLE`.

## IRespuestaHistoricalLegacyDocConverter.ConvertToDocxAsync

- Repo: `MiApp.Services`
- Firma: `Task<RespuestaHistoricalLegacyDocConversionResult> ConvertToDocxAsync(RespuestaHistoricalOfficeTextExtractionRequest request, CancellationToken cancellationToken = default)`
- Responsabilidad: convertir `.doc` legacy a `.docx` temporal con LibreOffice headless.
- Validaciones: feature habilitado, ejecutable existente, timeout, salida bajo artifact root.
- Retorno: path convertido interno o error sanitizado.

## RespuestaHistoricalDocumentExtractionService.ExtractTextAsync

- Repo: `MiApp.Services`
- Responsabilidad: escoger extractor TXT/PDF/Office y preservar estados terminales.
- Cambios: `.docx`, `.xlsx` y `.doc` ya no caen automaticamente en unsupported.
- Compatibilidad: conserva `AppResponses<RespuestaHistoricalDocumentExtractionBatchResult>`.

## AddRespuestaHistoricalContext

- Repo: `DocuArchi.Api`
- Responsabilidad: registrar `RespuestaHistoricalOfficeExtractionOptions`, `IRespuestaHistoricalOfficeTextExtractor` e `IRespuestaHistoricalLegacyDocConverter`.
