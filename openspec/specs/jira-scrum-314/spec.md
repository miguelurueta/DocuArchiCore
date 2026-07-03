# jira-scrum-314 Specification

## Purpose
TBD - created by archiving change scrum-314-servicio-oficce-integracion. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-314.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-314

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Office routing through Document Processing
Document Processing MUST select the internal Office processor for SCRUM-314 Office extensions and MUST keep PDF/images on OCR/PDF routing.

#### Scenario: Office extension is submitted
- **WHEN** a job is created for `.docx`, `.docm`, `.dotx`, `.dotm`, `.xlsx`, `.xlsm`, `.txt`, `.csv`, `.tsv`, `.doc`, `.rtf`, `.xls` or `.ppt`
- **THEN** the created `ra_docproc_job` uses processor type `OFFICE`
- **AND** OCR is not invoked for a valid Office route

#### Scenario: OCR extension is submitted
- **WHEN** a job is created for `.pdf`, `.png`, `.jpg`, `.jpeg`, `.tif`, `.tiff` or `.bmp`
- **THEN** Document Processing does not select the Office processor

### Requirement: Supported source resolution
Document Processing MUST resolve `temporary-upload`, `stored-document` and internal `physical-path` without requiring Office-specific upload chunks.

#### Scenario: Temporary upload source
- **WHEN** source is `temporary-upload`
- **THEN** the existing storage upload resolver validates completion and ownership before Office receives the final safe file path

#### Scenario: Stored document source
- **WHEN** source is `stored-document`
- **THEN** the service resolves the existing cabinet document physical file through storage metadata/routes
- **AND** the caller is not required to re-upload the file

#### Scenario: Physical path source
- **WHEN** source is `physical-path`
- **THEN** the service rejects non-rooted, missing or out-of-root file paths
- **AND** no external response exposes the physical path

### Requirement: Office processor integration
Document Processing MUST integrate Office through internal services/adapters, not through a public Office endpoint.

#### Scenario: Office job is accepted
- **WHEN** Document Processing selects `OFFICE`
- **THEN** it creates the common job, enqueues or links the `ra_office_job`, stores `processor_job_id`, and returns the common job status URL

#### Scenario: Office artifact reflection
- **WHEN** Office finishes with usable artifacts
- **THEN** Office artifacts are reflected into `ra_docproc_artifact`
- **AND** specialized text chunks remain in `ra_office_text_chunk`, not duplicated in `ra_docproc_artifact`

### Requirement: Office status mapping
Office specialized statuses MUST map into Document Processing common statuses without marking failed or dependency states as ready.

#### Scenario: Terminal Office failure state
- **WHEN** Office returns `failed`, `unsupported`, `low_quality`, `converter_unavailable` or `conversion_failed`
- **THEN** Document Processing records a non-ready common terminal state according to documented policy

### Requirement: Technical documentation
SCRUM-314 MUST have a dedicated technical documentation folder and update the live architecture indexes.

#### Scenario: Documentation review
- **WHEN** a reviewer opens the documentation
- **THEN** `Docs/Architecture/ServicioOfficeExtraction/SCRUM-314-integracion-document-processing-e2e-documentacion/` exists
- **AND** `Docs/Architecture/ServicioDocumentProcessing/README.md` and `Docs/Architecture/ServicioOfficeExtraction/README.md` reference the final integration

