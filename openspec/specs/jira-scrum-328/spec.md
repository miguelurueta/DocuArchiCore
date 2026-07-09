# jira-scrum-328 Specification

## Purpose
TBD - created by archiving change scrum-328-aculiza-api-lista-anexos. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-328.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-328

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Legacy response attachments expose file name
The legacy endpoint `GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado={idRespuestaRadicado}` MUST include `NombreArchivo` in every item returned in `data[]`.

#### Scenario: Successful response contains NombreArchivo
- **WHEN** the endpoint returns `AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>` with attachments
- **THEN** each attachment item includes the public JSON field `NombreArchivo`
- **AND** the field name remains PascalCase because the API uses `PropertyNamingPolicy = null`

### Requirement: File name source is ra_anexos_respuesta
The value returned in `NombreArchivo` MUST be sourced from `ra_anexos_respuesta.nombre_archivo`.

#### Scenario: Repository projects file name
- **WHEN** the repository builds the list query for response attachments
- **THEN** the select projection includes `nombre_archivo`
- **AND** the projection aliases it as `NombreArchivo`
- **AND** null values are normalized to an empty string

### Requirement: Service preserves NombreArchivo
The service MUST preserve `NombreArchivo` while validating, deduplicating and returning the legacy response contract.

#### Scenario: Deduplicated response keeps file name
- **WHEN** duplicate attachment rows are returned by the repository
- **THEN** the service deduplicates according to existing keys
- **AND** the surviving DTO keeps the original `NombreArchivo`

### Requirement: Frontend documentation states exact field
Technical documentation for the existing API MUST state that frontend consumers should read `NombreArchivo`.

#### Scenario: Existing API docs are reviewed
- **WHEN** a reviewer opens `Docs/GestionCorrespondencia/DocumentosAdjuntosRespuestaRadicado/SCRUM-162-Integracion-Frontend.md`
- **THEN** the success response example contains `NombreArchivo`
- **AND** the rules tell frontend not to infer the name from `IdImagen`, `Gabinete` or storage paths

### Requirement: No database or global serialization change
This fix MUST NOT create database columns, change the meaning of `ra_anexos_respuesta.nombre_archivo`, or change the global JSON naming policy.

#### Scenario: Scope validation
- **WHEN** the implementation is reviewed
- **THEN** there are no database migration files for this change
- **AND** `Program.cs` serialization policy is not changed for this fix
- **AND** no route or controller is added solely to expose the file name

