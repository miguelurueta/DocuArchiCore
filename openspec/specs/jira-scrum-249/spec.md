# jira-scrum-249 Specification

## Purpose
Define the backend contract, processing, audit, validation and evidence requirements for replacing selected PDF pages with annotated one-page PDF files in the document management flow.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-249.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-249

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Missing implementation constraints
- **WHEN** proposal, design, or tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, `AppResponses` response shape, try/catch handling and test requirements

### Requirement: Annotated PDF pages replacement endpoint
The backend MUST expose an authenticated endpoint to replace selected PDF pages with completed temporary one-page annotated PDF files.

#### Scenario: Replace annotated pages successfully
- **GIVEN** an authenticated user with valid `defaulalias`, user id and login claims
- **AND** an existing non-signed PDF document in the requested cabinet
- **AND** completed temporary PDF files where each file contains exactly one page
- **WHEN** the client posts to `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`
- **THEN** the response is `AppResponses<ReemplazarPaginasPdfAnotadasResponse?>` with `success = true`
- **AND** the response includes the replaced page numbers, final path, backup path, old/new hashes, old/new sizes and `requestId`

#### Scenario: Existing whole-document replacement contract remains unchanged
- **WHEN** existing clients call `POST /api/gestor-documental/documentos/reemplazopdf`
- **THEN** the request and response contracts remain compatible with current whole-document replacement behavior

### Requirement: Request validation for annotated pages
The endpoint MUST validate request shape and page metadata before resolving or replacing any physical file.

#### Scenario: Invalid required fields are rejected
- **WHEN** the request is null or omits `NombreGabinete` or `Paginas`
- **THEN** the endpoint returns a validation `AppResponses` error
- **AND** no backup, physical replacement, or success audit is performed

#### Scenario: Per-page temporary route enables multi-page replacement
- **WHEN** the request contains multiple page items
- **THEN** each page item carries its own `RutaTemporalId`
- **AND** the service validates every `ArchivoTemporalId` against the `RutaTemporalId` of that page
- **AND** request-level `RutaTemporalId` is only a compatibility fallback for clients that send one temporary route

#### Scenario: Invalid page metadata is rejected
- **WHEN** any page has `PageNumber <= 0`, duplicate `PageNumber`, missing `ArchivoTemporalId`, or non-PDF `ContentType`
- **THEN** the endpoint returns a validation `AppResponses` error
- **AND** no backup, physical replacement, or success audit is performed

#### Scenario: Workflow ids cannot be negative
- **WHEN** `IdTareaWorkflow` or `IdRutaWorkflow` is negative
- **THEN** the endpoint returns a validation `AppResponses` error

### Requirement: Source render fingerprint validation
The endpoint MUST support validation that the annotated one-page PDF was generated from the same original PDF/page version currently stored by the backend.

#### Scenario: Matching frontend source fingerprint is accepted
- **GIVEN** the frontend rendered a document version and captured its source document hash plus page width, height and rotation
- **AND** the current backend physical PDF still has the same hash and page metadata
- **WHEN** the frontend posts annotated pages with those source fingerprint values
- **THEN** the backend continues replacement validation normally

#### Scenario: Stale frontend render is rejected
- **GIVEN** the frontend rendered a document version and captured its source fingerprint values
- **AND** the current backend physical PDF hash or page metadata no longer matches those values
- **WHEN** the frontend posts annotated pages generated from the stale render
- **THEN** the endpoint returns a validation `AppResponses` error
- **AND** no prepared PDF, backup, physical replacement or success audit is performed

#### Scenario: Pixel comparison is not required by default
- **WHEN** source render validation is implemented
- **THEN** document hash and page metadata/fingerprint are the default validation mechanism
- **AND** backend pixel-by-pixel image comparison is treated as optional advanced validation, not as the baseline contract

### Requirement: Temporary uploads are reused and validated
The endpoint MUST reuse the existing temporary upload subsystem and MUST NOT accept frontend physical paths.

#### Scenario: Completed upload validation
- **WHEN** a replacement request references temporary page files
- **THEN** the service calls `IStorageLargeUploadService.EnsureCompletedAsync` for each requested `RutaTemporalId` and its `ArchivoTemporalId` values

#### Scenario: Temporary file validation
- **WHEN** a referenced temporary file is missing, outside temp root, not `.pdf`, hash-mismatched, corrupt, or contains more than one page
- **THEN** the endpoint returns a validation `AppResponses` error
- **AND** no backup, physical replacement, or success audit is performed

### Requirement: Temporary upload lifecycle cleanup
The backend MUST remove consumed temporary upload files after successful replacement and MUST periodically remove abandoned expired temporary upload sessions.

#### Scenario: Consumed temporaries are deleted after success
- **WHEN** whole-document replacement or annotated-pages replacement completes physical replacement and audit successfully
- **THEN** the service deletes the completed upload sessions consumed by the request
- **AND** annotated-pages replacement also deletes the prepared PDF directory for the request
- **AND** cleanup failures are logged as warnings without changing the already successful replacement response

#### Scenario: Expired abandoned temporaries are cleaned by TTL
- **WHEN** temporary upload sessions under `usr_*` or prepared PDF request directories exceed configured `StorageUpload:TtlMinutes`
- **THEN** a periodic cleanup job removes those expired temporary directories
- **AND** the cleanup job does not delete `replacement-versions`, signatures, PDF tool files, or other non-upload backup directories

### Requirement: PDF page composition
The backend MUST build a prepared full PDF by replacing only requested page positions with one-page annotated PDFs.

#### Scenario: Page replacement preserves document structure
- **GIVEN** an original PDF with `N` pages
- **AND** annotated one-page PDFs for selected valid page numbers
- **WHEN** the PDF page replacement service builds the prepared PDF
- **THEN** the output PDF has exactly `N` pages
- **AND** unrequested pages remain in their original positions
- **AND** requested pages are replaced by the matching annotated PDF pages

#### Scenario: Replaced pages preserve original page box
- **GIVEN** the original page to replace has a specific size and orientation
- **AND** the annotated one-page PDF has a different size or orientation
- **WHEN** the PDF page replacement service writes the prepared PDF
- **THEN** the output page keeps the original page size and orientation
- **AND** the annotated page content is fitted into that original page rectangle

#### Scenario: Page number outside original range is rejected
- **WHEN** any requested `PageNumber` is greater than the original PDF page count
- **THEN** the endpoint returns a validation `AppResponses` error
- **AND** no backup, physical replacement, or success audit is performed

#### Scenario: Images and raster input are not accepted
- **WHEN** the client sends or references `image/png`, `image/jpeg`, base64, or rasterized pages as the replacement input
- **THEN** the endpoint rejects the request
- **AND** the implementation does not replace embedded PDF images

#### Scenario: PDF manipulation uses iText
- **WHEN** the PDF page replacement service opens, counts, imports, copies, or writes PDF pages
- **THEN** it uses iText/iText7 APIs
- **AND** it does not use QuestPDF, string manipulation, regex, or manual byte editing for page replacement

#### Scenario: Encrypted original PDF can be processed with transient password
- **GIVEN** the stored original PDF is encrypted and the authenticated frontend has collected the password from the user
- **WHEN** the client sends `OriginalPdfPassword` in `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`
- **THEN** the PDF page replacement service uses that password only in memory to open the original PDF with iText
- **AND** the prepared/final PDF remains password-protected by writing it with iText encryption using the supplied password
- **AND** the password value is not logged, persisted, returned, or written to `logdocuarchi.CAMPOS`

#### Scenario: Missing or invalid original PDF password is rejected
- **GIVEN** the stored original PDF is encrypted
- **WHEN** the client omits `OriginalPdfPassword` or sends an invalid password
- **THEN** the endpoint returns a validation `AppResponses` error with `Field = originalPdfPassword`
- **AND** no final physical replacement success is reported

### Requirement: Safe replacement core is reused
The annotated-pages flow MUST reuse the same safe replacement core as whole-document PDF replacement for backup, hash verification, physical copy and audit insertion.

#### Scenario: Backup and hash verification are performed
- **WHEN** a prepared PDF is ready for final replacement
- **THEN** the service creates a backup under the existing `replacement-versions` policy
- **AND** computes previous and new SHA-256 hashes
- **AND** replaces the physical file only after validation
- **AND** verifies the final file hash matches the prepared PDF hash

#### Scenario: Backup path does not collide for same-document repeated requests
- **WHEN** two replacements of the same document are executed in the same second or near back-to-back
- **THEN** each backup path includes a collision-resistant segment such as millisecond timestamp plus `requestId`
- **AND** both operations can create their own backup file without reusing the same `replacement-versions` path

#### Scenario: Whole-document replacement and annotated-pages replacement share final replacement behavior
- **WHEN** implementation is reviewed
- **THEN** backup creation, physical replacement, hash verification and audit insertion are not duplicated in divergent code paths

### Requirement: Electronically signed documents are protected
The endpoint MUST block replacement of documents marked as electronically signed.

#### Scenario: Signed document is rejected
- **GIVEN** `IFirmaElectronicaDocumentoService` reports `FirmadoElectronico = true`
- **WHEN** the annotated-pages endpoint is called
- **THEN** the response is a validation `AppResponses` error
- **AND** no backup, physical replacement, or success audit is performed

### Requirement: LogDocuArchi audit is complete
The endpoint MUST insert a `logdocuarchi` audit row after a successful physical replacement.

#### Scenario: Successful replacement inserts audit
- **WHEN** annotated-pages replacement completes successfully
- **THEN** `ILogDocuarchiRepository.InsertAsync` is called with `DescOp = "AGREGA GRAFO PDF"` by default
- **AND** `Campos` is non-empty JSON containing document id, temporary route id, replaced pages, temporary PDF ids, original path, prepared PDF path, backup path, hashes, sizes, reason, mode, original total pages and replaced page count

#### Scenario: Audit failure after replacement is controlled
- **WHEN** physical replacement succeeds but audit insertion fails
- **THEN** the service logs a critical inconsistency with `requestId`
- **AND** returns a controlled error instead of silently reporting success

### Requirement: Per-document concurrency control
The replacement flow MUST prevent concurrent replacements of the same document within the process.

#### Scenario: Concurrent same-document replacement is serialized or rejected
- **WHEN** two annotated-pages replacements target the same `{NombreGabinete}:{IdDocumento}`
- **THEN** the implementation uses a per-document lock so physical replacement cannot occur concurrently for that document

#### Scenario: Different documents are not globally blocked
- **WHEN** two annotated-pages replacements target different documents
- **THEN** the implementation does not use a single global lock that blocks unrelated documents

### Requirement: Observability and sensitive data policy
The endpoint MUST log operation phases with `requestId` and safe metadata while avoiding sensitive payloads.

#### Scenario: Operational phases are logged
- **WHEN** annotated-pages replacement runs
- **THEN** logs include phases for start, document resolution, signature validation, temporary validation, PDF preparation, backup, physical replacement, audit and completion

#### Scenario: Sensitive content is not logged
- **WHEN** logs are written
- **THEN** PDF bytes, PDF content, authorization headers, original PDF passwords and untrusted physical paths from request payloads are not logged

### Requirement: Real API E2E validation
The annotated-pages replacement API MUST be validated with real E2E calls using the existing `Tools/e2e-agent` harness.

#### Scenario: E2E success flow through upload temporal and annotated-pages replacement
- **GIVEN** the API is running with valid authentication and a test PDF document fixture
- **WHEN** the E2E agent uploads one-page annotated PDF temporaries through the replacement upload-temporal endpoints
- **AND** calls `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`
- **THEN** the agent records a successful `AppResponses<ReemplazarPaginasPdfAnotadasResponse?>` response
- **AND** records evidence for replaced pages, hashes, backup path and `requestId`

#### Scenario: E2E validation failures are covered
- **GIVEN** the API is running with valid authentication and suitable fixtures
- **WHEN** the E2E agent sends invalid annotated-pages requests such as duplicate pages, non-PDF content type, out-of-range page or signed document
- **THEN** the agent records validation `AppResponses` errors without physical replacement success

#### Scenario: E2E unavailable environment is explicitly documented
- **WHEN** real E2E execution cannot run because API URL, credentials, storage fixture, DB fixture or document fixture is unavailable
- **THEN** the implementation records skipped/blocked evidence with the missing prerequisite and attempted `Tools/e2e-agent` command
