## Purpose

Define the technical observability requirements added by SCRUM-233 for the almacenamiento documental flow, so performance evidence can be gathered without changing the functional API contract.

## Requirements

### Requirement: Performance observability for almacenamiento documental
The system MUST emit structured performance logs for the `POST /api/gestor-documental/almacenamiento` flow without changing the functional API contract.

#### Scenario: Successful almacenamiento request is measured end to end
- **WHEN** a valid almacenamiento request is processed
- **THEN** the system emits `StoragePerf` logs with `durationMs` for controller, use case, orchestrator, validation, metadata, transaction, physical and XML stages
- **AND** the API response contract remains compatible with the current `AppResponses` shape

#### Scenario: Failed almacenamiento request keeps existing error contract
- **WHEN** an almacenamiento request fails due to existing validation, business or infrastructure behavior
- **THEN** the response keeps the existing error mapping and frontend-compatible contract
- **AND** the performance instrumentation does not replace or hide the original error

### Requirement: Mandatory performance correlation
Every almacenamiento performance log MUST include correlation fields that allow grouping measurements by request and business context.

#### Scenario: Performance log includes correlation fields
- **WHEN** any `StoragePerf` or `StoragePerfError` log is emitted
- **THEN** the log includes `requestId`, `stage`, `durationMs`, `nombreGabinete` and `usuarioId` when available at that point
- **AND** the log includes `idAlmacen`, `idExpediente`, `disco` and `carpeta` when those values are available

#### Scenario: Sensitive data is not exposed
- **WHEN** performance logs or API responses are produced
- **THEN** passwords, JWTs, connection strings, stacktraces in responses and full physical paths are not exposed

### Requirement: Critical stage breakdown
The system MUST measure the critical stages required to identify whether p95 latency originates in validation, metadata, transaction, locks, physical storage or XML update.

#### Scenario: Controller and use case stages are measured
- **WHEN** the endpoint processes a request
- **THEN** the logs include measurements for `api.total`, `api.claims`, `api.featureFlag`, `api.useCase`, `usecase.total`, `usecase.basicValidation`, `usecase.ensureUploadCompleted`, `usecase.contextBuild` and `usecase.orchestrator`

#### Scenario: Orchestrator stages are measured
- **WHEN** the orchestrator processes a request
- **THEN** the logs include measurements for `orchestrator.total`, `orchestrator.validation`, `orchestrator.metadata`, `orchestrator.transaction`, `orchestrator.physical` and compensation when compensation is executed

#### Scenario: Validation pipeline is measured by validator
- **WHEN** validation pipeline runs
- **THEN** the system emits a total validation measurement and individual measurements using `validation.{ValidatorName}` for each validator executed

#### Scenario: Transaction and lock stages are measured
- **WHEN** the transaction coordinator runs
- **THEN** the system emits measurements for transaction open, begin, identity reserve, main locks, inserts, updates, XML/index operations, commit and rollback when executed
- **AND** waits around `LockByGabineteAsync`, `LockDiskStatusAsync`, expediente legacy lock and expediente lock are measurable

#### Scenario: Physical and XML stages are measured
- **WHEN** physical storage and expediente XML update run
- **THEN** the system emits measurements for file plan, file copy, XML build, XML write, expediente XML update and XML indice substeps

### Requirement: Instrumentation safety
The instrumentation utility MUST not change business behavior, consume exceptions or introduce new dependencies unless explicitly approved.

#### Scenario: Instrumented action succeeds
- **WHEN** an instrumented action completes successfully
- **THEN** the utility returns the original result
- **AND** emits a duration log

#### Scenario: Instrumented action throws
- **WHEN** an instrumented action throws an exception
- **THEN** the utility emits a `StoragePerfError` log with `durationMs`
- **AND** rethrows the original exception

### Requirement: Evidence from post-instrumentation load run
The change MUST define how to validate the instrumentation with the existing E2E load command and summarize the result by stage.

#### Scenario: Load test evidence is produced
- **WHEN** implementation is complete and the API is available
- **THEN** the operator can run `npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file <inputs.json> --users 20 --iterations 3 --allow-mutations`
- **AND** logs can be summarized by stage with average, p95 and max duration

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Implementation respects backend constraints
- **WHEN** proposal, design, tasks and implementation are reviewed
- **THEN** they preserve route confirmation, interface policy, DI registration, AppResponses/try-catch expectations and test requirements where applicable
