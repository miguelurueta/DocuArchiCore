# jira-scrum-287 Specification

## Purpose
TBD - created by archiving change scrum-287-agente-resp-context-history-contrato. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-287.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-287

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Historical response context query API
The system MUST expose a read-only API to query prepared historical response context for tool-calling consumers.

#### Scenario: Consumer queries prepared context
- **WHEN** an authenticated consumer sends `POST api/GestionCorrespondencia/respuestas/contexto-historico` with at least one supported filter
- **THEN** the API returns `AppResponses<RespuestaHistoricalContextResponseDto>` with `requestId`, `contextStatus`, `warnings`, `limits`, responses and document context from the read model

#### Scenario: Request has no filters
- **WHEN** the request omits `tramiteDocumento`, `radicado`, `idTareaWf` and `idRespuestaRadicado`
- **THEN** the API returns a validation error with functional code `CTX_HIST_FILTER_REQUIRED`

### Requirement: Read model only boundary
The historical context query API MUST use only prepared read model data and MUST NOT perform online document extraction or transactional operations.

#### Scenario: API handles document context
- **WHEN** the API returns document context
- **THEN** it includes stable identifiers and extraction state without bytes, physical paths or temporary URLs

#### Scenario: API is invoked by agent tooling
- **WHEN** the endpoint is called
- **THEN** it does not start backfill, reindexing, reconciliation, OCR or document mutation

### Requirement: Tramite document is classifier only
The system MUST treat `TRAMITE_DOCUMENTO` as a classifier and not as a unique case identifier.

#### Scenario: Request filters only by tramiteDocumento
- **WHEN** the request only provides `tramiteDocumento`
- **THEN** the service applies stricter internal limits and returns a warning explaining that the field is a classifier

### Requirement: Modular dependency injection
The system MUST register the historical context service and repository through a module extension method.

#### Scenario: API starts
- **WHEN** the API composition runs
- **THEN** `Program.cs` calls `AddRespuestaHistoricalContext(builder.Configuration)` and the extension registers the service/repository abstractions

