# jira-scrum-285 Specification

## Purpose
TBD - created by archiving change scrum-285-actualizacion-pagina-anotada-rotate. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-285.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-285

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Preserve PDF page geometry during annotated replacement
The backend MUST preserve the original PDF page geometry when replacing an annotated page.

#### Scenario: Original page has rotation metadata
- **WHEN** `PdfPageReplacementService` replaces a page whose original `GetRotation()` is `90` or `270`
- **THEN** the output page keeps the same rotation
- **AND** the output page keeps the same `GetPageSizeWithRotation()` as the original page

#### Scenario: Original page has page boxes
- **WHEN** the original page has `MediaBox`, `CropBox`, `TrimBox`, `BleedBox` or `ArtBox`
- **THEN** the output replacement page preserves those boxes when present

#### Scenario: Multiple pages have different orientations
- **WHEN** multiple annotated pages are replaced in the same document
- **THEN** each replaced output page preserves its own original geometry independently
- **AND** non-replaced pages remain unchanged

### Requirement: Existing annotated replacement API contract remains stable
The existing annotated replacement endpoint MUST keep its public HTTP contract stable.

#### Scenario: API client sends the existing request
- **WHEN** a client calls `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`
- **THEN** the controller remains `[ApiController]` and `[Authorize]`
- **AND** the response wrapper remains `AppResponses<ReemplazarPaginasPdfAnotadasResponse?>`
- **AND** no request or response field is renamed or removed

### Requirement: PDF replacement observability
The backend MUST expose diagnostic geometry information without logging sensitive document content.

#### Scenario: Replacing an annotated PDF page
- **WHEN** a page replacement is processed
- **THEN** debug logs include page number, original dimensions, annotated dimensions, output dimensions and rotation metadata
- **AND** logs do not include PDF content, passwords or full physical paths

