# SCRUM-311 - Servicio interno Office Extraction

SCRUM: SCRUM-311
Modulo: DocumentProcessing / Office
Objetivo: implementar `IOfficeExtractionService` como servicio interno para extraer texto desde una ruta fisica segura entregada por Document Processing.
Repos impactados: `MiApp.Services`, `DocuArchi.Api`, `DocuArchiCore`.
Rutas de codigo modificadas:

- `MiApp.Services/Service/DocumentProcessing/Office/Extraction/`
- `MiApp.Services/Service/DocumentProcessing/Office/Conversion/`
- `MiApp.Services/Service/DocumentProcessing/Office/Quality/`
- `MiApp.Services/Service/DocumentProcessing/Office/Artifacts/`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Office/RespuestaHistoricalOfficeExtractionOptions.cs`
- `DocuArchi.Api/Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs`
- `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/`

Contratos afectados: contratos internos `OfficeExtractionRequest`, `OfficeExtractionResult`, `OfficeTextExtractionRequest`, `OfficeTextExtractionResult`, `OfficeArtifactStoreRequest`, `OfficeArtifactStoreResult`, `OfficeTextChunkResult`, `OfficeTextQualityRequest` y `OfficeTextQualityResult`.
Funciones agregadas/modificadas: `IOfficeExtractionService.ExtractAsync`, `IOfficeTextExtractor.ExtractAsync`, `IOfficeLegacyConverter.ConvertToDocxAsync`, `IOfficeTextQualityEvaluator.Evaluate`, `IOfficeArtifactStore.StoreAsync`, `IOfficeTextChunkService.ChunkAsync`.
Servicios agregados/modificados: `OfficeExtractionService`, `OfficeTextExtractor`, `OfficeLegacyConverter`, `OfficeTextQualityEvaluator`, `OfficeArtifactStore`, `OfficeTextChunkService`.
Repositorios agregados/modificados: no se crean repositorios nuevos; se reutilizan `IOfficeJobRepository`, `IOfficeArtifactRepository` e `IOfficeTextChunkRepository`.
Modelos/DTOs afectados: no se crean modelos de persistencia ni DTOs publicos nuevos; se agregan modelos internos de servicio.
DI afectado: `AddDocumentProcessing` registra servicios Office internos con lifetime scoped.
Flujo funcional: resolver configuracion, crear job Office, iniciar procesamiento, extraer texto, evaluar calidad, escribir `plain_text.txt`, registrar artefacto, crear chunks y finalizar job.
Validaciones: ruta fisica existente, extension informada, alias DB, operacion/fuente, calidad textual, artifact/chunk persistidos.
Pruebas ejecutadas: build completo y pruebas focales documentadas en `05-Pruebas.md`.
Pruebas no ejecutadas y motivo: E2E con base real y LibreOffice real no ejecutado; queda para integracion Document Processing/Office.
Riesgos residuales: conversion legacy real depende de LibreOffice instalado/configurado; PDF/PDF-A Office queda fuera de alcance.

## Alcance Implementado

- No se crea API publica Office.
- Se crea orquestador interno `OfficeExtractionService`.
- Se separan responsabilidades en `Extraction`, `Conversion`, `Quality` y `Artifacts`.
- Se soportan `.docx`, `.docm`, `.dotx`, `.dotm`, `.xlsx`, `.xlsm`, `.txt`, `.csv` y `.tsv`.
- `.doc`, `.rtf`, `.xls` y `.ppt` quedan con estado controlado `converter_unavailable` si LibreOffice no esta habilitado.
- El texto extraido se guarda como archivo fisico interno `plain_text.txt`.
- El resultado se registra en `ra_office_artifact` y se segmenta en `ra_office_text_chunk`.
- No se usa `ra_ocr_*` ni se invoca OCR cuando Office entrega texto valido.

## Fuera De Alcance

- API publica nueva.
- Recepcion de chunks de subida.
- Worker Office diferido.
- Conversion Office a PDF/PDF-A.
- Reorganizacion del extractor historico existente.
