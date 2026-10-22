# jira-scrum-426 Specification

## Purpose
TBD - created by archiving change scrum-426-expediente-corregir-control-error. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-426.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-426

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: RQ-01 Compatible additive diagnostics
POST `/api/gestion-expedientes` MUST preserve existing success, validation, public message/error codes, casing and HTTP statuses, while adding safe available Stage, Operation, TechnicalCode and TechnicalDetail only under meta.Metadata for technical failures. errors[].UserMessage MUST remain suitable for the user.

#### Scenario: Existing consumer receives infrastructure failure
- **WHEN** creation fails technically
- **THEN** message and errors[].Code remain EXPEDIENTE_CREATE_FAILED, HTTP remains 500, and Metadata provides safe diagnostic context without changing the displayed user message

### Requirement: RQ-02 Preserve available causes
The repository MUST preserve failed QueryResult causes and available ErrorMessage internally, including lookup and sequence reads. Retention reads MUST preserve their existing public behavior while retaining the internal cause. No raw internal cause MUST be serialized or logged.

#### Scenario: Failed result without a thrown exception
- **WHEN** a Dapper query returns Success=false
- **THEN** the original available cause reaches the application boundary through an internal exception chain and the HTTP response contains controlled diagnostic information

### Requirement: RQ-03 Transaction operation and cleanup context
Creation MUST distinguish opening connection, starting transaction, reading/locking sequence, inserting expediente, updating sequence, audit, XML and commit. Rollback and compensation failures MUST remain separate from the principal failure. A failed commit MUST NOT be reported as proven rollback success.

#### Scenario: Commit fails and cleanup also fails
- **WHEN** rollback or XML compensation fails after a commit error
- **THEN** the diagnostic still identifies commit, safe flags expose secondary failures, and the original cause chain remains available internally

### Requirement: RQ-04 Controlled sanitization before truncation
Diagnostics MUST exclude free provider text, SQL, secrets, absolute paths, traces and personal/document data. Known causes MUST be classified from structured provider fields or exception types, never from message text. Safe controlled output MUST be limited to 300 characters after projection; unknown input MUST receive a useful fallback without fabricated details.

#### Scenario: Sensitive nested provider error
- **WHEN** an exception chain contains secrets, paths, SQL or document data
- **THEN** neither serialized response nor application log includes those values, and available structured classification remains distinguishable

### Requirement: RQ-05 Safe correlated logging
Application logs MUST include requestId, resolved usuarioId where available, stage, operation, technical/public error code, metaStatus and durationMs. They MUST use safe controlled diagnostic context and preserve principal versus secondary failure identity without logging raw exceptions.

#### Scenario: Observable Production failure
- **WHEN** creation fails through the real HTTP pipeline
- **THEN** the response RequestId matches a structured application log containing the same stage, operation and technical code

### Requirement: RQ-06 Correct authorization boundary
Real authorization denials in authorize/scope MUST retain 403. File access denial during XML initialization MUST be reported as infrastructure 500, with its actual transaction operation.

#### Scenario: XML access denied
- **WHEN** the XML initializer raises UnauthorizedAccessException
- **THEN** the response is EXPEDIENTE_CREATE_FAILED with HTTP 500, transaction/initialize-xml metadata, and the existing transaction cleanup is attempted

### Requirement: RQ-07 Existing infrastructure and bounded scope
Implementation MUST follow openspec/context/OPSXJ_BACKEND_RULES.md and ERR-01..08, keep DapperCrudEngine/QueryOptions and existing interfaces/DI, update OpenAPI for the existing route and inspect the actual React consumer. It MUST NOT change schemas, business rules, retention, edit endpoint, storage API, IIS configuration or React source.

#### Scenario: Compatibility review
- **WHEN** the change is reviewed
- **THEN** consumer files, existing metadata support, unchanged status resolution and typed error factory are documented with concrete evidence

### Requirement: RQ-08 Executed evidence with explicit limits
Approval MUST require affected builds, focused regression, serialized HTTP Production/no-console tests, known/unknown/result-failure/secondary-cleanup cases, sanitization and correlation evidence. Existing E2E inventory MUST precede any new runner. HTTP with persistence doubles MUST NOT be labeled real-record E2E; historical incident resolution MUST remain unconfirmed without causal reproduction in its own environment.

#### Scenario: Historical environment unavailable
- **WHEN** the original IIS server, account context or deployed consumer cannot be exercised
- **THEN** the limitation is recorded and the historical incident is not declared resolved by metadata alone

