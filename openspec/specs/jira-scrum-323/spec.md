# jira-scrum-323 Specification

## Purpose
TBD - created by archiving change scrum-323-contexto-histrico-consumo-document-proce. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-323.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-323

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Contexto Historico consumes Document Processing
Contexto Historico document extraction MUST consume `IDocumentProcessingService` through a Contexto Historico adapter and MUST NOT introduce duplicate OCR or Office extraction engines.

#### Scenario: Adapter submits gabinete document
- **GIVEN** a Contexto Historico document indexed with `stableSourceId`, `gabinete`, `idDocumento`, `id_respuesta_radicado` and optional `id_anexo_respuesta`
- **WHEN** extraction runs for that document
- **THEN** the adapter builds a `DocumentProcessingCreateRequest` with `Source = stored-document`
- **AND** preserves `stableSourceId`, `gabinete`, `idDocumento`, `DefaultDbAlias`, `OperationId`, `RequestId` and metadata ids
- **AND** delegates processor selection to Document Processing

#### Scenario: Adapter submits safe physical path
- **GIVEN** Contexto Historico already resolved an internal safe physical path
- **WHEN** extraction runs for that document
- **THEN** the adapter builds a `DocumentProcessingCreateRequest` with `Source = physical-path`
- **AND** does not expose that path through a public API contract

### Requirement: Result mapping preserves historical contract
The adapter MUST map Document Processing statuses into existing `RespuestaHistoricalDocumentExtractionStatuses` without adding unsupported public statuses.

#### Scenario: Supported status mapping
- **WHEN** Document Processing returns `ready`
- **THEN** Contexto Historico maps the document to `ready`
- **WHEN** Document Processing returns `queued`, `processing`, `retry_pending`, `pending_dependency`, `pending_ocr`, `warning` or `low_quality`
- **THEN** Contexto Historico maps the document to `pending_ocr` and preserves the original status in metadata
- **WHEN** Document Processing returns `unsupported`
- **THEN** Contexto Historico maps the document to `unsupported`
- **WHEN** Document Processing returns `failed` or `cancelled`
- **THEN** Contexto Historico maps the document to `failed`
- **WHEN** Document Processing returns `skipped_duplicate`
- **THEN** Contexto Historico maps the document to `skipped_duplicate`

#### Scenario: No false fragments
- **WHEN** the mapped status is not `ready`
- **THEN** Contexto Historico MUST NOT create `ra_context_history_document_fragment` rows for the document
- **AND** MUST preserve diagnostic metadata for retry/triage

### Requirement: Traceability between context history and Document Processing
The integration MUST persist or report the Document Processing reference without duplicating document content.

#### Scenario: Metadata trace exists
- **WHEN** Contexto Historico submits a document to Document Processing
- **THEN** `metadata_json` in the context history document index includes `id_respuesta_radicado`, optional `id_anexo_respuesta`, `stableSourceId`, `docprocJobId`, `processorType`, `processorJobId`, `operationId`, `normalizedStatus`, `errorCode` and artifact references when present
- **AND** the metadata MUST NOT contain full document text, tokens, passwords, connection strings or sensitive SQL

### Requirement: Dependency injection stays modular
The integration MUST register Contexto Historico Document Processing adapter components in a module extension method under `DocuArchi.Api/Infrastructure/DependencyInjection`.

#### Scenario: API composition resolves adapter
- **WHEN** `AddRespuestaHistoricalContext` is invoked after Document Processing services are available
- **THEN** DI resolves the request factory, result mapper and `IRespuestaHistoricalDocumentProcessingAdapter`
- **AND** `Program.cs` is not modified with one-off service registrations

### Requirement: Technical documentation and real E2E evidence
The change MUST provide the required technical documentation folder and real E2E evidence or a concrete technical blocker.

#### Scenario: Documentation exists
- **WHEN** a reviewer checks `Docs/DocumentProcessing/ContextoHistorico/Core/SCRUM-323-contexto-historico-consumo-document-processing/01-integracion-contexto-historico-docproc/`
- **THEN** required files document summary, requirements, technical changes, functions, contracts, API applicability, frontend applicability, tests, observability and diagrams

#### Scenario: Real E2E proof
- **WHEN** E2E is executed
- **THEN** evidence uses a real `id_respuesta_radicado` fixture, preferring `615` when available
- **AND** includes SQL evidence for `ra_docproc_job`, `ra_docproc_event`, `ra_docproc_artifact` when applicable, and `ra_context_history_document_index`
- **AND** does not use mocks for the Document Processing path

