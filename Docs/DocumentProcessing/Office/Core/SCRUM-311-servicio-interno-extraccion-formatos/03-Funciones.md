# Funciones

## IOfficeExtractionService.ExtractAsync

Nombre: `ExtractAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Extraction/OfficeExtractionService.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Extraction`
Clase: `IOfficeExtractionService`, `OfficeExtractionService`
Firma: `Task<OfficeExtractionResult> ExtractAsync(OfficeExtractionRequest request, CancellationToken cancellationToken = default)`
Responsabilidad: orquestar la extraccion Office desde ruta fisica segura, persistiendo job, artifact y chunks Office.
Parametros: `OfficeExtractionRequest request` y `CancellationToken cancellationToken`.
Retorno: `OfficeExtractionResult` con `Success`, `OfficeJobId`, `PlainTextArtifactId`, `ChunkCount`, `Status`, `Provider`, `ExtractedText`, `TextLength`, conteos, banderas y errores.
Errores/excepciones: retorna error funcional para ruta invalida/inexistente, extension no soportada, calidad baja, artifact/chunk fallido y fallo tecnico.
Validaciones: `OperationId`, `StableSourceId`, `DefaultDbAlias`, `InputFilePath`, `FileExtension`, existencia del archivo y calidad textual.
Dependencias: `IOfficeConfigurationResolver`, `IOfficeJobRepository`, `IOfficeTextExtractor`, `IOfficeTextQualityEvaluator`, `IOfficeArtifactStore`, `IOfficeTextChunkService`.
Observabilidad: `office_extraction_completed`, `office_extraction_failed` con `requestId`, `usuarioId`, `operationId`, `stableSourceId`, extension, provider, `durationMs`, `errorCode` y `metaStatus`.
Pruebas que la cubren: `ExtractionService_GuardaPlainTextFisicoYChunksOffice`.
Notas de compatibilidad: no reemplaza ni mueve el extractor historico de Contexto Historico.

## IOfficeTextExtractor.ExtractAsync

Nombre: `ExtractAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Extraction/OfficeTextExtractor.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Extraction`
Clase: `IOfficeTextExtractor`, `OfficeTextExtractor`
Firma: `Task<OfficeTextExtractionResult> ExtractAsync(OfficeTextExtractionRequest request, CancellationToken cancellationToken = default)`
Responsabilidad: extraer texto nativo sin conversion legacy cuando la extension lo permite.
Parametros: ruta fisica, extension, `MaxChars`, operacion, fuente estable, request id y bandera legacy.
Retorno: `OfficeTextExtractionResult` con texto, provider, conteos, truncamiento, conversion y error.
Errores/excepciones: `OFFICE_UNSUPPORTED_EXTENSION`, `OFFICE_EXTRACTION_FAILED`, `OFFICE_LEGACY_CONVERTER_UNAVAILABLE`.
Validaciones: extension y limite de caracteres.
Dependencias: `IOfficeLegacyConverter`.
Observabilidad: warning sanitizado sin contenido documental completo.
Pruebas que la cubren: `TextExtractor_DocxExtraeTextoConProveedorDirecto`, `TextExtractor_XlsxExtraeTextoYCuentaHojas`, `TextExtractor_TextoPlanoExtraeConEncodingControlado`, `TextExtractor_DocLegacySinLibreOfficeQuedaConverterUnavailable`.
Notas de compatibilidad: no ejecuta macros y no invoca OCR.

## IOfficeLegacyConverter.ConvertToDocxAsync

Nombre: `ConvertToDocxAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Conversion/OfficeLegacyConverter.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Conversion`
Clase: `IOfficeLegacyConverter`, `OfficeLegacyConverter`
Firma: `Task<OfficeLegacyConversionResult> ConvertToDocxAsync(OfficeTextExtractionRequest request, CancellationToken cancellationToken = default)`
Responsabilidad: adaptar el conversor LibreOffice historico y traducir errores a codigos Office.
Parametros: `OfficeTextExtractionRequest request` y `CancellationToken`.
Retorno: `OfficeLegacyConversionResult` con ruta convertida o estado operativo.
Errores/excepciones: `OFFICE_LEGACY_CONVERTER_UNAVAILABLE` u `OFFICE_EXTRACTION_FAILED`.
Validaciones: perfil legacy habilitado y extension legacy controlada.
Dependencias: `IRespuestaHistoricalLegacyDocConverter`.
Observabilidad: delegada al conversor historico.
Pruebas que la cubren: `TextExtractor_DocLegacySinLibreOfficeQuedaConverterUnavailable`.
Notas de compatibilidad: mantiene intacto `RespuestaHistoricalLibreOfficeDocConverter`.

## IOfficeTextQualityEvaluator.Evaluate

Nombre: `Evaluate`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Quality/OfficeTextQualityEvaluator.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Quality`
Clase: `IOfficeTextQualityEvaluator`, `OfficeTextQualityEvaluator`
Firma: `OfficeTextQualityResult Evaluate(OfficeTextQualityRequest request)`
Responsabilidad: impedir `ready` cuando el texto es vacio, insuficiente o parece binario/corrupto.
Parametros: texto, extension, longitud minima y ratio maximo de caracteres invalidos.
Retorno: `OfficeTextQualityResult` con `IsValid`, longitud, ratio, bandera binaria y error.
Errores/excepciones: `OFFICE_TEXT_QUALITY_LOW`.
Validaciones: texto no vacio, longitud minima y caracteres de control.
Dependencias: ninguna externa.
Observabilidad: el resultado alimenta logs del orquestador.
Pruebas que la cubren: `QualityEvaluator_TextoVacioQuedaLowQuality`.
Notas de compatibilidad: no clasifica confianza OCR.

## IOfficeArtifactStore.StoreAsync

Nombre: `StoreAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Artifacts/OfficeArtifactServices.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Artifacts`
Clase: `IOfficeArtifactStore`, `OfficeArtifactStore`
Firma: `Task<OfficeArtifactStoreResult> StoreAsync(OfficeArtifactStoreRequest request, CancellationToken cancellationToken = default)`
Responsabilidad: escribir artefacto fisico interno y registrar `ra_office_artifact`.
Parametros: job id, operation id, stable source id, artifact type, contenido o source path, contexto, alias DB y usuario.
Retorno: `OfficeArtifactStoreResult` con descriptor de artifact.
Errores/excepciones: request requerido, job requerido, source requerido, tipo invalido, archivo inexistente, alias requerido o fallo de registro.
Validaciones: tipo de artifact permitido, ruta segura derivada del root configurado y alias DB.
Dependencias: `IOfficeArtifactRepository`, `RespuestaHistoricalOfficeExtractionOptions`.
Observabilidad: `office_artifact_created`.
Pruebas que la cubren: `ExtractionService_GuardaPlainTextFisicoYChunksOffice`.
Notas de compatibilidad: `plain_text` usa archivo canonico `plain_text.txt`.

## IOfficeTextChunkService.ChunkAsync

Nombre: `ChunkAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Artifacts/OfficeArtifactServices.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Artifacts`
Clase: `IOfficeTextChunkService`, `OfficeTextChunkService`
Firma: `Task<OfficeTextChunkResult> ChunkAsync(long officeJobId, long artifactId, string text, string defaultDbAlias, string usuario, CancellationToken cancellationToken = default)`
Responsabilidad: segmentar texto extraido y persistir `ra_office_text_chunk`.
Parametros: office job id, artifact id, texto, alias DB, usuario y token.
Retorno: `OfficeTextChunkResult` con conteo de chunks y caracteres cubiertos.
Errores/excepciones: request invalido o fallo de repository.
Validaciones: job id, artifact id, chunking habilitado.
Dependencias: `IOfficeTextChunkRepository`, `RespuestaHistoricalOfficeExtractionOptions`.
Observabilidad: `office_text_chunks_created`.
Pruebas que la cubren: `ExtractionService_GuardaPlainTextFisicoYChunksOffice`.
Notas de compatibilidad: usa tabla Office propia, no `ra_ocr_text_chunk`.
