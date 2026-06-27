# jira-scrum-302 Specification

## Purpose
TBD - created by archiving change scrum-302-api-almacenamiento-extension-contrato. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-302.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-302

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Versioned storage response contract
The storage API MUST return a versioned success response with `data` split into `Documento`, optional `AnexoRespuesta`, optional `Indice`, optional `Workflow`, and `meta.ResponseVersion = "1.1"`.

#### Scenario: Workflow anexo storage succeeds
- **WHEN** `POST /api/gestor-documental/almacenamiento` stores a workflow response attachment successfully
- **THEN** `data.Documento` contains `IdAlmacen`, `IdRegistroProduccionDocumental`, and `NombreArchivoFinal`
- **AND** `data.AnexoRespuesta` contains relation evidence including `IdAnexoRespuesta`, `IdRespuestaRadicado`, `IdAlmacen`, `NombreGabinete`, `NombreArchivo`, and `Created`
- **AND** `data.Indice` contains `ProviderKey`, `Resolved`, and `SourceTrace` when cabinet index resolution exists
- **AND** `data.Workflow` contains `LogInserted`, `IdTareaWorkflow`, and `IdRutaWorkflow` when workflow evidence exists
- **AND** `meta.RequestId` contains the request correlation id
- **AND** `meta.ResponseVersion` equals `1.1`

### Requirement: Response-only implementation scope
The change MUST NOT alter request shape, transactional storage behavior, repository persistence, DI composition, or provider RADICACION behavior.

#### Scenario: Request contract remains unchanged
- **WHEN** frontend sends the established workflow anexo storage request
- **THEN** backend accepts the same request fields as before
- **AND** backend only changes the successful response shape

