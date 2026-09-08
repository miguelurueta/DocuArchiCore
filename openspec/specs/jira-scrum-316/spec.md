# jira-scrum-316 Specification

## Purpose
TBD - created by archiving change scrum-316-actualizacion-api-lista-documentos-radic. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-316.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-316

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Disable pagination when requested
The system MUST honor `EnablePagination=false` for `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`.

#### Scenario: Pagination disabled
- **WHEN** the request sends `EnablePagination=false`
- **THEN** the repository does not set `Limit`
- **AND** the repository does not set `Offset`
- **AND** the response includes all rows that match the filters and relation scope

#### Scenario: Pagination enabled
- **WHEN** the request sends `EnablePagination=true` or omits `EnablePagination`
- **THEN** the repository sets `Limit=PageSize`
- **AND** the repository sets `Offset=(Page-1)*PageSize`
- **AND** `meta.Total` and `Pagination.Total` represent the real filtered total

### Requirement: Document relation scope
The query request MUST support `DocumentRelationScope` with allowlisted values `documentsOnly`, `includeResponseAttachments`, and `responseAttachmentsOnly`.

#### Scenario: Missing scope
- **WHEN** the request omits `DocumentRelationScope`
- **THEN** the service normalizes it to `documentsOnly`

#### Scenario: Documents only
- **WHEN** `DocumentRelationScope=documentsOnly`
- **THEN** the repository excludes rows that have a relation in `ra_anexos_respuesta`

#### Scenario: Include response attachments
- **WHEN** `DocumentRelationScope=includeResponseAttachments`
- **THEN** the repository does not add an attachment exclusion filter

#### Scenario: Response attachments only
- **WHEN** `DocumentRelationScope=responseAttachmentsOnly`
- **THEN** the repository returns only rows that have a relation in `ra_anexos_respuesta`

#### Scenario: Invalid scope
- **WHEN** `DocumentRelationScope` is not allowlisted
- **THEN** the service returns a controlled validation response without consulting the repository

### Requirement: Parameterized attachment scope filtering
Attachment scope filtering MUST avoid SQL value concatenation and MUST use a parameter for `nombre_gabinete`.

#### Scenario: Scope filter generated
- **WHEN** the repository adds `EXISTS` or `NOT EXISTS` against `ra_anexos_respuesta`
- **THEN** `nombre_gabinete` is passed through `QueryOptions.RawParameters`
- **AND** values from `NombreGabinete`, `CampoRadicado`, `Radicado`, filters, and sort are not interpolated into SQL

