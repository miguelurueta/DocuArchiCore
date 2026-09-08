# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.Services` | `Service/DocumentProcessing/Office/Extraction/OfficeExtractionService.cs` | Service/use case | Orquesta extraccion Office interna y persistencia de resultado. | `OfficeExtractionRequest`, configuracion Office, repositorios Office. | `OfficeExtractionResult`, job `ready`/error. | Nuevo servicio interno. |
| `MiApp.Services` | `Service/DocumentProcessing/Office/Extraction/OfficeTextExtractor.cs` | Extractor | Extrae texto directo por extension sin ejecutar macros. | Ruta fisica, extension, `MaxChars`. | Texto normalizado, proveedor, conteos. | Nuevo componente interno. |
| `MiApp.Services` | `Service/DocumentProcessing/Office/Conversion/OfficeLegacyConverter.cs` | Adapter/converter | Adapta conversor LibreOffice historico y normaliza estados legacy. | `OfficeTextExtractionRequest`. | Ruta convertida o `converter_unavailable`. | Nuevo adapter. |
| `MiApp.Services` | `Service/DocumentProcessing/Office/Quality/OfficeTextQualityEvaluator.cs` | Evaluador | Bloquea `ready` si el texto no sirve para indexacion. | Texto extraido, extension, limites. | `OfficeTextQualityResult`. | Nuevo evaluador. |
| `MiApp.Services` | `Service/DocumentProcessing/Office/Artifacts/OfficeArtifactServices.cs` | Artifact/chunk services | Escribe `plain_text.txt`, registra artifact y chunks. | Texto, job id, alias DB, usuario. | `ra_office_artifact`, `ra_office_text_chunk`. | Nuevo almacenamiento Office. |
| `MiApp.Services` | `DocumentExtraction/Office/RespuestaHistoricalOfficeExtractionOptions.cs` | Options | Agrega opciones `ArtifactStorage` y `TextChunking`. | Appsettings/env. | Configuracion tipada. | Extension compatible. |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs` | DI | Registra servicios Office internos. | `IServiceCollection`, `IConfiguration`. | Servicios scoped. | Wiring modular. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/OfficeExtractionServicesTests.cs` | Tests | Cubre extraccion, calidad, persistencia y chunks. | Archivos controlados. | 15 pruebas focales pasan. | Prueba focal. |
| `DocuArchiCore` | `Docs/DocumentProcessing/Office/Core/SCRUM-311-servicio-interno-extraccion-formatos/` | Documentacion | Evidencia tecnica del SCRUM. | Codigo implementado y comandos. | Docs del cambio. | Documentacion obligatoria. |

## Detalle Por Pieza

Nombre: `OfficeExtractionService`
Repo: `MiApp.Services`
Ubicacion dentro del repo: `Service/DocumentProcessing/Office/Extraction/OfficeExtractionService.cs`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Extraction`
Clase/interfaz: `IOfficeExtractionService`, `OfficeExtractionService`
Funcion o metodo principal: `ExtractAsync`
Firma: `Task<OfficeExtractionResult> ExtractAsync(OfficeExtractionRequest request, CancellationToken cancellationToken = default)`
Responsabilidad: ejecutar el flujo interno completo de extraccion Office desde ruta segura.
Parametros: `request` contiene operacion, fuente estable, ruta, extension, usuario, alias DB y metadata; `cancellationToken` cancela operaciones asincronas.
Retorno: `OfficeExtractionResult` con estado, job, artifact, chunks, texto, metricas y errores.
Errores/excepciones: retorna codigos `OFFICE_FILE_NOT_FOUND`, `OFFICE_INVALID_SAFE_PATH`, `OFFICE_EXTRACTION_FAILED`, `OFFICE_TEXT_QUALITY_LOW` y errores de artifact/chunk.
Validaciones: campos obligatorios, ruta existente, extension, calidad textual y persistencia de artefactos.
Dependencias: configuration resolver, job repository, text extractor, quality evaluator, artifact store y chunk service.
Observabilidad: logs `office_extraction_completed` y `office_extraction_failed` sin contenido documental.
Alcance: servicio interno, no API publica.
Fuera de alcance: worker diferido y PDF/PDF-A.
Pruebas que lo cubren: `ExtractionService_GuardaPlainTextFisicoYChunksOffice`.

Nombre: `OfficeTextExtractor`
Repo: `MiApp.Services`
Ubicacion dentro del repo: `Service/DocumentProcessing/Office/Extraction/OfficeTextExtractor.cs`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Extraction`
Clase/interfaz: `IOfficeTextExtractor`, `OfficeTextExtractor`
Funcion o metodo principal: `ExtractAsync`
Firma: `Task<OfficeTextExtractionResult> ExtractAsync(OfficeTextExtractionRequest request, CancellationToken cancellationToken = default)`
Responsabilidad: extraer texto de Office moderno y texto plano con proveedores directos.
Parametros: ruta, extension, max chars, operation id, request id y stable source id.
Retorno: texto normalizado, provider, sheet/page count, truncamiento y estado.
Errores/excepciones: extension no soportada, documento corrupto, fallo de lectura o converter unavailable.
Validaciones: extension soportada y limite `MaxChars`.
Dependencias: `IOfficeLegacyConverter`.
Observabilidad: warning sanitizado cuando falla lectura.
Alcance: `.docx`, `.docm`, `.dotx`, `.dotm`, `.xlsx`, `.xlsm`, `.txt`, `.csv`, `.tsv`.
Fuera de alcance: OCR y ejecucion de macros.
Pruebas que lo cubren: pruebas docx, xlsx y texto plano en `OfficeExtractionServicesTests`.

Nombre: `OfficeArtifactStore` y `OfficeTextChunkService`
Repo: `MiApp.Services`
Ubicacion dentro del repo: `Service/DocumentProcessing/Office/Artifacts/OfficeArtifactServices.cs`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Artifacts`
Clase/interfaz: `IOfficeArtifactStore`, `IOfficeTextChunkService`
Funcion o metodo principal: `StoreAsync`, `ChunkAsync`
Firma: `Task<OfficeArtifactStoreResult> StoreAsync(...)`; `Task<OfficeTextChunkResult> ChunkAsync(...)`
Responsabilidad: homologar el patron OCR usando almacenamiento Office propio.
Parametros: job id, texto/contenido, artifact type, alias DB, usuario y contexto.
Retorno: descriptor de artifact y conteo de chunks.
Errores/excepciones: request invalido, artifact file not found, alias faltante, fallo de repository.
Validaciones: artifact type permitido, job id, operacion, fuente, alias DB.
Dependencias: `IOfficeArtifactRepository`, `IOfficeTextChunkRepository`, `RespuestaHistoricalOfficeExtractionOptions`.
Observabilidad: logs `office_artifact_created` y `office_text_chunks_created`.
Alcance: archivo fisico interno `plain_text.txt`, `ra_office_artifact`, `ra_office_text_chunk`.
Fuera de alcance: `ra_ocr_*` y archivos publicos.
Pruebas que lo cubren: `ExtractionService_GuardaPlainTextFisicoYChunksOffice`.

## SQL

No se agrega DDL nuevo en SCRUM-311. Se reutilizan las tablas `ra_office_job`, `ra_office_artifact` y `ra_office_text_chunk` creadas/documentadas en SCRUM-310.
