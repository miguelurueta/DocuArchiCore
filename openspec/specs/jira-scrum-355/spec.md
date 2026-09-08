# jira-scrum-355 Specification

## Purpose
TBD - created by archiving change scrum-355-pruebas-consulta-previa. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-355.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-355

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Consulta Previa controller architecture tests
The system MUST test that the Consulta Previa Radicado HTTP boundary remains thin, secured and typed.

#### Scenario: Controller keeps AppResponses contracts and authorization
- **WHEN** the focal architecture test inspects `ConsultaPreviaRadicadoController`
- **THEN** the controller has `[ApiController]`, `[Authorize]` and route `api/radicacion/consulta-previa`
- **AND** each public endpoint returns `Task<ActionResult<AppResponses<T>>>`
- **AND** each endpoint declares Swagger response metadata for success, validation and technical error statuses
- **AND** the controller does not inject repositories directly

### Requirement: Consulta Previa repository architecture tests
The system MUST test that Consulta Previa repositories keep the approved persistence pattern.

#### Scenario: Repositories use approved data access
- **WHEN** the focal architecture test inspects Consulta Previa repositories
- **THEN** read paths use `IDapperCrudEngine` and `QueryOptions`
- **AND** dynamic filters use parameter containers instead of raw request SQL
- **AND** mutation paths use controlled transactions
- **AND** relation table selection is restricted by backend whitelist

### Requirement: Consulta Previa service structure tests
The system MUST prevent new `.cs` files directly under `MiApp.Services/Service/Radicacion/ConsultaPrevia/`.

#### Scenario: Service root remains only subfolders
- **WHEN** the focal architecture test inspects the Consulta Previa service root
- **THEN** the root contains no direct `.cs` files
- **AND** the expected subfolders `Core`, `Estructura`, `Query`, `Detalle`, `Acciones` and `Errors` exist

### Requirement: Consulta Previa legacy debt tests
The system MUST block WebForms control artifacts from modern Consulta Previa product code.

#### Scenario: Product code excludes legacy WebForms identifiers
- **WHEN** the focal architecture test scans Consulta Previa product files
- **THEN** terms such as `Panel_Val_Radicacion`, `UpdatePanel`, `__doPostBack`, `FindControl`, `CheckBox_val_remplaza` and `CheckBox_val_agrega` are absent from product code
- **AND** those terms may remain only in tests, prompts or documentation that explicitly describe avoided legacy debt

### Requirement: Consulta Previa documentation closeout
The system MUST provide technical documentation that consolidates the quality status of Consulta Previa Radicado.

#### Scenario: Documentation covers contracts, tests and residual risks
- **WHEN** a reviewer opens `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-355-pruebas-consulta-previa/`
- **THEN** it documents endpoints, DTO contracts, service/repository responsibilities, DI, errors, observability, E2E evidence and residual gaps
- **AND** diagrams are present as Mermaid or renderable text

