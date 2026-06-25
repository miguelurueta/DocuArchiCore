# jira-scrum-297 Specification

## Purpose
TBD - created by archiving change scrum-297-agente-resp-context-history-extraccion-d. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-297.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-297

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Operative document extraction endpoint
The system MUST expose an authorized administrative endpoint to run bounded historical document extraction using the existing document extraction service.

#### Scenario: Extract documents by response id
- **WHEN** an authorized caller posts to `/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos` with `idRespuestaRadicado`
- **THEN** the controller validates `defaulalias`, `usuarioid` and `gcor.ctxhist.index.operar`
- **AND** the service selects documents from `ra_context_history_document_index`
- **AND** delegates extraction to `IRespuestaHistoricalDocumentExtractionService`
- **AND** returns sanitized `AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto>`

#### Scenario: Reject unbounded extraction
- **WHEN** the request does not include `idRespuestaRadicado`, `stableSourceIds` or `desdeIdRespuestaRadicado` plus `hastaIdRespuestaRadicado`
- **THEN** the operation is rejected with a validation error

#### Scenario: Enforce synchronous limits
- **WHEN** `maxDocumentos` or `batchSize` is greater than the synchronous limit
- **THEN** the operation is rejected instead of scanning or processing a large batch

#### Scenario: Force requires reason
- **WHEN** `force=true` and `reason` is empty
- **THEN** the operation is rejected before extraction starts

### Requirement: Document extraction terminal states
The system MUST ensure every selected document ends in a terminal extraction state after a real extraction run.

#### Scenario: Real extraction updates selected documents
- **WHEN** `extraer-documentos` runs with `dryRun=false`
- **THEN** selected documents do not remain in `pending`
- **AND** each selected document ends as `ready`, `pending_ocr`, `unsupported`, `failed`, `skipped` or `skipped_duplicate`

#### Scenario: Physical duplicate in the same batch
- **WHEN** multiple `stableSourceId` values point to the same `gabinete + id_documento`
- **THEN** the physical document is extracted once
- **AND** duplicated sources are reported or marked as `skipped_duplicate`
- **AND** duplicate fragments are not created

#### Scenario: Low quality extracted text requires OCR
- **WHEN** textual extraction returns unreadable glyphs, Unicode private-use characters or text below the usable quality threshold
- **THEN** the document is marked as `pending_ocr`
- **AND** `extraction_error_code` is `CTX_HIST_DOC_LOW_TEXT_QUALITY`
- **AND** no new fragment rows are inserted
- **AND** previous fragment rows for the same `document_context_id` are removed

### Requirement: Operative status report
The status endpoint MUST report bounded document extraction status without mutating data.

#### Scenario: Status by response id or range
- **WHEN** a caller gets `/estado` with `idRespuestaRadicado` or range filters
- **THEN** the response includes document totals, counts by extraction status, total indexed fragments and persisted fragment rows
- **AND** no document text, physical path, bytes or URL is returned

### Requirement: Document extraction retry
The retry endpoint MUST be able to retry failed document extraction through the same extraction logic.

#### Scenario: Retry document extraction failures
- **WHEN** a caller posts to `/reintentar-fallidos` with `scope=document_extraction`
- **THEN** the service selects failed document index rows according to range or `stableSourceIds`
- **AND** delegates to the document extraction admin service

### Requirement: E2E full pipeline coverage
The E2E suite MUST include a real opt-in flow covering context indexing and document extraction.

#### Scenario: Live E2E document extraction
- **WHEN** `RUN_SCRUM293_LIVE_E2E=1` is set
- **THEN** the live E2E performs login, status, backfill, reindex, reconciliation, document extraction, status verification and retry
- **AND** the test fails if selected documents remain in `pending` after real extraction
- **AND** the test fails if ready documents do not have persisted rows in `ra_context_history_document_fragment`
- **AND** SQL evidence verifies that documents in `pending_ocr`, `unsupported` or `failed` do not expose persisted fragments

### Requirement: Technical documentation
The change MUST document contracts, SQL evidence, affected tables, observability and test commands.

#### Scenario: SCRUM-297 technical docs
- **WHEN** a reviewer opens the SCRUM-297 documentation
- **THEN** it describes endpoint contracts, parameters, limits, retry, status reporting, SQL verification, tables affected, E2E and residual risks

