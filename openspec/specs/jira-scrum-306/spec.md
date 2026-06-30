# jira-scrum-306 Specification

## Purpose
TBD - created by archiving change scrum-306-servicio-ocr-worker-reporte-operativo. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-306.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-306

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: OCR queued jobs are created internally
The system MUST create OCR queued jobs over the existing `ra_ocr_job` model without introducing a parallel queue table.

#### Scenario: Queue request is valid
- **WHEN** an internal consumer requests OCR queue creation with `operationId`, `stableSourceId`, `inputFilePath`, `provider` and `defaultDbAlias`
- **THEN** the system persists an OCR job with status `queued`
- **AND** emits `ocr_job_queued`

#### Scenario: Queue request is invalid
- **WHEN** a required queue parameter is missing
- **THEN** the system rejects the request without creating a job

### Requirement: OCR worker takes jobs idempotently
The worker MUST take only `queued` or `retry_pending` jobs and MUST avoid double processing.

#### Scenario: Queued job is taken
- **WHEN** a worker takes a job with status `queued`
- **THEN** the job moves to `processing`
- **AND** `attempt_count` increases by one
- **AND** `started_at` is set

#### Scenario: Job already processed
- **WHEN** the only available job has status `ready`
- **THEN** the worker does not process it
- **AND** status remains `ready`

### Requirement: OCR worker records final states
The worker MUST record successful, low quality and failed outcomes on `ra_ocr_job`.

#### Scenario: OCR processor returns ready
- **WHEN** the processor returns `ready`
- **THEN** the job is completed with status `ready`
- **AND** confidence, text length, page count and `finished_at` are persisted
- **AND** `ocr_job_completed` is emitted

#### Scenario: OCR processor returns failure
- **WHEN** the processor returns a controlled error
- **THEN** the job is completed with status `failed`
- **AND** `error_code`, `error_message` and `finished_at` are persisted
- **AND** `ocr_job_failed` is emitted

### Requirement: Retry transitions are explicit
The system MUST only schedule retries through explicit operational requests.

#### Scenario: Failed job retry
- **WHEN** an operator requests retry for a job with status `failed`
- **THEN** the job moves to `retry_pending`
- **AND** `ocr_job_retry_scheduled` is emitted

#### Scenario: Ready job retry without force
- **WHEN** an operator requests retry for a job with status `ready` without `ForceRetryReady`
- **THEN** the transition is rejected

#### Scenario: Ready job retry with force
- **WHEN** an operator requests retry for a job with status `ready` with `ForceRetryReady=true`
- **THEN** the job moves to `retry_pending`
- **AND** the action is auditable by requested user and reason

### Requirement: Cancellation is restricted to pending work
The system MUST cancel only jobs that have not started processing.

#### Scenario: Queued job cancellation
- **WHEN** an operator cancels a job with status `queued`
- **THEN** the job moves to `cancelled`
- **AND** `ocr_job_cancelled` is emitted

#### Scenario: Processing job cancellation
- **WHEN** an operator cancels a job with status `processing`
- **THEN** the transition is rejected

### Requirement: Operational OCR report is available internally
The system MUST generate an internal operational report from `ra_ocr_job`.

#### Scenario: Report by range
- **WHEN** a report request includes `DateFrom` and `DateTo`
- **THEN** the report returns totals, status summary, errors by code, provider summary, profile summary, average duration and large document count

### Requirement: No public OCR API is introduced
The system MUST NOT create public OCR controllers, Swagger routes or frontend contracts in SCRUM-306.

#### Scenario: Frontend consumption
- **WHEN** frontend needs OCR worker or operational report data
- **THEN** it must consume a future Document Processing API
- **AND** it must not call internal OCR worker services directly

### Requirement: E2E evidence is real
The E2E evidence MUST execute focused tests and inspect real repository files instead of simulating success.

#### Scenario: E2E worker validation
- **WHEN** the E2E agent runs SCRUM-306 validation
- **THEN** it executes focused OCR worker tests
- **AND** verifies service, repository, DI, documentation and absence of public OCR controller

