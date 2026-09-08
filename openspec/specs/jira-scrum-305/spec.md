# jira-scrum-305 Specification

## Purpose
TBD - created by archiving change scrum-305-servicio-ocr-artefactos. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-305.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-305

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: OCR artifacts are registered internally
The system MUST register OCR artifacts in `ra_ocr_artifact` through repository access based on `DapperCrudEngine + QueryOptions`.

#### Scenario: Artifact registration stores controlled metadata
- **WHEN** an internal OCR artifact is stored
- **THEN** the artifact type, internal path, hash, size, mime type and retention policy are persisted
- **AND** the returned descriptor is not publicly addressable

### Requirement: Artifact types are controlled
The system MUST accept only the official artifact types `ocr_pdf`, `pdfa_pdf`, `plain_text`, `quality_report`, `artifact_manifest`, `stdout_log`, `stderr_log`, `normalized_image` and `pdfa_validation_report`.

#### Scenario: Unsupported artifact type
- **WHEN** an artifact store request uses an unsupported type
- **THEN** the store operation is rejected with a functional error code

### Requirement: PDF/A delivery policy is profile driven
The system MUST deliver normal PDF or PDF/A according to the resolved OCR profile and PDF/A validation result.

#### Scenario: PDF/A valid
- **WHEN** `output_pdf_mode` is `pdfa` and a valid `pdfa_pdf` artifact exists
- **THEN** delivery status is `pdfa_ready`

#### Scenario: PDF/A failure with fail job
- **WHEN** PDF/A is requested and validation fails with action `fail_job`
- **THEN** delivery status is `failed`
- **AND** error code is `OCR_PDFA_VALIDATION_FAILED`

#### Scenario: PDF/A failure with alert
- **WHEN** PDF/A is requested and validation fails with action `deliver_pdf_with_alert`
- **THEN** delivery status is `ready_with_alert`
- **AND** alert code is `pdfa_validation_failed`

#### Scenario: PDF/A failure with text only
- **WHEN** PDF/A is requested and validation fails with action `keep_text_only`
- **THEN** delivery keeps only `plain_text` and `quality_report` artifacts

### Requirement: OCR artifact retention is resolved by policy
The system MUST resolve retention decisions for `default`, `success_minimal`, `failure_diagnostic` and `audit_full`.

#### Scenario: Failure diagnostic retention keeps logs
- **WHEN** a failed OCR job uses `failure_diagnostic`
- **THEN** stdout and stderr logs are retained

### Requirement: No public OCR API is introduced
The system MUST NOT create public OCR controllers, public download endpoints or Swagger contracts for direct artifact paths.

#### Scenario: Frontend consumption
- **WHEN** frontend needs OCR artifacts
- **THEN** it must consume a future Document Processing API with safe descriptors
- **AND** it must never receive `InternalPath`

### Requirement: Observability covers artifact and PDF/A events
The system MUST log `ocr_artifact_created`, `ocr_pdfa_requested`, `ocr_pdfa_ready` and `ocr_pdfa_validation_failed` with operation identifiers.

#### Scenario: Artifact created
- **WHEN** an artifact is stored
- **THEN** logs include `operationId`, `stableSourceId`, `ocrJobId`, `artifactType`, hash, size and retention policy

### Requirement: PDF/A E2E does not simulate success
The E2E evidence MUST check the real runtime availability of `ocrmypdf` before claiming complete PDF/A validation.

#### Scenario: OCRmyPDF unavailable
- **WHEN** `ocrmypdf --version` is not available in the environment
- **THEN** the E2E documents that complete PDF/A validation was not executed
- **AND** it does not report a simulated PDF/A success

