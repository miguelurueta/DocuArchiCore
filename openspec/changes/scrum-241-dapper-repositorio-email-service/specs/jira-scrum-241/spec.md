## ADDED Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-241.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-241

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Repository layer scope
SCRUM-241 / SCRUMCORE-EMAIL-02 MUST implement the Repository Layer and the explicitly authorized atomic registration service for Email Dispatch Engine. External sending and HTTP endpoints remain outside this change.

#### Scenario: Repository files are created in canonical route
- **WHEN** implementation is completed
- **THEN** `MiApp.Repository/Repositorio/Email/IRepositorioCorreo.cs` exists
- **AND** `MiApp.Repository/Repositorio/Email/RepositorioCorreo.cs` exists
- **AND** `MiApp.Repository/Repositorio/Email/RepositorioCorreoHealthCheck.cs` exists

#### Scenario: Out of scope components are not implemented
- **WHEN** implementation is reviewed
- **THEN** it does not add email sending, worker, queue producer, Azure ACS integration, Certimail integration, webhook processing or controller/API endpoints

### Requirement: Data access through DapperCrudEngine
All Email Dispatch repository data access MUST use the project standard `DapperCrudEngine` with `QueryOptions`.

#### Scenario: Manual SQL and direct Dapper are absent
- **WHEN** repository code is reviewed
- **THEN** it contains no SQL concatenation or SQL interpolation
- **AND** it contains no direct `QueryAsync`, `ExecuteAsync`, `connection.Query` or `connection.Execute`
- **AND** it does not use Dapper directly outside `DapperCrudEngine`

#### Scenario: Engine capability gap is documented
- **WHEN** `DapperCrudEngine` lacks required write, transaction, UnitOfWork or CancellationToken support
- **THEN** the implementation does not replace the gap with manual SQL
- **AND** technical documentation records the critical debt and required engine extension

### Requirement: Database schema immutability
SCRUM-241 MUST NOT create, alter or drop application tables in deployed environments. Integration tests MAY create and alter their isolated disposable schema to verify rollback and schema rejection.

#### Scenario: Schema changes are not introduced
- **WHEN** changed files are reviewed
- **THEN** no deployment migration or application DDL mutation is added for Email Dispatch
- **AND** test schema and destructive schema checks target only a disposable test database
- **AND** existing table references are documented against `Docs/DataModel/StorageEngine-Tables.md`

### Requirement: Email models align with canonical DDL
Email table models MUST map to the canonical DDL documented in `Docs/DataModel/StorageEngine-Tables.md` when the user explicitly requests model correction.

#### Scenario: Email model columns match DDL
- **WHEN** `MiApp.Models/Models/Email/` is reviewed
- **THEN** model classes map their `[Table]` and `[Column]` attributes to the documented `ra_email_*` table and column names
- **AND** `RaEmailWebhookEvento` exists for `ra_email_webhook_evento`
- **AND** no database DDL or migration is introduced by the model update

### Requirement: AppResponses and repository contracts
Repository operations MUST return the existing `AppResponses<T>` or `AppResponses` contract according to local project conventions, without changing global response contracts.

#### Scenario: Global response contracts remain untouched
- **WHEN** implementation is reviewed
- **THEN** `AppResponses<T>`, `AppError`, `AppMetaBuilder`, `ErrorCatalog`, `ErrorDescriptor` and `ErrorResponseFactory` are not modified unless explicitly required by the ticket

#### Scenario: Repository methods validate inputs
- **WHEN** a repository method receives invalid `defaultDbAlias`, required ids, pagination, filters or null entities
- **THEN** it returns a sanitized application error through the existing response pattern
- **AND** no raw exception, SQL detail or sensitive payload is exposed

### Requirement: CancellationToken support
Every asynchronous repository operation MUST receive and propagate a `CancellationToken` where the underlying engine supports it.

#### Scenario: Async method signatures include cancellation token
- **WHEN** repository interface and implementation are reviewed
- **THEN** asynchronous operations include `CancellationToken cancellationToken`
- **AND** tests cover cancellation behavior or document an engine limitation

### Requirement: Modular dependency injection
Email Dispatch registration MUST be encapsulated in a module extension method.

#### Scenario: DI extension is implemented in canonical API route
- **WHEN** API composition code is reviewed
- **THEN** `DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` exists or is updated
- **AND** it exposes `AddEmailDispatchEngine(IServiceCollection services, IConfiguration configuration)`
- **AND** it registers `IRepositorioCorreo`, `RepositorioCorreo`, `RepositorioCorreoHealthCheck` and required dependencies without duplicate registrations

#### Scenario: Program.cs uses high level module call only
- **WHEN** `Program.cs` is reviewed
- **THEN** it calls `builder.Services.AddEmailDispatchEngine(builder.Configuration)`
- **AND** it does not contain granular wiring for `IRepositorioCorreo`, `RepositorioCorreo` or Email Dispatch health checks

### Requirement: Repository boundary restrictions
Repository code MUST remain a persistence boundary and MUST NOT depend on HTTP concerns.

#### Scenario: Repository has no HTTP context dependency
- **WHEN** repository files are reviewed
- **THEN** they do not use `HttpContext`
- **AND** they do not validate claims
- **AND** they do not log or store secrets, connection strings, tokens, HTML body content, text body content, documentary payloads or evidence contents

### Requirement: Observability and sanitization
Relevant operations MUST propagate safe diagnostic metadata without sensitive content.

#### Scenario: Safe trace fields are available
- **WHEN** repository operation telemetry or returned metadata is reviewed
- **THEN** it includes or propagates safe fields when available: `requestId`, `usuarioId`, `stage`, `durationMs`, `errorCode`, `metaStatus`, `message_id`, `correlation_id`, `codigo_proceso`, `entidad_negocio`, `id_entidad_negocio`, `numero_radicado`, `referencia_funcional` and sanitized `defaultDbAlias`
- **AND** it excludes passwords, connection strings, tokens, access keys, SQL sensitive text, full payloads, full HTML/text bodies and unnecessary recipient personal data

### Requirement: Technical documentation package
The deliverable MUST create or update technical documentation for SCRUMCORE-EMAIL-02.

#### Scenario: Mandatory documentation files exist
- **WHEN** documentation is reviewed
- **THEN** `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/01-Resumen.md` exists
- **AND** `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/02-Cambios-Tecnicos.md` exists
- **AND** `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/03-Arquitectura.md` exists
- **AND** `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/04-Operacion-Observabilidad.md` exists
- **AND** `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/05-Pruebas.md` exists
- **AND** `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/05-Contratos-Api.md` exists
- **AND** `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/06-Documento-Tecnico-Frontend.md` exists
- **AND** `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/METADATA.md` exists

#### Scenario: Documentation includes repository details
- **WHEN** documentation is reviewed
- **THEN** it lists implemented functions, parameters, return types, expected errors, `AppResponses<T>` returned, queried or modified tables, `QueryOptions` per method, validation rules, traceability fields, detected technical debt, architectural decisions, executed tests and operation/diagnostic instructions

### Requirement: API documentation if scope expands
If the implementation creates or changes API/controller behavior, it MUST satisfy the enterprise API contract requirements.

#### Scenario: API remains out of scope
- **WHEN** no controller/API is added or changed
- **THEN** API and frontend documents explicitly state that there is no HTTP contract change in SCRUM-241

#### Scenario: API scope is expanded
- **WHEN** controller/API behavior is added or modified
- **THEN** `DocuArchi.Api/Controllers/Email/CorreoController.cs` uses `[ApiController]`, `[Authorize]`, Swagger/OpenAPI documentation, sanitized errors and `AppResponses<T>` response bodies
- **AND** Mermaid diagrams for use cases, sequence, states and classes are added under the documented route

### Requirement: Focused validation
The deliverable MUST include focused validation evidence proportional to repository and DI impact.

#### Scenario: Required commands are executed or blocked with reason
- **WHEN** final evidence is reviewed
- **THEN** it includes `dotnet build MiApp.Repository/MiApp.Repository.csproj --no-restore`
- **AND** repository-focused tests for Email Repository
- **AND** DI extension method and HealthCheck tests when API composition is changed
- **AND** `openspec validate scrum-241-dapper-repositorio-email-service --strict`
- **AND** any command not executed has a concrete technical reason

### Requirement: Permanent idempotency keys and duplicate conflicts
Email idempotency keys MUST be required, trimmed and limited to 180 normalized characters for lookups and inserts. An inactive row MUST continue reserving its key.

#### Scenario: Invalid input
- **WHEN** a lookup or email/idempotency insert receives an empty or oversized key
- **THEN** it returns a validation error without calling the persistence engine

#### Scenario: Duplicate insert
- **WHEN** MySQL rejects an idempotency insert with error 1062
- **THEN** the engine returns a structured 409 conflict and the repository returns EMAIL_IDEMPOTENCY_DUPLICATE
- **AND** the unique constraint remains the concurrency guarantee regardless of row state

### Requirement: Atomic email registration and replay
The service MUST register outbox and its idempotency row in one transaction and return the original response on replay.

#### Scenario: Concurrent registration
- **WHEN** multiple service calls use the same normalized key
- **THEN** exactly one outbox and one associated idempotency row are committed
- **AND** all successful responses identify the same original email
- **AND** only the winner returns FueIdempotente=false

#### Scenario: Partial insert failure
- **WHEN** either insert fails
- **THEN** neither row is committed
- **AND** a subsequent retry can register successfully

#### Scenario: Inactive original and orphan key
- **WHEN** a registered email or key is inactive
- **THEN** replay returns the original identifier, correlation and current state without another outbox
- **AND** a reserved key with no original email returns EMAIL_IDEMPOTENCY_ORPHAN without writing

#### Scenario: Schema verification on the selected database
- **WHEN** atomic registration starts
- **THEN** the engine verifies both tables are InnoDB and the child key has a full single-column UNIQUE index
- **AND** an incompatible schema returns EMAIL_SCHEMA_INVALID before any insert

#### Scenario: Service composition
- **WHEN** AddEmailDispatchEngine is invoked
- **THEN** IServicioCorreo resolves through scoped dependency injection
- **AND** registering the module twice does not duplicate service or repository registrations
