# jira-scrum-209 Specification

## Purpose
TBD - created by archiving change scrum-209-actualiza-api-lista-documentos-radicados. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-209.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-209

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Query endpoint supports two view modes
`POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` MUST support `hierarchical` and `flatDocuments` with deterministic behavior.

#### Scenario: hierarchical view mode
- **GIVEN** `ViewMode=hierarchical`
- **WHEN** query is executed with valid claims and request
- **THEN** the response preserves hierarchical semantics and existing behavior (including parent/level handling)

#### Scenario: flatDocuments view mode
- **GIVEN** `ViewMode=flatDocuments`
- **WHEN** query is executed with `IncludeConfig=true`
- **THEN** the response returns a simplified document list contract suitable for single-label rendering plus actions

### Requirement: flatDocuments exposes simplified columns
In `flatDocuments`, the table configuration MUST expose only the primary document label column and action column(s) required by UI actions.

#### Scenario: flatDocuments column set
- **GIVEN** `ViewMode=flatDocuments` and `IncludeConfig=true`
- **WHEN** the table configuration is built
- **THEN** irrelevant columns for this mode (for example `PAG` and `ESTADO_FIRMA_DIGITAL`) are not included

### Requirement: Backend-owned document label fallback
The backend MUST always resolve a non-empty document label for rows, using `TIPODOCUMENTO` first and fallback `DOC {ID}` when empty.

#### Scenario: Tipo documento with value
- **GIVEN** a legacy row with non-empty `TIPODOCUMENTO`
- **WHEN** row values are mapped
- **THEN** the document label equals `TIPODOCUMENTO`

#### Scenario: Tipo documento empty
- **GIVEN** a legacy row with empty `TIPODOCUMENTO` and `ID=15416`
- **WHEN** row values are mapped
- **THEN** the document label equals `DOC 15416`

### Requirement: ver_documento action payload compatibility
The row action contract MUST keep `ver_documento` payload compatible with frontend resolution flow.

#### Scenario: ver_documento payload fields
- **GIVEN** a row built by query
- **WHEN** action metadata is generated
- **THEN** payload mapping includes `IdDocumento` and `NombreGabinete`

### Requirement: Claims and controlled errors remain stable
The controller and service MUST preserve claim validation and controlled error envelopes.

#### Scenario: Missing defaulalias claim
- **WHEN** `defaulalias` is missing or empty
- **THEN** the endpoint returns `BadRequest` with controlled error response

#### Scenario: Service exception
- **WHEN** an exception occurs during query/action execution
- **THEN** response returns `success=false` with controlled `AppResponses` error payload

