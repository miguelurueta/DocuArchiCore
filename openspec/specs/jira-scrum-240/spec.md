# jira-scrum-240 Specification

## Purpose
TBD - created by archiving change scrum-240-contratos-email-service. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-240.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-240

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Email DTO contracts
The system MUST add Email DTO contracts in `MiApp.DTOs/DTOs/Email/Core/` for base send requests, responses and traceability, plus `DTOs/Email/` subfolders for queue, DLQ, webhook and certified evidence.

#### Scenario: DTO contract coverage
- **WHEN** SCRUM-240 is implemented
- **THEN** DTO artifacts include `SolicitudEnvioCorreoDto`, `RespuestaEnvioCorreoDto`, `CorreoDestinatarioDto`, `TrazabilidadCorreoReferenciaDto`, `EmailQueueMessageV1`, DLQ DTOs, webhook DTOs and certified evidence DTOs
- **AND** public DTO properties use PascalCase
- **AND** DTOs do not contain business logic
- **AND** `EmailQueueMessageV1` keeps `MessageId`, `CorrelationId`, `IdEmailOutbox`, `CodigoProceso`, `EntidadNegocio`, `IdEntidadNegocio`, `NumeroRadicado`, `ReferenciaFuncional`, `ProveedorEnvio`, `TipoEnvio`, `RequiereCertificado` and `CreatedAtUtc`.

### Requirement: Email table models
The system MUST add C# table models in `MiApp.Models/Models/Email/` for the manually managed MySQL email tables.

#### Scenario: Model contract coverage
- **WHEN** SCRUM-240 is implemented
- **THEN** model artifacts include `RaEmailProveedor`, `RaEmailTipoEnvio`, `RaEmailEstadoCatalogo`, `RaEmailProceso`, `RaEmailOutbox`, `RaEmailIdempotencia`, `RaEmailEstado`, `RaEmailDlq` and `RaEmailEvidenciaCertificada`
- **AND** every model declares the expected table mapping with `[Table]`
- **AND** every model declares a primary key with `[Key]`
- **AND** models do not contain business logic or executable SQL.

### Requirement: No database migration in SCRUM-240
SCRUM-240 MUST NOT create executable SQL scripts, migrations or physical MySQL tables.

#### Scenario: Database ownership remains manual
- **WHEN** the implementation is reviewed
- **THEN** no migration or executable DDL artifact is added
- **AND** documentation states that the DBA/developer creates the physical tables manually from the official DDL.

### Requirement: Email traceability and idempotency baseline
The email contracts MUST preserve distributed traceability and idempotency fields for future queue, worker, provider, webhook and DLQ tickets.

#### Scenario: Distributed traceability fields are present
- **WHEN** DTOs and models are reviewed
- **THEN** primary records support `codigo_proceso`, `entidad_negocio`, `id_entidad_negocio`, `numero_radicado`, `referencia_funcional`, `message_id` and `correlation_id`
- **AND** contracts distinguish `MessageId` as the technical email identifier from `CorrelationId` as distributed traceability
- **AND** idempotency is represented by `IdempotencyKey` or the corresponding table model field.

### Requirement: UTC date semantics
Email DTOs and models MUST document and model all date/time fields as UTC.

#### Scenario: Date fields are UTC
- **WHEN** date/time fields such as `CreatedAt`, `UpdatedAt`, `SentAt`, `DeliveredAt`, `FailedAt`, `LockedAt`, `NextAttemptAt`, `ReprocesadoAt`, `EventTime`, `FechaEnvio`, `FechaEntrega`, `FechaApertura` or `FechaEstampadoLegal` are introduced
- **THEN** the field name or documentation makes UTC semantics explicit
- **AND** implementation avoids `DateTime.Now`.

### Requirement: Documentation for Email dispatch contracts
The system MUST document SCRUMCORE-EMAIL-240 under `Docs/EmailDispatch/SCRUMCORE-EMAIL-240/`.

#### Scenario: Documentation package exists
- **WHEN** SCRUM-240 is ready for publish
- **THEN** documentation includes architecture, detailed implementation, tests, observability and metadata artifacts
- **AND** documentation covers distributed semantics, versioning, runtime validations, legal evidence rules, DLQ rules and compatibility with SCRUMCORE-EMAIL-02 through SCRUMCORE-EMAIL-10.

