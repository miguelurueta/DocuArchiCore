# jira-scrum-320 Specification

## Purpose
TBD - created by archiving change scrum-320-api-contador-radicados-pendientes. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-320.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-320

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: API contador liviano de radicados pendientes
The system MUST expose `GET /api/radicacion/pendientes/contador` to return only the count of pending radicados for the authenticated user.

#### Scenario: Usuario con pendientes
- **WHEN** an authenticated user with claim `defaulalias` and numeric claim `usuarioid` calls the endpoint
- **THEN** the API resolves the related radicador user and default radicacion plantilla
- **AND** counts `ra_rad_estados_modulo_radicacion.estado = 1`
- **AND** returns `AppResponses<RadicacionPendientesContadorDto>` with `TotalPendientes > 0`

#### Scenario: Usuario sin pendientes
- **WHEN** the count query returns zero rows pending
- **THEN** the API returns `success=true`
- **AND** `TotalPendientes = 0`
- **AND** no functional error is returned

#### Scenario: Estado activo no cuenta como pendiente
- **WHEN** radicados exist in `estado = 0`
- **THEN** they MUST NOT increment `TotalPendientes`
- **AND** only `estado = 1` rows are counted

### Requirement: Seguridad y contrato del contador
The contador endpoint MUST use authenticated claim-derived context and MUST NOT accept user, alias, plantilla, or radicador identifiers from query or body.

#### Scenario: Claims invalidos
- **WHEN** `defaulalias` is missing, `usuarioid` is missing, or `usuarioid` is not numeric
- **THEN** the controller returns a controlled `BadRequest`
- **AND** the response includes functional code, user message, and requestId

#### Scenario: Error repository
- **WHEN** the repository fails or throws
- **THEN** the public response is sanitized
- **AND** no raw SQL, token, password, connection string, stack trace, or document content is exposed

### Requirement: Persistencia con conteo directo
The repository MUST perform a direct database count using `DapperCrudEngine` and `QueryOptions`.

#### Scenario: Query parametrizada
- **WHEN** repository builds the query
- **THEN** it uses `COUNT(*) AS TotalPendientes`
- **AND** filters `estado = @estado`, `id_usuario_radicado = @idUsuarioRadicacion`, and `system_plantilla_radicado_id_Plantilla = @idPlantilla`
- **AND** dynamic values are supplied through `RawParameters`
- **AND** it does not load full pending rows to count

