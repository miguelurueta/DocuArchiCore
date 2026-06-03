## Context

- Jira issue key: SCRUM-249
- Jira summary: IMPLEMENTACION-API-ACTUALIZA-PAGINAS-PDF
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-249
- Coordinator change: `openspec/changes/scrum-249-implementacion-api-actualiza-paginas-pdf/`

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- Current API controller: `DocuArchi.Api/Controllers/GestorDocumental/Documentos/ReemplazoPdfController.cs`
- Current service: `MiApp.Services/Service/GestorDocumental/Documentos/ReemplazoPdf/IReemplazoPdfService.cs`
- Current DTO namespace: `MiApp.DTOs/DTOs/GestorDocumental/Documentos/ReemplazoPdf`
- Current PDF tools namespace: `MiApp.Services/Service/GestorDocumental/Documentos/PdfTools`

## Problem Statement

The current replacement API accepts a completed temporary PDF and replaces the whole stored document. The frontend PDF viewer can produce annotated PDF pages, and sending a full annotated PDF is inefficient when only a few pages changed.

SCRUM-249 must add a backend API that receives completed temporary PDF files, each representing exactly one annotated page, then builds a full prepared PDF by replacing only the requested pages in the original PDF. The safe whole-document replacement flow must still perform final backup, hash validation, physical replacement and `logdocuarchi` audit.

This feature is page-level PDF replacement. It is not image replacement.

## Non-Goals

- Do not modify the existing `POST /api/gestor-documental/documentos/reemplazopdf` contract.
- Do not accept `image/png`, `image/jpeg`, base64, or frontend physical paths.
- Do not replace embedded images inside a PDF.
- Do not rasterize pages as the primary mechanism.
- Do not create a new temporary upload subsystem.
- Do not create a new audit table.
- Do not add SQL access that bypasses `DapperCrudEngine` and `QueryOptions`.

## Endpoint

Add an action to the existing controller route:

`POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`

The action should follow the existing controller pattern:

- validate `defaulalias`;
- resolve `usuarioId`, `usuario` and `ipTrans`;
- call `IReemplazoPdfService`;
- return `AppResponses<T>`;
- return controlled validation responses and controlled 500 responses.

## Request DTO

Add `ReemplazarPaginasPdfAnotadasRequest` and `PaginaPdfAnotadaTemporalDto` in `MiApp.DTOs/DTOs/GestorDocumental/Documentos/ReemplazoPdf`.

Required fields:

- `NombreGabinete`
- `IdDocumento`
- `Paginas`
- optional `OriginalPdfPassword`, only for opening an encrypted original PDF during this request.

Each item in `Paginas` must include:

- `PageNumber`, base 1;
- `RutaTemporalId`;
- `ArchivoTemporalId`;
- optional `ContentType`, only allowed value `application/pdf`;
- optional `HashSha256Esperado`.

Implemented anti-stale-render validation:

- request-level `SourceDocumentHashSha256`, representing the original PDF version rendered by the frontend before annotation;
- request-level `SourceDocumentVersion` remains an optional external version/ETag carrier for clients, but current backend validation uses `SourceDocumentHashSha256`;
- per-page `SourcePageWidth`, `SourcePageHeight`, `SourcePageRotation` and optionally `SourcePageFingerprintSha256`;
- backend validation compares supplied values with the current physical PDF before generating the prepared PDF;
- if the current backend PDF differs from the frontend-rendered source, return validation and require the frontend to reload/re-render the document.

This validation is intended to avoid desynchronization where the frontend annotates one version of a page while the backend replaces pages in a newer or different physical PDF. Pixel-by-pixel comparison is not the preferred default because render engines, DPI and antialiasing can create false mismatches.

`ReemplazarPaginasPdfAnotadasRequest.RutaTemporalId` may remain as a compatibility fallback for single-route clients, but the page item `RutaTemporalId` is the source of truth for real multi-page replacement because the current upload subsystem creates one `RutaTemporalId` per `init`.

The request may carry the same audit/context fields already used by whole-document replacement: `Motivo`, `DescOp`, `ModuloRegistro`, `Radicado`, `IdTareaWorkflow`, `IdRutaWorkflow`, `TipologiaDocumental`.

`OriginalPdfPassword` is transient. The backend MUST use it only in memory to open the stored original PDF with iText when the original PDF is encrypted. The value MUST NOT be logged, persisted, returned, or stored in `logdocuarchi.CAMPOS`.

## Response DTO

Add `ReemplazarPaginasPdfAnotadasResponse` in `MiApp.DTOs/DTOs/GestorDocumental/Documentos/ReemplazoPdf`.

Response data must include:

- `IdDocumento`
- `NombreGabinete`
- `PaginasReemplazadas`
- `RutaArchivoFinal`
- `RutaRespaldo`
- `TamanoAnteriorBytes`
- `TamanoNuevoBytes`
- `HashAnteriorSha256`
- `HashNuevoSha256`
- `RequestId`

The response must preserve the existing `AppResponses<T>` envelope.

## Service Design

Extend `IReemplazoPdfService` with a new method for annotated-page replacement, or introduce a narrow collaborator invoked by `ReemplazoPdfService` while keeping the public controller dependency unchanged.

The new service flow must:

1. Validate request and user context.
2. Validate audit fields, using the existing `AuditModuleCatalog` behavior.
3. Resolve the stored document through `IReemplazoPdfDocumentLocationRepository`.
4. Validate the document is not electronically signed through `IFirmaElectronicaDocumentoService`.
5. Resolve the current physical PDF through `IStorageRouteRepository`, `IStorageFolderLegacyPolicy` and `IStoragePathResolver`.
6. Validate completed temporary uploads through `IStorageLargeUploadService.EnsureCompletedAsync`, grouping page files by their own `RutaTemporalId`.
7. Resolve temporary paths through `IStorageUploadPathResolver.GetFinalFilePath`.
8. Validate each temporary file is a PDF, exists under the temp root, matches expected hash when provided, and contains exactly one page.
9. Build a prepared full PDF under the safe temp root.
10. Execute the shared safe replacement core.

## Required Refactor

`ReemplazoPdfService.ExecuteAsync` currently mixes validation, target resolution, backup creation, file copy, hash validation and audit insertion in one method. SCRUM-249 should extract the final replacement core so both whole-document replacement and page-level replacement use the same code path for:

- target backup path generation;
- backup creation;
- physical replacement;
- hash validation;
- `logdocuarchi` insertion;
- response metadata.

Accepted shape:

- internal command/result types inside the same service file, following local pattern; or
- a dedicated interface/class such as `IReemplazoPdfStorageExecutor`.

The endpoint for whole-document replacement must keep the same contract and behavior after the refactor.

## PDF Processing

Create a dedicated technical service in `MiApp.Services/Service/GestorDocumental/Documentos/PdfTools`, for example:

- `IPdfPageReplacementService`
- `PdfPageReplacementService`

Responsibilities:

- count pages in the original PDF;
- validate each annotated temporary PDF has exactly one page;
- create a new full PDF preserving original page order;
- replace only requested `PageNumber` values;
- preserve the original page box size/orientation for every replaced page by fitting the annotated page into the original page rectangle;
- preserve the total page count;
- avoid modifying the original PDF in-place.
- when `OriginalPdfPassword` is supplied, open the original PDF with iText `ReaderProperties.SetPassword` and write the prepared PDF with iText `WriterProperties.SetStandardEncryption`, using the supplied password only in memory.

The current whole-document replacement API does not manipulate PDF internals; it validates the temporary file extension and replaces the stored file as a complete PDF. SCRUM-249 must add real page-level PDF manipulation and MUST use iText/iText7 for that processing. `QuestPDF` is already present in `MiApp.Services`, but it is a PDF generation library and must not be used for importing/copying existing PDF pages in this feature.

During implementation, verify whether the iText package reference already exists in the target service project. If it does not exist, add the approved iText package reference in the same project that implements `PdfPageReplacementService` and document the exact package/version in `SCRUM-249-Procesamiento-PDF.md`.

## Validation Rules

Request validation:

- request is required;
- `NombreGabinete` is required;
- `IdDocumento > 0`;
- page item `RutaTemporalId` is required unless request-level `RutaTemporalId` is provided as a compatibility fallback;
- `Paginas` is required and non-empty;
- configurable maximum number of pages per request;
- `PageNumber > 0`;
- no duplicate `PageNumber`;
- `ArchivoTemporalId` is required;
- optional `ContentType` must be `application/pdf`;
- `IdTareaWorkflow` and `IdRutaWorkflow` cannot be negative.
- when source fingerprint fields are supplied, the current physical PDF hash and page metadata must match the values captured by the frontend before annotation; mismatches return validation before backup or physical replacement.

Document validation:

- document exists in the cabinet;
- current physical file exists;
- current physical file is `.pdf`;
- document is not electronically signed;
- every requested `PageNumber` is within the original page count.
- encrypted original PDFs are processed only when `OriginalPdfPassword` is supplied and valid; missing or invalid passwords return a controlled validation error on `originalPdfPassword`;
- when `OriginalPdfPassword` is supplied, the prepared/final PDF is re-encrypted with that password. The implementation preserves functional password protection, but does not guarantee byte-for-byte preservation of the original encryption dictionary, owner password, or exact permission flags.

Temporary file validation:

- upload is completed for every `ArchivoTemporalId`;
- every page validates against its own `RutaTemporalId`;
- resolved path exists;
- resolved path stays under temp root;
- extension is `.pdf`;
- optional expected SHA-256 hash matches;
- PDF contains exactly one page.

## Audit

Insert `logdocuarchi` using the existing repository. For this operation, `DescOp` should default to `AGREGA GRAFO PDF` when not provided.

`Campos` must be non-empty JSON and include at least:

- `idDocumento`
- `rutaTemporalId` per page
- `rutaTemporalIds`
- `paginasReemplazadas`
- `archivosTemporalesPdf`
- `rutaArchivoOriginal`
- `rutaPdfPreparado`
- `rutaRespaldo`
- `hashAnterior`
- `hashNuevo`
- `tamanoAnterior`
- `tamanoNuevo`
- `motivo`
- `modo = "REEMPLAZO_PAGINAS_PDF_ANOTADAS"`
- `totalPaginasOriginal`
- `cantidadPaginasReemplazadas`
- `passwordOriginalSuministrado` as a boolean only; never the password value.
- `pdfFinalReencriptado` as a boolean when a password was supplied and the prepared PDF was written encrypted.
- `sourceDocumentHashSuministrado`, `sourceDocumentHashValidated`, `sourcePageGeometryValidated` and `sourcePageFingerprintValidated` as safe derived booleans when anti-stale-render values are supplied.

## Hybrid Transaction Policy

DB and filesystem operations are not a single ACID transaction. The implementation must use this sequence:

1. validate request, document and temporaries;
2. generate prepared PDF;
3. create backup;
4. replace physical file;
5. verify final hash;
6. insert audit row.

If PDF generation fails, do not create backup, do not replace and do not insert success audit.

If physical replacement fails, keep any already-created backup, return a controlled error and do not insert success audit.

If audit insertion fails after physical replacement, do not silently report success. Log a critical inconsistency with `requestId` and return a controlled error.

Backup version paths must be collision-resistant for repeated requests against the same document. Use the existing `replacement-versions` root, but include millisecond timestamp and `requestId`:

`{tempRoot}/replacement-versions/{nombreGabinete}/{idDocumento}/{yyyyMMddHHmmssfff}/{requestId}/{archivoFinalOriginal}`

This policy applies to both whole-document replacement and annotated-page replacement so a same-document back-to-back operation cannot fail only because two requests attempted to copy the backup to the same second-level path.

## Temporary Lifecycle Cleanup

Temporary upload sessions are working files, not audit evidence. After a replacement succeeds and `logdocuarchi` has been inserted:

- whole-document replacement deletes the consumed completed `RutaTemporalId`/`ArchivoTemporalId`;
- annotated-pages replacement deletes every consumed completed page upload session;
- annotated-pages replacement deletes the prepared PDF directory `{tempRoot}/replacement-prepared/{nombreGabinete}/{idDocumento}/{requestId}`;
- cleanup failures are logged as warnings and do not convert the already completed replacement into an API failure.

Abandoned uploads still need a TTL fallback. Register a periodic hosted cleanup job that calls `IStorageUploadCleanupService.CleanupExpiredAsync`. That cleanup must only remove:

- expired upload session directories whose names start with `usr_`;
- expired prepared PDF request directories under `replacement-prepared`.

It must not remove `replacement-versions`, because those files are backups referenced by audit and support operations.

## Concurrency

Apply a logical per-document lock with key `{NombreGabinete}:{IdDocumento}` around the replacement phase. A process-local lock is acceptable if deployment is single-instance. If multiple app instances are possible, document the residual risk and the distributed-lock alternative in the runbook.

## Documentation

Create documentation under:

`Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/`

Minimum documents:

- `SCRUM-249-Arquitectura.md`
- `SCRUM-249-Contrato-API.md`
- `SCRUM-249-Implementacion-Detallada.md`
- `SCRUM-249-Procesamiento-PDF.md`
- `SCRUM-249-Auditoria-LogDocuArchi.md`
- `SCRUM-249-Pruebas.md`
- `SCRUM-249-Observabilidad.md`
- `SCRUM-249-Seguridad.md`
- `SCRUM-249-Runbook.md`
- `SCRUM-249-Metadata.md`

## Repo Impact

Implementation is expected in the satellite repos, not only in the coordinator OpenSpec repo:

- `DocuArchi.Api`: controller action and DI registration.
- `MiApp.DTOs`: request/response DTOs.
- `MiApp.Services`: service extension/refactor, PDF page replacement service, validation, tests.
- `MiApp.Repository`: no new repository expected unless implementation discovers a missing approved data access boundary.
- `MiApp.Models`: no new model expected unless a repository contract requires it.
- `DocuArchiCore`: OpenSpec coordination and documentation.

If implementation changes a satellite repo, `sync.md` must be updated from `traceability_only` to `implementation_required` before publishing.

## E2E Validation

The implementation must include real API E2E coverage using the existing agent:

`D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Tools/e2e-agent/`

Minimum E2E flows:

- initialize/upload/complete one-page annotated PDF temporaries;
- call `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`;
- verify `AppResponses` success shape and response metadata;
- verify the physical replacement result through API-observable evidence when available;
- verify backup and `logdocuarchi` evidence when the environment exposes DB/storage assertions;
- verify rejection of non-PDF content type, duplicate pages, page out of range and signed document when test fixtures support it.

If a full environment is unavailable, the E2E task must leave an explicit blocked/skipped evidence file with the missing prerequisite, target URL, auth requirement and command attempted.
