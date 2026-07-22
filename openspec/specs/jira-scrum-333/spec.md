# jira-scrum-333 Specification

## Purpose
TBD - created by archiving change scrum-333-implementacion-api-crear-tercero. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-333.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-333

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Create third-party API
The system MUST expose `POST /api/PlantillaRadicado/terceros` to create a tercero/remitente in the validation template resolved from `idScript`.

#### Scenario: Third-party is created
- **WHEN** an authenticated user with `defaulalias` and `ra.interna.tercero.adicionar` sends `idScript > 0` and allowed fields
- **THEN** the API persists the record through service and repository
- **AND** returns `AppResponses<TerceroOperacionResponseDto>` with `rowTom.idValue` and `rowTom.texValue`

#### Scenario: Invalid or unauthorized create request
- **WHEN** `idScript` is invalid, `defaulalias` is missing, permission is missing, required fields are absent, or fields are not part of metadata
- **THEN** the API returns a controlled error response with `requestId`, functional `Code`, `UserMessage`, and `meta.Status`

### Requirement: Dynamic persistence boundary
The repository MUST persist dynamic validation-template fields using `DapperCrudEngine` and `QueryOptions` with a metadata whitelist.

#### Scenario: Field persistence is constrained
- **WHEN** the service calls the repository to create a tercero
- **THEN** only metadata-approved fields are inserted
- **AND** primary key and user-provided `texValue` are not accepted as identifiers

