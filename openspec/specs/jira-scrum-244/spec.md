# jira-scrum-244 Specification

## Purpose
TBD - created by archiving change scrum-244-api-rest-controller-email-service. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-244.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-244

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

#### Scenario: Existing implementation differs from the baseline
- **WHEN** refinement identifies an error-helper, logging, telemetry or DI difference from the original requirements
- **THEN** design and tasks MUST record the difference and require architectural resolution or an explicit traceable exception before publication
- **AND** describing existing behavior MUST NOT be treated as proof that the baseline has been satisfied

### Requirement: Authorized dispatch endpoint
The API MUST expose POST /api/correo/enviar through ControladorCorreo with ApiController and Authorize attributes, receiving SolicitudEnvioCorreoDto and CancellationToken and returning Task<ActionResult<AppResponses<RespuestaEnvioCorreoDto>>>.

#### Scenario: Valid request reaches the service
- **WHEN** the host accepts authentication and binding and controller validations succeed
- **THEN** EnviarAsync MUST invoke IServiceDespachoCorreo.SolicitarEnvioAsync with the request, the trimmed trusted alias, the trusted positive company identifier and the same cancellation token
- **AND** the controller MUST NOT execute SQL, access repositories directly, publish queue messages or send email itself

#### Scenario: Service method is not an additional HTTP endpoint
- **WHEN** the service inventory includes ConsultarEstadosAsync
- **THEN** documentation MUST distinguish that method from the single endpoint exposed by this controller

### Requirement: Trusted alias and company context
The controller MUST obtain defaultDbAlias exclusively from the defaulalias claim and idEmpresa exclusively from the emp claim, using IClaimValidationService.ValidateClaim<string>.

#### Scenario: Alias is missing or whitespace
- **WHEN** alias validation fails or its value is whitespace
- **THEN** the controller MUST return HTTP 401 with EMAIL_ALIAS_REQUIRED and MUST NOT invoke the dispatch service

#### Scenario: Company is missing or invalid
- **WHEN** alias is valid but emp is missing, cannot be parsed as int or is not positive
- **THEN** the controller MUST return HTTP 401 with EMAIL_COMPANY_REQUIRED and MUST NOT invoke the dispatch service

### Requirement: Controller input validation order
The controller MUST validate request presence and header CRLF before validating defaulalias and emp, and MUST check cancellation before invoking the service.

#### Scenario: Null request passed to the action
- **WHEN** the action receives null
- **THEN** it MUST return HTTP 400 with EMAIL_REQUEST_INVALID without calling claims or the dispatch service

#### Scenario: Header injection is detected
- **WHEN** CodigoProceso, EntidadNegocio, IdEntidadNegocio, CorrelationId, IdempotencyKey, FromEmail, Subject, NumeroRadicado or ReferenciaFuncional contains CR or LF
- **THEN** the action MUST return HTTP 400 with EMAIL_CRLF_INVALID without invoking the dispatch service
- **AND** documentation MUST identify recipient/content validation as a service responsibility

### Requirement: Host and business validation boundaries
The endpoint MUST declare a request size limit of 512000 bytes and documentation MUST distinguish host validation, DTO required/DataAnnotations and service business validation.

#### Scenario: Host rejects authentication, binding or request size
- **WHEN** a request is rejected before EnviarAsync executes
- **THEN** documentation MUST NOT guarantee the action's AppResponses envelope for that host response
- **AND** HTTP 413 MUST be documented as a possible host response rather than a response explicitly produced by EnviarAsync

#### Scenario: Service supports a generated value but the DTO requires presence
- **WHEN** documenting CorrelationId or IdempotencyKey
- **THEN** documentation MUST describe DTO presence requirements separately from service generation behavior without promising that omitted HTTP fields reach the service

### Requirement: Request correlation metadata
The controller MUST create requestId from the current trace or a generated identifier and obtain externalRequestId from the trimmed x-request-id header, falling back to requestId only when the header is absent.

#### Scenario: Service returns a response
- **WHEN** the service completes with success or an error response
- **THEN** the controller MUST ensure meta and Metadata exist, preserve an existing meta.RequestId, and set meta.Metadata.xRequestId
- **AND** documentation MUST NOT claim xRequestId is passed as a service argument or automatically returned as an HTTP header

#### Scenario: Header is present but empty
- **WHEN** x-request-id is present with an empty or whitespace value
- **THEN** the documented current behavior MUST preserve the trimmed empty value rather than claim a fallback is applied

### Requirement: HTTP response mapping
The controller MUST return HTTP 200 for success=true. For service errors it MUST inspect the first nonblank AppError.Code and map IDEMPOTENCY_CONFLICT to 409, QUEUE or REPOSITORY to 503, INVALID or REQUIRED to 400, and remaining codes to 500, in that order.

#### Scenario: Unmapped sender or process error
- **WHEN** the code is EMAIL_SENDER_NOT_FOUND, EMAIL_SENDER_AMBIGUOUS or EMAIL_PROCESS_NOT_FOUND
- **THEN** documentation MUST reflect current HTTP 500 rather than invent a different mapping

### Requirement: Cancellation and safe action errors
The controller MUST propagate OperationCanceledException and MUST return a safe HTTP 500 EMAIL_CONTROLLER_ERROR response for unexpected exceptions caught by the action.

#### Scenario: Cancellation is requested
- **WHEN** the token is canceled before delegation or a dependency throws OperationCanceledException
- **THEN** cancellation MUST propagate without a fixed HTTP mapping assigned by this action
- **AND** documentation MUST NOT imply that cancellation reverses an already committed dispatch

#### Scenario: Unexpected controller exception
- **WHEN** the action catches an unexpected exception
- **THEN** the generated response MUST include Code, UserMessage and meta.RequestId without returning raw ex.Message
- **AND** documentation MUST state that LogError receives the Exception object and MUST NOT certify sink sanitization without evidence

### Requirement: Dispatch dependency semantics
Documentation MUST reflect the inspected service flow: validate content and recipients, read active catalogs, resolve a unique active company sender, check the stored request key or generated content key, persist outbox/reservation/state atomically and then publish through IServicioColaCorreo.

#### Scenario: Equivalent repeated request
- **WHEN** an existing idempotent dispatch is equivalent
- **THEN** the service result MUST be documented as replay without a second publication, with FueIdempotente=true and the original dispatch state

#### Scenario: New dispatch is published
- **WHEN** persistence and publication succeed
- **THEN** documentation MUST state that this service keeps EN_COLA after publication and does not update ENVIANDO
- **AND** HTTP 200 MUST NOT be described as proof of delivery to the recipient

#### Scenario: Failure after persistence
- **WHEN** the service returns EMAIL_QUEUE_PUBLISH_ERROR
- **THEN** documentation MUST explain persisted=true, recoveryRequired=true and publicationOutcome=unknown
- **AND** it MUST explain that a transport exception does not prove the broker never received the message

### Requirement: Implemented use cases and technical inventory
The documentation MUST identify the five implemented endpoint variants: new dispatch, replay, rejection, technical or uncertain-publication failure, and cancellation. Each MUST describe actors, preconditions, main flow, alternatives, errors, outcomes and participating methods.

#### Scenario: Reviewer checks the inventory
- **WHEN** reading 07-Inventario-Tecnico.md
- **THEN** the reviewer MUST find repository-relative source paths, owning types, exact member names, typed parameters, returns and dependencies for the declared review scope
- **AND** endpoint authorization and input/output DTOs, DTO properties, required/nullability and implemented validation MUST be distinguished
- **AND** fields without applicability MUST state No aplica

### Requirement: Required diagrams and structural correspondence
The documentation test MUST require Diagramas/01-Casos-De-Uso.md, 02-Secuencia.md, 03-Estados.md, 04-Clases.md, 05-Flujo-Tecnico-Completo.md, 06-Flujo-Series-Instrumento.md and 07-Flujo-Tecnico-ASCII.txt through an explicit inventory rather than only discovering existing files.

#### Scenario: Required diagram is missing or Mermaid is invalid
- **WHEN** a required file is absent or a required Markdown diagram has invalid Mermaid syntax
- **THEN** the test MUST fail with the file and reason
- **AND** the ASCII view MUST be required without claiming it has Mermaid syntax

#### Scenario: Code reference or overload differs
- **WHEN** a referenced type/member is absent, belongs to another owner, or has inconsistent parameters or return type
- **THEN** compiler metadata and structural source analysis MUST cause the test to fail with file, symbol and reason, distinguishing overloads
- **AND** the test MUST NOT rely only on textual name matching

#### Scenario: External and conceptual nodes
- **WHEN** a diagram declares an actor, infrastructure boundary or conceptual decision/result
- **THEN** it MUST classify that node explicitly as external_* or concept_*; only those categories are excluded from code resolution
- **AND** code_* nodes and invocation signatures MUST be linked to inventoried code symbols
- **AND** implicit unclassified nodes MUST fail validation

### Requirement: Documentation CI and evidence limits
Existing CI MUST run the documentation contract against submitted documentation and reconstructed dependencies, including when documentation changes reuse previous heavy-validation evidence.

#### Scenario: Submitted diagram was deleted
- **WHEN** the submitted head removes a required diagram that exists in the manifest's older checkout
- **THEN** staging MUST NOT retain the old file and conceal the deletion from the test

#### Scenario: Only local tests have run
- **WHEN** local Node/xUnit tests pass but the submitted CI workflow has not run remotely
- **THEN** tasks and documentation MUST keep remote execution/reconstruction validation pending
- **AND** structural test success MUST NOT be claimed as full behavioral fidelity, all-use-case coverage or an HTTP/database/broker E2E

### Requirement: Traceable publication readiness
Publication MUST require a current architectural review tied to the final code/evidence and consistent PR, sync and orchestration records.

#### Scenario: Historical approval and conflicting current records
- **WHEN** an old approval exists but code, documentation or PR records have changed
- **THEN** tasks MUST keep review renewal and record reconciliation pending instead of treating the old approval as current

#### Scenario: Deferred components
- **WHEN** documenting Worker, providers, recovery, Webhooks, DLQ or attachments outside the reviewed flow
- **THEN** their functional validation MUST be listed as outside scope or pending rather than invented or claimed complete

