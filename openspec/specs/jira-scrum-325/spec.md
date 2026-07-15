# jira-scrum-325 Specification

## Purpose
TBD - created by archiving change scrum-325-implementacion-pruebas-e2e-integracion-h. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-325.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-325

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Live E2E closure for Contexto Historico Document Processing
The system MUST provide a live E2E test that proves Contexto Historico processes real historical documents through `IDocumentProcessingService`.

#### Scenario: Live E2E uses real API, JWT and database
- **WHEN** `RUN_SCRUM325_LIVE_E2E=1` is set
- **THEN** the test authenticates with real `E2E_USER` and `E2E_PASSWORD`
- **AND** validates the JWT contains `perm=gcor.ctxhist.index.operar` or `SCRUM325_REQUIRED_PERMISSION`
- **AND** executes `POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos`
- **AND** fails when the fixture `id_respuesta_radicado` has no real documents
- **AND** uses multiple real fixtures discovered from DB or supplied by `SCRUM325_ID_RESPUESTA_RADICADOS`

### Requirement: SQL evidence correlated by operationId
The live E2E test MUST validate database evidence by the API `operationId`.

#### Scenario: Document Processing evidence exists
- **WHEN** the live E2E receives an `operationId`
- **THEN** `ra_docproc_job` contains at least one row for that operation
- **AND** `ra_docproc_event` contains events joined through `ra_docproc_job`
- **AND** `ra_context_history_context_events` contains events for the operation
- **AND** `ra_context_history_index_operation` is queryable as optional grouped-operation evidence when the endpoint records it
- **AND** no `ra_docproc_job` for the operation remains in `queued`, `running` or `retry_pending`

### Requirement: Contexto Historico document integrity
The live E2E test MUST validate persistence rules for historical document index and fragments.

#### Scenario: Document index and fragments are consistent
- **WHEN** the live E2E completes
- **THEN** at least one `ra_context_history_document_index.metadata_json` entry contains Document Processing traceability
- **AND** no `ra_context_history_document_fragment` row exists for documents whose `extraction_status` is not `ready`
- **AND** ready fragments have `stable_source_hash` and `fragment_hash`
- **AND** fragment hashes are not duplicated in the validated fixture
- **AND** `sequence` is not duplicated per document
- **AND** in complete mode at least one document becomes `ready` and has persisted fragments

### Requirement: OCR and Office remain internal processors
The live E2E test MUST verify specialized processors are reached only through Document Processing references when present.

#### Scenario: Specialized processor reference integrity
- **WHEN** a `ra_docproc_job` row for the operation has `processor_type = 'OCR'`
- **THEN** its `processor_job_id` references `ra_ocr_job.id` when `ra_ocr_job` exists
- **AND** when `processor_type = 'OFFICE'`, its `processor_job_id` references `ra_office_job.id` when `ra_office_job` exists

### Requirement: Controlled concurrency
The live E2E test MUST validate controlled concurrent indexing.

#### Scenario: Concurrent runs are isolated
- **WHEN** the live E2E launches `SCRUM325_CONCURRENCY` indexing calls
- **THEN** each call returns a unique `operationId`
- **AND** each operation reaches terminal job states
- **AND** global `fragment_id` values are not duplicated

### Requirement: SCRUM-294 is not a dependency for SCRUM-325
The live E2E closure MUST NOT require the pending tool-calling API from SCRUM-294.

#### Scenario: SCRUM-325 validates indexing only
- **WHEN** the SCRUM-325 live E2E runs
- **THEN** it validates the administrative indexing flow and SQL evidence
- **AND** it does not call `POST /api/GestionCorrespondencia/respuestas/contexto-historico`
- **AND** it does not treat SCRUM-294 as implemented

