# jira-scrum-298 Specification

## Purpose
TBD - created by archiving change scrum-298-agente-resp-context-history-extraccion-o. Update Purpose after archive.
## Requirements
### Requirement: Office text extraction support
The historical response document extraction pipeline MUST extract usable text from supported Office documents without changing the existing administrative API contract.

#### Scenario: DOCX document has extractable text
- **WHEN** `extraer-documentos` processes an indexed `.docx` document with readable text
- **THEN** the document index status becomes `ready`
- **AND** persisted fragments are created in `ra_context_history_document_fragment`
- **AND** the document is not marked `unsupported`.

#### Scenario: Legacy DOC conversion is not configured
- **WHEN** `extraer-documentos` processes a `.doc` document and LibreOffice conversion is disabled or not configured
- **THEN** the document index status becomes `unsupported`
- **AND** the functional code is `CTX_HIST_DOC_LEGACY_DOC_CONVERTER_UNAVAILABLE`
- **AND** no fragments are persisted.

### Requirement: Office extraction safety
The Office extraction implementation MUST NOT execute macros, external links, embedded objects, COM automation or Microsoft Office Interop.

#### Scenario: DOCX is read
- **WHEN** a `.docx` file is extracted
- **THEN** the implementation reads XML content from the package only
- **AND** it does not execute active content.

#### Scenario: XLSX is read
- **WHEN** a `.xlsx` file is extracted
- **THEN** the implementation reads formatted cell values through the existing ClosedXML dependency
- **AND** it applies row, column, sheet and character limits.

### Requirement: Legacy DOC conversion is controlled
Legacy `.doc` conversion MUST be opt-in and bounded by configuration.

#### Scenario: LibreOffice conversion is enabled
- **WHEN** `.doc` conversion is enabled and `LibreOfficeExecutablePath` points to a valid executable
- **THEN** the service runs `soffice` headless with argument-list based process invocation
- **AND** converted artifacts are written only below the configured artifacts root
- **AND** the operation enforces timeout and cleanup policy.

#### Scenario: Conversion fails
- **WHEN** conversion times out or returns no converted file
- **THEN** the document ends in `failed`
- **AND** a sanitized functional error is persisted
- **AND** the batch continues with remaining documents.

### Requirement: Non-consumable states do not keep fragments
Documents ending in `pending_ocr`, `unsupported` or `failed` MUST NOT retain stale fragments.

#### Scenario: Office extraction yields unsupported state
- **WHEN** Office extraction returns `unsupported`
- **THEN** previous fragments for that document context are cleared
- **AND** `fragment_count` is set to `0`.

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Change is reviewed
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they include repo responsibilities, DI registration, AppResponses, observability, test and documentation requirements.

