# jira-scrum-340 Specification

## Purpose
TBD - created by archiving change scrum-340-actualizacion-api-fecha-limite. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-340.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-340

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Fecha limite de respuesta supports optional base date
The existing endpoint `GET /api/tramite/tramites/solicitaFechaLimiteRespuesta` MUST accept an optional query parameter `fechaBase` in `yyyy-MM-dd` format and preserve the current behavior when it is omitted.

#### Scenario: Existing request without fechaBase remains compatible
- **WHEN** frontend calls `GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1`
- **THEN** the controller validates claim `defaulalias`
- **AND** delegates to `IFechaLimiteRespuestaService.SolicitaFechaLimiteRespuesta(idTipoTramite, defaultDbAlias, null)`
- **AND** the service calculates from `_todayProvider().Date`
- **AND** the response remains `AppResponses<FechaLimiteRespuestaDto>`.

#### Scenario: Request with fechaBase calculates from that date
- **WHEN** frontend calls `GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1&fechaBase=2026-07-16`
- **THEN** the service calculates the due date from `2026-07-16`
- **AND** the first possible counted business day is `2026-07-17`
- **AND** weekends and active holidays are excluded.

#### Scenario: Invalid tramite id returns validation error
- **WHEN** the service receives `idTipoTramite <= 0`
- **THEN** it returns `success = false`
- **AND** the error field identifies `idTipoTramite`
- **AND** no repository is called.

#### Scenario: No configured vencimiento returns empty success
- **WHEN** `numero_dias_vence <= 0` or there is no configured vencimiento for the resolved plantilla and tipo tramite
- **THEN** the endpoint returns `success = true`
- **AND** `data = null`.

### Requirement: Business day calculation preserves legacy rules
The service MUST preserve the legacy business-day calculation from radicacion/tramite by resolving the default plantilla, reading `numero_dias_vence`, reading active holidays, and adding only business days.

#### Scenario: Weekends are skipped
- **WHEN** the calculation crosses Saturday or Sunday
- **THEN** those days are not counted as vencimiento days.

#### Scenario: Active holidays are skipped
- **WHEN** `ListaDiasFeriadosTramiteRepository` returns an active holiday date
- **THEN** that date is not counted as a vencimiento day.

### Requirement: Existing architecture boundaries are preserved
The implementation MUST update only existing classes and MUST NOT create a parallel controller, service, repository or SQL path.

#### Scenario: Controller boundary
- **WHEN** the controller handles the request
- **THEN** it performs HTTP/claim validation only
- **AND** it contains no SQL
- **AND** it does not call repositories directly
- **AND** it delegates to the service.

#### Scenario: Repository boundary
- **WHEN** the change is implemented
- **THEN** the existing repositories remain unchanged unless a failing test proves a gap
- **AND** no new repository is created.

### Requirement: Errors are sanitized
The service MUST NOT expose raw exception messages, stack traces, SQL, paths or secrets in `AppResponses` returned to frontend.

#### Scenario: Unexpected exception
- **WHEN** an unexpected exception occurs while calculating fecha limite
- **THEN** the service returns `success = false`
- **AND** `message` is `Error calculando fecha limite de respuesta`
- **AND** `errors[]` does not include the raw `Exception.Message`.

