# jira-scrum-322 Specification

## Purpose
TBD - created by archiving change scrum-322-api-tomar-radicado-de-pendiente-contexto. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-322.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-322

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Tomar radicado pendiente para contexto documental
The API MUST expose `POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar` and transition only records currently in `estado = 1` to `estado = 0`.

#### Scenario: Pending record is taken successfully
- **GIVEN** the authenticated user owns the pending radicado and has no other active `estado = 0` record
- **WHEN** the endpoint is called with a valid `idEstadoRadicado`
- **THEN** the system updates exactly one row from `estado = 1` to `estado = 0`
- **AND** returns `AppResponses<TomarRadicadoPendienteResponseDto>` with `EstadoAnterior = 1`, `EstadoActual = 0`, `DestinoPostRegistro = "documentos"` and `TieneTramiteDocumentalActivoEstado0 = true`

#### Scenario: Existing active record blocks assignment
- **GIVEN** the authenticated user already has another `estado = 0` radicado
- **WHEN** the endpoint is called for a pending radicado
- **THEN** the system MUST NOT update the pending radicado
- **AND** returns a controlled functional error with code `RADICACION_TOMAR_PENDIENTE_ACTIVE_EXISTS`

#### Scenario: Workflow is required before activation
- **GIVEN** the pending row and request do not provide a valid `id_tarea_workflow`
- **WHEN** the endpoint is called
- **THEN** backend MUST resolve or create the workflow task before updating `estado = 0`
- **AND** if workflow preparation fails, the radicado MUST remain pending.

#### Scenario: Invalid state is rejected
- **GIVEN** the radicado is not currently in `estado = 1`
- **WHEN** the endpoint is called
- **THEN** the system MUST return a sanitized functional error and MUST NOT update the row.

