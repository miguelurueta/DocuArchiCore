# jira-scrum-308 Specification

## Purpose
TBD - created by archiving change scrum-308-servicio-ocr-interno-chunks. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-308.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal, design, tasks and technical documentation identify Jira issue SCRUM-308

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Internal OCR text read service
Document Processing MUST expose OCR text for internal backend consumers through `IDocumentProcessingOcrTextReadService`, not through a public OCR API.

#### Scenario: Read canonical OCR text by Document Processing job
- **WHEN** an internal service calls `GetFullTextAsync` with `docprocJobId` and `defaultDbAlias`
- **THEN** the service validates that `ra_docproc_job.processor_type = OCR`
- **AND** resolves `ra_docproc_job.processor_job_id` as `ocrJobId`
- **AND** reads the `plain_text` artifact from the configured OCR artifact storage root plus `ra_ocr_artifact.relative_path`
- **AND** returns text, length, source `plain_text` and portable artifact metadata without exposing absolute filesystem paths

#### Scenario: Read canonical OCR text by OCR job
- **WHEN** an internal service calls `GetFullTextAsync` with `ocrJobId` and `defaultDbAlias`
- **THEN** the service resolves the owning `ra_docproc_job` using processor type `OCR`
- **AND** applies the same canonical `plain_text` rules

#### Scenario: Missing or invalid text artifact
- **WHEN** the OCR job does not have artifact type `plain_text`
- **THEN** the service returns a controlled error
- **WHEN** the artifact `relative_path` escapes the configured storage root
- **THEN** the service returns a controlled path validation error

### Requirement: OCR chunks pagination
The system MUST expose persisted OCR chunks from `ra_ocr_text_chunk` with deterministic pagination and ordering.

#### Scenario: Get chunks page
- **WHEN** an internal service calls `GetChunksAsync` with job id, `page`, `pageSize` and `defaultDbAlias`
- **THEN** the repository queries `ra_ocr_text_chunk` using `DapperCrudEngine + QueryOptions`
- **AND** applies `Limit` and `Offset`
- **AND** orders by `chunk_index ASC, id ASC`
- **AND** returns `chunkIndex`, `charStart`, `charEnd`, `tokenCount`, `chunkText`, `chunkHash`, total records and total pages

#### Scenario: Invalid pagination
- **WHEN** `page < 1`
- **THEN** the service returns `DOCPROC_OCR_CHUNK_PAGE_INVALID`
- **WHEN** `pageSize` is less than 1 or greater than the max allowed size
- **THEN** the service returns `DOCPROC_OCR_CHUNK_PAGE_SIZE_INVALID`

### Requirement: OCR text reconstruction fallback
The system MUST reconstruct OCR text from chunks only as an internal fallback and MUST NOT use `GROUP_CONCAT`.

#### Scenario: Reconstruct with overlap
- **WHEN** chunks overlap by character range
- **THEN** the service concatenates by `chunk_index` and `char_start`/`char_end`
- **AND** avoids duplicating overlap text
- **AND** returns source `chunks_fallback` with a warning that `plain_text.txt` is canonical

#### Scenario: Detect gaps
- **WHEN** chunk indexes are not consecutive or character ranges have gaps
- **THEN** the service returns a controlled error instead of returning incomplete text

### Requirement: Modular DI
The new service and repository dependencies MUST be registered through module extension methods, never directly in `Program.cs`.

#### Scenario: Composition root validation
- **WHEN** `AddDocumentProcessing` or `AddRespuestaHistoricalContext` is called
- **THEN** `IDocumentProcessingOcrTextReadService` resolves to `DocumentProcessingOcrTextReadService`
- **AND** OCR artifact and chunk repositories are available as scoped dependencies

### Requirement: Observability without sensitive content
The service MUST log operational events without OCR content, chunk text, tokens, absolute paths or secrets.

#### Scenario: Service events
- **WHEN** text or chunk reads start, complete or fail
- **THEN** logs include job identifiers, page metadata and counts only
- **AND** logs use event names `docproc_ocr_text_read_started`, `docproc_ocr_text_read_completed`, `docproc_ocr_text_read_failed`, `docproc_ocr_chunks_read_completed` and `docproc_ocr_chunks_reconstruct_completed`

### Requirement: Required tests and documentation
The change MUST include automated tests, E2E evidence and formal technical documentation.

#### Scenario: Test evidence
- **WHEN** the change is reviewed
- **THEN** unit tests cover full text read, missing artifact, path escape, chunk pagination, invalid pagination, reconstruction with overlap, gap detection and DI
- **AND** E2E under `Tools/e2e-agent` runs without skipped tests

#### Scenario: Technical documentation
- **WHEN** documentation is reviewed
- **THEN** `Docs/DocumentProcessing/Ocr/Core/SCRUM-308-consumo-interno-texto-chunks-ocr/` contains summary, requirements, technical changes, functions, contracts, frontend note, tests, observability, risks and Mermaid diagrams
- **AND** existing OCR and Document Processing architecture READMEs are updated

