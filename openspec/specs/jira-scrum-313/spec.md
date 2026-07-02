# jira-scrum-313 Specification

## Purpose
TBD - created by archiving change scrum-313-servicio-oficce-worker. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-313.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-313

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Office worker hosted execution
The system MUST provide an Office worker hosted service that runs inside DocuArchi.Api without blocking HTTP requests.

#### Scenario: Worker disabled
- **WHEN** `DocumentProcessing:OfficeWorker:Enabled` is `false`
- **THEN** the hosted service logs a controlled disabled event
- **AND** it does not process queued Office jobs

#### Scenario: Worker enabled
- **WHEN** `DocumentProcessing:OfficeWorker:Enabled` is `true`
- **THEN** the hosted service executes an initial batch at startup
- **AND** it repeats execution every `PollIntervalSeconds`
- **AND** it processes at most `MaxBatchSize` jobs per batch

#### Scenario: Missing default database alias
- **WHEN** the worker configuration has an empty `DefaultDbAlias`
- **THEN** the iteration is skipped with a controlled warning
- **AND** DocuArchi.Api remains running

### Requirement: Office queue, retry and cancellation
The system MUST support queued Office jobs, explicit retry and safe cancellation through internal services and repository operations.

#### Scenario: Queue Office job
- **WHEN** Document Processing selects processor type `OFFICE`
- **THEN** an Office job is created in `ra_office_job` with status `queued`
- **AND** the global document processing job stores the Office job reference as processor job id

#### Scenario: Atomic job pickup
- **WHEN** an Office worker picks a `queued` or `retry_pending` job
- **THEN** the repository transitions it to `processing` only if the current status is still pending
- **AND** a competing worker cannot process the same job after the atomic update fails

#### Scenario: Explicit retry
- **WHEN** an allowed failed Office job is retried
- **THEN** the status becomes `retry_pending`
- **AND** the retry reason is preserved for audit
- **AND** a `ready` job is not retried unless the request explicitly allows it

#### Scenario: Safe cancellation
- **WHEN** an Office job is `queued` or `retry_pending`
- **THEN** cancellation changes the status to `cancelled`
- **AND** processing jobs are not terminated by killing external processes

### Requirement: Document Processing synchronization
The Office worker MUST synchronize Office results with the common Document Processing model.

#### Scenario: Office success
- **WHEN** an Office job finishes as `ready`
- **THEN** Office artifacts are reflected into `ra_docproc_artifact`
- **AND** the linked `ra_docproc_job` is completed with processor type `OFFICE`
- **AND** a document processing event records the synchronization

#### Scenario: Office failure
- **WHEN** an Office job finishes as `failed`, `low_quality`, `converter_unavailable` or `conversion_failed`
- **THEN** the linked `ra_docproc_job` is not marked successful
- **AND** the failure code and message are propagated to the common job/event model

### Requirement: Office artifact and chunk persistence
The Office worker MUST persist extracted text as an Office artifact and create text chunks when plain text is produced.

#### Scenario: Plain text generated
- **WHEN** the Office processor extracts usable text
- **THEN** it stores `plain_text.txt` through the Office artifact store
- **AND** it registers the artifact in `ra_office_artifact`
- **AND** it creates `ra_office_text_chunk` entries using the Office chunk service

### Requirement: Office operational reports
The system MUST expose internal operational reporting services for Office jobs without adding a new public Office API.

#### Scenario: Summary report
- **WHEN** a caller requests an Office operational report internally
- **THEN** the report includes counts by status, error code, provider and extension
- **AND** it includes average duration and chunk counts when available

#### Scenario: Pending jobs report
- **WHEN** a caller requests pending Office jobs internally
- **THEN** the result includes queued, retry pending and processing jobs with operation id, stable source id, status and error metadata

### Requirement: IIS and deployment configuration
The system MUST include Office worker configuration in application settings and IIS publication artifacts.

#### Scenario: Runtime configuration
- **WHEN** DocuArchi.Api is deployed to IIS
- **THEN** `DocumentProcessing__OfficeWorker__Enabled`, `DefaultDbAlias`, `WorkerUser`, `PollIntervalSeconds` and `MaxBatchSize` are present as managed environment variables
- **AND** deployment documentation lists the same variables

### Requirement: No public Office API
The implementation MUST NOT add a public Office controller for this change.

#### Scenario: Public route review
- **WHEN** the changed API project is reviewed
- **THEN** no new Office controller route exists
- **AND** consumption remains through Document Processing and internal services

