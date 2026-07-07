# jira-scrum-321 Specification

## Purpose
TBD - created by archiving change scrum-321-api-envia-radicado-a-pendiente. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-321.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-321

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Enviar radicado activo a pendiente
The API MUST expose `POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente` and transition only records currently in `estado = 0` to `estado = 1`.

#### Scenario: Successful strict transition
- **WHEN** an authenticated user requests the endpoint for a radicado that belongs to the related radicador user and is currently `estado = 0`
- **THEN** the system updates only that row to `estado = 1`
- **AND** returns `AppResponses<EnviarRadicadoPendienteResponseDto>` with `EstadoAnterior = 0`, `EstadoActual = 1`, `DestinoPostRegistro = "resumen"` and `TieneTramiteDocumentalActivoEstado0 = false`

#### Scenario: Already pending is rejected
- **WHEN** the target row is already `estado = 1`
- **THEN** the system MUST NOT update the row
- **AND** returns a controlled functional error with requestId, Code and UserMessage

#### Scenario: Invalid state is rejected
- **WHEN** the target row is in a state different from `0`
- **THEN** the system MUST NOT update the row
- **AND** returns a controlled functional error

#### Scenario: Ownership is enforced
- **WHEN** the target row does not belong to the radicador user related to the authenticated gestion user
- **THEN** the system MUST NOT update the row
- **AND** returns a controlled functional error

### Requirement: Safe persistence and boundaries
The implementation MUST keep SQL/data access in repositories, use parameterized `DapperCrudEngine`/`QueryOptions`, and never accept user, alias, plantilla or radicador from body/query.

#### Scenario: Repository update is parameterized
- **WHEN** the repository updates the row
- **THEN** it uses `QueryOptions.UpdateValues` and `QueryOptions.Filters`
- **AND** includes filters for `id_estado_radicado`, `estado = 0`, `id_usuario_radicado` and `system_plantilla_radicado_id_Plantilla`
- **AND** does not require `id_tarea_workflow`, delete documents or call legacy ASMX/WebForms

