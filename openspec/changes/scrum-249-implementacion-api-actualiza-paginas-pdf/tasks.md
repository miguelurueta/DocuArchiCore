## 1. OpenSpec Refinement

- [x] 1.1 Review Jira scope and current replacement/upload architecture.
- [x] 1.2 Refine `design.md` with endpoint, reuse boundaries, PDF processing decision points and repo impact.
- [x] 1.3 Refine `specs/jira-scrum-249/spec.md` with testable requirements and scenarios.
- [x] 1.4 Refine `tasks.md` into implementation-ready work packages.
- [x] 1.5 Validate OpenSpec change with `openspec.cmd validate scrum-249-implementacion-api-actualiza-paginas-pdf`.

## 2. Repo Impact and Branch Coordination

- [x] 2.1 Update `sync.md` before publish so repos with real code diffs are `implementation_required`.
- [x] 2.2 Run or prepare `opsxj:new SCRUM-249` only in satellite repos that receive implementation diffs.
- [x] 2.3 Keep repos with no code changes as `traceability_only` or `no_code_change`.

## 3. DTO Contracts

- [x] 3.1 Add `ReemplazarPaginasPdfAnotadasRequest` in `MiApp.DTOs/DTOs/GestorDocumental/Documentos/ReemplazoPdf`.
- [x] 3.2 Add `PaginaPdfAnotadaTemporalDto` in the same DTO namespace.
- [x] 3.3 Add `ReemplazarPaginasPdfAnotadasResponse` in the same DTO namespace.
- [x] 3.4 Preserve existing `ReemplazarDocumentoPdfRequest/Response` contracts.
- [x] 3.5 Add per-page `RutaTemporalId` to support multi-page replacement with current one-file-per-route upload sessions.
- [x] 3.6 Add optional `OriginalPdfPassword` to annotated-pages request as a transient field for encrypted original PDFs.
- [x] 3.7 Add optional source-version validation fields to annotated-pages request: request-level original PDF hash/version and per-page source page width, height, rotation and/or page fingerprint.

## 4. Controller

- [x] 4.1 Add `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas` in `ReemplazoPdfController`.
- [x] 4.2 Reuse existing `defaulalias`, `usuarioId`, `usuario` and `ipTrans` resolution patterns.
- [x] 4.3 Return `AppResponses<ReemplazarPaginasPdfAnotadasResponse?>`.
- [x] 4.4 Add controlled validation and unexpected-error responses consistent with the existing controller.

## 5. Service and Safe Replacement Refactor

- [x] 5.1 Extend `IReemplazoPdfService` with annotated-pages replacement, or add a narrow internal collaborator without changing the controller dependency unnecessarily.
- [x] 5.2 Extract the shared final replacement core from `ReemplazoPdfService` for backup, hash, file copy, final hash verification and `logdocuarchi`.
- [x] 5.3 Keep the whole-document replacement endpoint behavior compatible after the refactor.
- [x] 5.4 Validate request fields, audit fields, document location, signature status and current physical PDF.
- [x] 5.5 Reuse `IStorageLargeUploadService` and `IStorageUploadPathResolver` for completed temporary page PDFs.
- [x] 5.6 Validate temp-root containment, `.pdf` extension, optional SHA-256 hash and one-page PDF constraint.
- [x] 5.7 Add per-document logical locking by `{NombreGabinete}:{IdDocumento}`.
- [x] 5.8 Log hybrid-transaction failures with `requestId`, especially audit failure after physical replacement.
- [x] 5.9 Group temporary page files by per-page `RutaTemporalId`, preserving request-level fallback only for compatibility.
- [x] 5.10 Validate source PDF/page fingerprint before replacement to reject annotated pages generated from a stale frontend render.
- [x] 5.11 Make backup version paths collision-resistant for same-document concurrent/back-to-back replacements, e.g. include milliseconds, requestId or a unique suffix instead of second-level timestamp only.
- [x] 5.12 Clean consumed temporary upload sessions and prepared PDFs after successful replacement, and run TTL cleanup for abandoned upload sessions without deleting `replacement-versions` backups.

## 6. PDF Page Replacement

- [x] 6.1 Confirm the current whole-document replacement API performs complete-file replacement and does not process PDF pages internally.
- [x] 6.2 Add or reuse the approved iText/iText7 package reference in the service project that implements PDF page replacement.
- [x] 6.3 Add `IPdfPageReplacementService` and implementation under `MiApp.Services/Service/GestorDocumental/Documentos/PdfTools`.
- [x] 6.4 Implement page count, single-page validation and full prepared PDF generation using iText/iText7 APIs.
- [x] 6.5 Ensure output preserves original page count and replaces only requested page positions.
- [x] 6.6 Ensure implementation does not use QuestPDF for page import/copy, rasterize pages, or manipulate PDF bytes with strings/regex.
- [x] 6.7 Document the iText/iText7 package/version and usage decision in `SCRUM-249-Procesamiento-PDF.md`.
- [x] 6.8 Use `OriginalPdfPassword` with iText `ReaderProperties.SetPassword` when opening encrypted original PDFs.
- [x] 6.9 Preserve the original page size and orientation for replaced pages by fitting the annotated one-page PDF into the source page box.
- [x] 6.10 Re-encrypt the prepared/final PDF with iText `WriterProperties.SetStandardEncryption` when `OriginalPdfPassword` is supplied.

## 7. Audit and Observability

- [x] 7.1 Default `DescOp` to `AGREGA GRAFO PDF` for annotated-pages replacement when omitted.
- [x] 7.2 Populate `logdocuarchi.CAMPOS` JSON with replaced pages, temporary PDF ids, prepared PDF path, backup path, hashes, sizes, mode and total page counts.
- [x] 7.3 Include `requestId`, cabinet, document id, user, page metadata, hashes, sizes, duration and phase in safe logs.
- [x] 7.4 Avoid logging PDF bytes, PDF content, authorization data or untrusted physical paths from request payloads.
- [x] 7.5 Evaluate and implement a user-friendly interpretation layer for `logdocuarchi.CAMPOS`: keep the technical JSON as source of truth, add a human-readable summary in JSON or expose a derived XML/view for support users without replacing the persisted audit structure.
- [x] 7.6 Ensure `OriginalPdfPassword` is never logged, persisted, returned, or written to `logdocuarchi.CAMPOS`; audit only derived booleans such as `passwordOriginalSuministrado` and `pdfFinalReencriptado`.
- [x] 7.7 Audit source fingerprint validation results with safe derived fields only, such as `sourceDocumentHashValidated` and page geometry matched, without storing rendered page images.

## 8. Dependency Injection

- [x] 8.1 Register new services in `DocuArchi.Api/Program.cs` below `// Services (L)`.
- [x] 8.2 Register new repositories only if a new repository boundary is truly required, below `// Repositories (R)`.
- [x] 8.3 Keep interfaces in the same file as implementation when following current project pattern.

## 9. Tests

- [x] 9.1 Add controller unit tests for success, missing `defaulalias`, invalid user context and service failure.
- [x] 9.2 Add service unit tests for all validation branches, signed-document block, temporary validation, backup-before-replace and audit insertion.
- [x] 9.3 Add PDF page replacement tests for one page, multiple pages, unchanged pages, out-of-range page, corrupt PDF, multipage temporary PDF, portrait and landscape pages.
- [x] 9.4 Add regression tests proving whole-document replacement still works.
- [x] 9.5 Add integration or skipped-with-reason tests for temporary upload plus annotated-pages endpoint.
- [x] 9.6 Add real API E2E tests/evidence using `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Tools/e2e-agent/`.
- [x] 9.7 Cover E2E success flow: upload/init, chunk upload, complete, call `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`, assert `AppResponses` success and response metadata.
- [x] 9.8 Cover E2E validation failures when fixtures allow it: duplicate pages, non-PDF content type, page out of range and signed document.
- [x] 9.9 Save E2E evidence output under the SCRUM-249 documentation or test evidence path, including target URL, request ids and assertions executed.
- [x] 9.10 If E2E cannot run, create explicit skipped/blocked evidence with missing API URL, credentials, storage fixture, DB fixture or document fixture.
- [x] 9.11 Add security/QT tests for traversal, non-PDF extension, duplicate pages, image content type and absence of SQL bypass.
- [x] 9.12 Run focused tests and then `dotnet test` when feasible.
- [x] 9.13 Add real E2E evidence for password-protected original PDF behavior: `Contabil / 16171`, page 1, expecting validation failure before final replacement.
- [x] 9.14 Add focused PDF service test proving encrypted original PDFs fail without password and pass with valid `OriginalPdfPassword`.
- [x] 9.15 Add real E2E success evidence for password-protected original PDF using transient `OriginalPdfPassword`: `Contabil / 16171`, page 1, with logdocuarchi verification.
- [x] 9.16 Add focused PDF service assertions proving the output remains encrypted with the supplied password and replaced pages keep the original page box.
- [x] 9.17 Add real E2E negative evidence for `Contabil / 16172`, page 1, proving password-protected originals return validation on `originalPdfPassword` when no password is supplied.
- [x] 9.18 Add real E2E success evidence for `Contabil / 16172`, page 1, using transient `OriginalPdfPassword` with logdocuarchi verification.
- [x] 9.20 Add repeated real E2E success evidence for `Contabil / 16172`, page 1, using transient `OriginalPdfPassword` with logdocuarchi verification.
- [x] 9.21 Add real E2E success evidence for `Contabil / 16173`, page 1, using transient `OriginalPdfPassword` with logdocuarchi verification.
- [x] 9.22 Add real concurrency E2E evidence for same-document and different-document replacement attempts, documenting backup path collision found in same-document parallel requests.
- [x] 9.23 Re-run real concurrency E2E after backup path correction, proving same-document back-to-back replacements no longer collide in `replacement-versions`.
- [x] 9.24 Add focused tests for consumed temporary deletion and TTL cleanup scope, proving expired `usr_*`/prepared files are removed while `replacement-versions` is preserved.
- [x] 9.25 Run real E2E cleanup verification proving a consumed `usr_*` session and `replacement-prepared` request directory are deleted after successful replacement while `replacement-versions` backup remains.
- [x] 9.19 Add unit/E2E coverage for stale frontend render detection: mismatched original PDF hash, mismatched page geometry, and accepted request when fingerprints match.

## 10. Documentation

- [x] 10.1 Create `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/SCRUM-249-Arquitectura.md`.
- [x] 10.2 Create `SCRUM-249-Contrato-API.md`.
- [x] 10.3 Create `SCRUM-249-Implementacion-Detallada.md`.
- [x] 10.4 Create `SCRUM-249-Procesamiento-PDF.md`.
- [x] 10.5 Create `SCRUM-249-Auditoria-LogDocuArchi.md`.
- [x] 10.6 Create `SCRUM-249-Pruebas.md`.
- [x] 10.7 Create `SCRUM-249-Observabilidad.md`.
- [x] 10.8 Create `SCRUM-249-Seguridad.md`.
- [x] 10.9 Create `SCRUM-249-Runbook.md`.
- [x] 10.10 Create `SCRUM-249-Metadata.md`.
- [x] 10.11 Create consolidated technical documentation in `SCRUM-249-Documentacion-Tecnica.md` and folder `README.md`.
- [x] 10.12 Create frontend integration technical documentation following SCRUM-202 structure.
- [x] 10.13 Create technical requirements document for SCRUM-249.
- [x] 10.14 Create separate Mermaid diagram files for sequence, classes, states and use cases.
- [x] 10.15 Expand detailed implementation document with end-to-end flow, routes, DTOs, services, repositories, models, parameters, validations and known upload limitation.
- [x] 10.16 Update technical/frontend documentation after replacing the upload limitation with per-page `RutaTemporalId` support.
- [x] 10.17 Align all SCRUM-249 technical documents and diagrams with per-page `RutaTemporalId` multi-page contract.
- [x] 10.18 Document the final decision for human-readable `logdocuarchi.CAMPOS` interpretation, including why JSON is preserved and how support/frontend users can view a normal-language or XML-derived representation.
- [x] 10.19 Document frontend/backend handling of encrypted original PDFs with transient `OriginalPdfPassword`.
- [x] 10.20 Document the correction for final PDF re-encryption and original page-size preservation.
- [x] 10.21 Document planned anti-desfase validation between frontend-rendered source page and backend physical PDF using document hash and page metadata/fingerprint.
- [x] 10.22 Document initial concurrency E2E result and backup path collision finding.
- [x] 10.23 Document implemented backup path correction and post-fix concurrency E2E evidence.
- [x] 10.24 Document temporary upload lifecycle cleanup: post-success deletion, periodic TTL cleanup, and backup retention boundary.
- [x] 10.25 Document real E2E cleanup evidence for consumed temporaries and backup retention.

## 11. Validation and Publish Readiness

- [x] 11.1 Run `openspec.cmd validate scrum-249-implementacion-api-actualiza-paginas-pdf`.
- [x] 11.2 Run focused tests for changed repos.
- [x] 11.3 Complete all implementation tasks or document explicit blocked items before `opsxj:orchestrate:publish`.
- [x] 11.4 Run `opsxj:orchestrate:publish -- SCRUM-249 -NonInteractive` only after OpenSpec review and tasks completion policy is satisfied.
