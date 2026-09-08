# jira-scrum-311 Specification

## Purpose
TBD - created by archiving change scrum-311-servicio-oficce-extraccion. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-311.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-311

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Internal Office extraction service
The system MUST provide an internal `IOfficeExtractionService` that extracts text from a safe physical path supplied by Document Processing without creating a public Office API.

#### Scenario: Supported Office file extracts text
- **WHEN** a caller invokes `ExtractAsync` with a valid `.docx`, `.xlsx`, `.txt`, `.csv` or `.tsv` path
- **THEN** the service resolves Office configuration, creates an `ra_office_job`, extracts text with the matching provider, validates quality, persists `plain_text.txt`, writes `ra_office_artifact`, writes `ra_office_text_chunk` rows and completes the job as `ready`

#### Scenario: Unsupported extension is controlled
- **WHEN** a caller invokes `ExtractAsync` with an unsupported extension
- **THEN** the result uses status `unsupported` and error code `OFFICE_UNSUPPORTED_EXTENSION`

### Requirement: Office results remain separate from OCR
Office extraction MUST persist Office results only through `ra_office_*` structures and MUST NOT invoke OCR when Office text is valid.

#### Scenario: Plain text artifact is persisted
- **WHEN** extracted text passes quality validation
- **THEN** the full text is written to an internal `plain_text.txt` artifact and chunked in `ra_office_text_chunk`
- **AND** `ra_office_job.text_length` stores only metadata, not the full text
- **AND** no `ra_ocr_*` structure is used

### Requirement: Legacy conversion failure is operational
Legacy Office formats MUST return controlled operational states when LibreOffice is unavailable.

#### Scenario: Legacy converter unavailable
- **WHEN** a `.doc`, `.rtf`, `.xls` or `.ppt` file requires conversion and the converter is not available or not enabled
- **THEN** the result uses status `converter_unavailable` and error code `OFFICE_LEGACY_CONVERTER_UNAVAILABLE`

### Requirement: Text quality gate
The system MUST prevent `ready` status when extracted text is empty, corrupt or not useful for indexing.

#### Scenario: Low quality text
- **WHEN** extraction returns empty or binary-looking text
- **THEN** the job is completed with status `low_quality`
- **AND** the result includes error code `OFFICE_TEXT_QUALITY_LOW`

