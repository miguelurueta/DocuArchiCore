# jira-scrum-279 Specification

## Purpose
TBD - created by archiving change scrum-279-implementacion-fuentes-provider-radicaci. Update Purpose after archive.
## Requirements
### Requirement: Jira traceability
The change MUST keep traceability to Jira issue SCRUM-279.

#### Scenario: Reviewer opens the change
- **WHEN** a reviewer opens proposal, design, specs or tasks
- **THEN** the artifacts identify Jira issue SCRUM-279 and the RADICACION sources prompt

### Requirement: RADICACION source service boundary
The system MUST provide an internal service boundary for RADICACION Cabinet Index sources so that providers do not access SQL or repositories directly.

#### Scenario: Provider needs TRD sources
- **WHEN** a future RADICACION provider needs inherited TRD fields
- **THEN** it can call a source service abstraction
- **AND** the provider does not know SQL, dynamic table names or legacy table relationships

### Requirement: Expedition source priority
The source resolution MUST prioritize expediente when an expediente is available.

#### Scenario: Expediente source found
- **WHEN** `Expediente.IdExpediente > 0`
- **AND** the expediente source returns TRD fields
- **THEN** the result uses expediente as source
- **AND** document origin is not consulted for TRD authority

#### Scenario: Expediente source not found
- **WHEN** `Expediente.IdExpediente > 0`
- **AND** the expediente source returns NotFound without technical error
- **THEN** the result records a warning
- **AND** document origin fallback MAY be attempted

### Requirement: Document origin fallback
The source resolution MUST use document/radicado origin only when expediente does not provide inherited TRD.

#### Scenario: Document origin found
- **WHEN** expediente is absent or not found
- **AND** document origin can be resolved from AnexoRespuesta, Workflow, Radicado or specialized payload
- **THEN** the source reads allowed TRD fields from the origin cabinet

#### Scenario: Document origin includes document type
- **WHEN** document origin contains `ID_TIPODOCUMENTO` or `TIPODOCUMENTO`
- **THEN** those values are ignored as authority
- **AND** frontend-owned document type remains untouched

### Requirement: Dynamic cabinet safety
Dynamic cabinet reads MUST be protected by metadata validation and parameterized values.

#### Scenario: Cabinet name is invalid
- **WHEN** a source tries to read a dynamic cabinet table with an unknown or unsafe cabinet name
- **THEN** the operation fails before SQL execution
- **AND** the error is classified as configuration/validation failure

#### Scenario: User input values are used
- **WHEN** values such as `IdImagen`, `Radicado` or `IdTareaWorkflow` are used in queries
- **THEN** they are passed as parameters
- **AND** they are not concatenated into SQL

### Requirement: Repository implementation policy
New or adjusted repositories MUST use the project persistence standard.

#### Scenario: Repository is implemented
- **WHEN** a RADICACION source repository is created or adjusted
- **THEN** it uses `DapperCrudEngine + QueryOptions`
- **AND** it returns typed internal models
- **AND** it does not return `AppResponses<T>`
- **AND** it does not contain business precedence rules

### Requirement: Source result states
Source results MUST distinguish successful, not found, warning and technical error states.

#### Scenario: Found with empty fields
- **WHEN** a source reports `Found=true`
- **AND** resolved fields are empty
- **THEN** runtime validation fails

#### Scenario: NotFound and technical error overlap
- **WHEN** a result reports NotFound and technical error at the same time
- **THEN** runtime validation fails

### Requirement: No public API change
SCRUM-279 MUST NOT change public HTTP/API contracts.

#### Scenario: Implementation completes
- **WHEN** sources are implemented
- **THEN** controllers, endpoints, Swagger documents and public JSON contracts remain unchanged

### Requirement: Modular dependency injection
New DI registrations MUST be placed in the official module extension method.

#### Scenario: New source services or repositories are registered
- **WHEN** DI is required
- **THEN** registrations are added to the Storage Engine modular extension
- **AND** concrete `AddScoped`, `AddTransient`, `AddSingleton` or `AddHostedService` registrations are not added directly to `Program.cs`

### Requirement: Documentation and tests
The change MUST include technical documentation and tests proportional to persistence and dynamic SQL risk.

#### Scenario: Documentation is reviewed
- **WHEN** the change is reviewed
- **THEN** documentation exists under `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-279-fuentes-provider-radicacion/`
- **AND** it documents sources, functions, contracts, SQL dynamic risks, tests and observability

#### Scenario: Tests are executed
- **WHEN** validation is performed
- **THEN** build and focal/unit tests cover source priority, dynamic cabinet safety, NotFound vs technical error and frontend-owned document type protection

