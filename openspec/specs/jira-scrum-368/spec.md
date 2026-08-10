# jira-scrum-368 Specification

## Purpose
TBD - created by archiving change scrum-368-fix-contrato-lista-documentos-radicados. Update Purpose after archive.
## Requirements
### Requirement: Query exposes the delete contract from explicit frontend context
The existing `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` endpoint MUST accept `SourceModule` in its request body. The backend MUST normalize it with `DeleteSourceModuleCatalog` before exposing it and MUST preserve `Meta.DocumentId` for legacy consumers.

#### Scenario: Valid source module enables the delete contract
- **WHEN** frontend sends a valid `SourceModule` alias with a valid query
- **THEN** every returned document row includes `Meta.DocumentId`, `Meta.IdAlmacen`, `Meta.NombreGabinete`, `Meta.SourceModule`, and `Meta.CanDelete=true`
- **AND THEN** `Meta.IdAlmacen` equals the row `ID` and `Meta.DocumentId`
- **AND THEN** `Meta.SourceModule` is the normalized catalog value

#### Scenario: Missing or invalid source module keeps query safe
- **WHEN** frontend omits `SourceModule` or sends a value rejected by `DeleteSourceModuleCatalog`
- **THEN** the query remains successful for otherwise valid documents
- **AND THEN** every row reports `Meta.CanDelete=false` and does not expose an actionable delete mapping

#### Scenario: Delete action does not claim success without deletion
- **WHEN** `POST .../action` receives `ActionId=eliminar_item`
- **THEN** it MUST NOT return `Operation=deleted` unless it has executed the existing delete use case successfully
- **AND THEN** the Dynamic UI action mapping directs frontend to `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}` using `nombreGabinete` and `sourceModule`

### Requirement: SourceModule supplied by frontend remains untrusted authorization input
The `SourceModule` accepted by query MUST be treated as explicit UI context only. It MUST NOT grant access, and the existing DELETE endpoint MUST revalidate it together with authorization and business restrictions.

#### Scenario: Query metadata is reused for delete
- **WHEN** frontend uses the row metadata to issue DELETE
- **THEN** the DELETE endpoint independently validates `idAlmacen`, `nombreGabinete`, and `sourceModule`
- **AND THEN** a successful query does not guarantee deletion authorization

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-368.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-368

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

