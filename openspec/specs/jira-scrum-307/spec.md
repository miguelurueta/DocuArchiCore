# jira-scrum-307 Specification

## Purpose
TBD - created by archiving change scrum-307-servicio-ocr-integracion-e2e-documentaci. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-307.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-307

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Document Processing invokes OCR as an internal processor
The system MUST expose OCR to consumers only through Document Processing orchestration or `IDocumentProcessingService`, not through a separate public OCR API.

#### Scenario: OCR applicable source is routed internally
- **WHEN** Document Processing receives a resolved PDF scanned/corrupt-text or raster image source
- **THEN** the orchestrator selects processor type `OCR`
- **AND** creates a common `ra_docproc_job`
- **AND** creates or links the specialized `ra_ocr_job`
- **AND** stores the OCR job id as the processor job reference for the common job

#### Scenario: Office document with valid text is not sent to OCR
- **WHEN** Document Processing receives an Office document that can be handled by the Office extractor
- **THEN** OCR is not invoked
- **AND** the common job status reflects the non-OCR processor decision or unsupported state according to the final implemented model

### Requirement: Supported source types are resolved before OCR adapter execution
The system MUST support `temporary-upload`, `stored-document` and controlled internal `physical-path` sources without making the OCR adapter responsible for ownership or path resolution.

#### Scenario: Temporary upload source
- **WHEN** the source is `temporary-upload`
- **THEN** Document Processing validates completed upload and ownership using the existing storage upload services
- **AND** passes only the safe resolved physical path to the OCR adapter

#### Scenario: Stored document source
- **WHEN** the source is `stored-document`
- **THEN** Document Processing resolves gabinete, idDocumento and alias using existing almacenamiento documental services or repositories
- **AND** MUST NOT require the document to be uploaded again through chunks

#### Scenario: Physical path source
- **WHEN** the source is `physical-path`
- **THEN** the system accepts it only for internal controlled execution
- **AND** validates that the path is safe before the OCR adapter receives it

### Requirement: OCR adapter contract is normalized for Document Processing
The integration MUST provide an internal OCR adapter contract that maps Document Processing input to the existing OCR worker/services and maps the OCR result back to common Document Processing status and artifacts.

#### Scenario: Adapter request contains normalized input
- **WHEN** the OCR adapter is invoked
- **THEN** the request includes docproc job id, operation id, stable source id, source type, safe input file path, extension, MIME, size, optional profile and metadata
- **AND** it does not resolve source ownership or permissions itself

#### Scenario: Adapter result contains common status and reflectable artifacts
- **WHEN** OCR finishes or is queued
- **THEN** the adapter result includes docproc job id, OCR job id, processor type `OCR`, common status, OCR error code when applicable, quality metrics and artifact reflection requests

### Requirement: OCR artifacts are reflected into common Document Processing artifacts
The system MUST reflect OCR artifacts from `ra_ocr_artifact` into `ra_docproc_artifact` without exposing internal physical paths to external clients.

#### Scenario: OCR artifact reflection succeeds
- **WHEN** OCR produces `plain_text`, `quality_report`, `ocr_pdf`, `pdfa_pdf` or manifest artifacts
- **THEN** Document Processing registers corresponding common artifacts
- **AND** preserves processor artifact id and access policy
- **AND** external consumers receive only safe artifact ids or controlled artifact endpoints

### Requirement: OCR artifact storage is configurable and portable
OCR definitive artifacts MUST be stored outside the deployment directory through a configurable artifact storage service that supports future relocation without rewriting operational history.

#### Scenario: Production root path is externalized
- **WHEN** OCR writes `plain_text`, manifest or quality artifacts
- **THEN** the physical root is resolved from configuration
- **AND** non-development environments MUST allow an absolute external path
- **AND** the implementation MUST NOT depend on `DocuArchi.Api\App_Data` as the production storage root

#### Scenario: Artifact metadata supports relocation
- **WHEN** an OCR artifact is persisted in `ra_ocr_artifact`
- **THEN** the row includes storage provider, storage root key and relative path
- **AND** the absolute physical path is treated as a resolved value, not the portable identity of the artifact
- **AND** consumers can rebuild the full path from configuration plus `relative_path`

#### Scenario: Filesystem layout scales to millions of artifacts
- **WHEN** the artifact storage service generates a path
- **THEN** it partitions by date, context and OCR job id
- **AND** it avoids storing millions of files in one directory
- **AND** it writes a `manifest.json` that records job id, artifact metadata, hash, size and generated files

### Requirement: OCR text is segmented into queryable chunks
The system MUST keep the full OCR text as the canonical artifact and also persist deterministic text chunks for database retrieval and future semantic indexing.

#### Scenario: Chunk rows are generated after OCR success
- **WHEN** OCR produces a `plain_text` artifact
- **THEN** the system creates rows in `ra_ocr_text_chunk`
- **AND** each row includes OCR job id, artifact id, chunk index, text, character range, hash and creation date
- **AND** chunks are ordered deterministically by `chunk_index`

#### Scenario: Chunk reconstruction is verifiable
- **WHEN** an E2E validates the OCR result
- **THEN** it verifies that chunks exist for the produced OCR job
- **AND** the ordered chunks cover the generated OCR text length or reconstruct the canonical text according to the implemented chunking rule

#### Scenario: Vectorization remains out of scope
- **WHEN** reviewers inspect the implementation
- **THEN** no embeddings, vector provider or semantic search engine are implemented in SCRUM-307
- **AND** the chunk contract remains compatible with a future embedding table

### Requirement: Large OCR documents MUST NOT block synchronous user flows
Document Processing MUST protect synchronous OCR execution with configurable limits.

#### Scenario: Synchronous execution is allowed for small documents
- **GIVEN** a Document Processing OCR request includes `metadata.executionMode = sync`
- **AND** OCR sync execution is enabled
- **AND** the input file size is less than or equal to `SyncExecution.MaxSyncFileBytes`
- **WHEN** the job is created
- **THEN** the worker MAY execute the OCR job immediately
- **AND** the Document Processing job MAY finish as `ready` or `low_quality` in the same request

#### Scenario: Large document requested as sync remains queued
- **GIVEN** a Document Processing OCR request includes `metadata.executionMode = sync`
- **AND** OCR sync execution is enabled
- **AND** the input file size is greater than `SyncExecution.MaxSyncFileBytes`
- **WHEN** the job is created
- **THEN** Document Processing MUST NOT execute OCR in the request thread
- **AND** the job MUST remain `queued`
- **AND** an event `docproc_ocr_sync_bypassed` MUST be recorded
- **AND** the consumer MUST receive a `jobId` for later status polling

### Requirement: Queued OCR jobs MUST have an optional productive runner
The API host MUST provide an optional background runner that consumes OCR jobs queued by Document Processing and synchronizes the common job state after OCR execution.

#### Scenario: Hosted runner is disabled by default
- **GIVEN** `DocumentProcessing:OcrWorker:Enabled` is false or missing
- **WHEN** dependency injection is configured
- **THEN** the OCR hosted service remains inert and does not poll the queue
- **AND** queued jobs remain available for an external scheduler or manual worker execution

#### Scenario: Hosted runner processes queued jobs when enabled
- **GIVEN** `DocumentProcessing:OcrWorker:Enabled` is true
- **AND** a Document Processing OCR job is queued
- **WHEN** the hosted runner polls the queue
- **THEN** it invokes the OCR worker through a scoped service
- **AND** it updates `ra_ocr_job`
- **AND** it reflects OCR artifacts into `ra_docproc_artifact` when OCR succeeds
- **AND** it updates `ra_docproc_job` to `ready`, `low_quality` or `failed`
- **AND** it records a Document Processing event for completion or failure

### Requirement: Observability correlates common and OCR jobs
The implementation MUST produce traceability across Document Processing and OCR.

#### Scenario: OCR processor lifecycle is logged and persisted
- **WHEN** OCR is selected, queued, completed, failed or reflected
- **THEN** observability includes `requestId` or operation id, `usuarioId` when available, `stableSourceId`, `docprocJobId`, `ocrJobId`, source type, processor type, common status, OCR status and error codes
- **AND** logs MUST NOT include tokens, passwords, connection strings, SQL sensitive data, physical paths in public responses or document content

### Requirement: No repository bypass or unsupported persistence pattern
All new or modified Document Processing repositories MUST use `DapperCrudEngine + QueryOptions`.

#### Scenario: Repository persistence is reviewed
- **WHEN** code creates, queries or updates `ra_docproc_*`
- **THEN** the repository uses `DapperCrudEngine`
- **AND** query parameters are expressed through `QueryOptions`
- **AND** services/controllers do not contain SQL or direct database access

### Requirement: Real E2E validates database and artifact evidence
The implementation MUST include real E2E coverage under `Tools/e2e-agent/` for each required source and a negative case.

#### Scenario: Physical path OCR E2E
- **WHEN** the E2E runs against a real PDF or image fixture through Document Processing
- **THEN** it validates `ra_docproc_job`, `ra_ocr_job`, `ra_ocr_artifact`, `ra_docproc_artifact` and `ra_ocr_text_chunk` evidence
- **AND** it validates that the configured artifact file and `manifest.json` exist

#### Scenario: Stored document OCR E2E
- **WHEN** the E2E runs against an existing stored document fixture/configured environment record
- **THEN** it uses gabinete, idDocumento and alias
- **AND** it does not upload the file again
- **AND** it validates `ra_docproc_*` and `ra_ocr_*` evidence

#### Scenario: Temporary upload OCR E2E
- **WHEN** the E2E runs through temporary upload
- **THEN** it uses the existing chunk API to init, upload, status and complete
- **AND** it creates a Document Processing job from the completed upload reference
- **AND** it validates OCR and common artifact evidence

#### Scenario: Negative unsupported or corrupt input E2E
- **WHEN** the E2E submits an unsupported or corrupt file
- **THEN** the job ends in `unsupported`, `failed` or `low_quality`
- **AND** persists a functional error code

### Requirement: Enterprise technical documentation is complete
The change MUST create and maintain the SCRUM-307 technical documentation folder and update existing architecture documents touched by the code.

#### Scenario: Documentation folder exists
- **WHEN** reviewers inspect `Docs/DocumentProcessing/Ocr/Core/SCRUM-307-servicio-ocr-integracion-e2e-documentacion/`
- **THEN** it contains summary, requirements model, technical changes, functions, API contracts, frontend consumption note, tests, observability, risks and Mermaid diagrams

#### Scenario: Existing architecture documentation is updated
- **WHEN** reviewers inspect `Docs/Architecture/ServicioDocumentProcessing/README.md` and `Docs/Architecture/SevicioOCR/README.md`
- **THEN** both documents describe the final SCRUM-307 integration path, source support, OCR internal boundary and E2E evidence

