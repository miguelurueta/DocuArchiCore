# jira-scrum-405 Specification

## Purpose
TBD - created by archiving change scrum-405-lista-documentos-radicado-opreraciones. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-405.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-405

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Detailed final technical flow
The implementation MUST deliver a technical flow diagram that corresponds to the final compiled code and covers Cliente, Controller, Service, Repository and Respuesta without inventing participants or behavior.

#### Scenario: Reviewer traces the successful operation
- **WHEN** a reviewer follows the main path in the technical flow
- **THEN** every block identifies the exact implemented class or interface, method, typed parameters and return, validations, security, business rules, repository filters and response result

#### Scenario: Reviewer traces conditional and error paths
- **WHEN** the implementation branches by authenticated context, permission, resource ownership, resolver result, scope or repository outcome
- **THEN** the diagram represents each implemented decision, alternative path and terminal HTTP status with its functional error code when one exists

#### Scenario: Documentation is reconciled at completion
- **WHEN** code, dependency injection and tests are finalized
- **THEN** the diagram is updated in the same change, references the supporting repository paths and contains no provisional or unverifiable implementation claims

### Requirement: Separate operational query boundary
The system MUST expose `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query` as an authenticated operational policy boundary while preserving `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` as CONSULTA with `documentsOnly` and no mutation capabilities.

#### Scenario: CONSULTA remains fail closed
- **WHEN** any client calls the existing CONSULTA query with an operational source or delete metadata
- **THEN** the backend keeps the effective source as CONSULTA, returns no delete capability and does not execute mutations

#### Scenario: Operational client queries a supported context
- **WHEN** an authenticated client supplies a complete RADICACION or WORKFLOW resolution context
- **THEN** the backend resolves and revalidates the canonical cabinet and ENLASE field before invoking the shared listing repository

### Requirement: Backend-owned operational context
The operational API MUST derive identity and database aliases exclusively from JWT claims and MUST treat source module, cabinet, field, radicado, route and task received from the browser as untrusted context requiring normalization or verification.

#### Scenario: Context mismatch or ambiguity
- **WHEN** supplied context conflicts with the unique canonical context
- **THEN** the operation fails with HTTP 409 and `GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT` without selecting an arbitrary candidate

#### Scenario: Resource is absent or forbidden
- **WHEN** the canonical resource does not exist the API returns HTTP 404, and when the authenticated identity lacks access it returns HTTP 403

### Requirement: Shared listing core
The operational API MUST reuse the existing `IListaDocumentosRadicadosRepository`, row/table DTOs and Dynamic UI construction without duplicating repository SQL, the complete service, workbench, mapper or viewer.

#### Scenario: Repository returns no rows
- **WHEN** the canonical query succeeds with no matching documents
- **THEN** the API returns a successful empty Dynamic UI result distinct from an infrastructure failure

### Requirement: Row capabilities are fail closed
The operational response MUST calculate `CanDelete` independently for every document using authenticated identity, canonical context and the effective delete policy; syntactic presence of IDs or browser-provided metadata MUST NOT grant capability.

#### Scenario: Capability cannot be proven
- **WHEN** preauthorization cannot safely evaluate a row or any required condition fails
- **THEN** that row contains `CanDelete=false` and does not advertise usable delete metadata

#### Scenario: Delete is invoked after listing
- **WHEN** a client invokes the existing specialized DELETE endpoint
- **THEN** the DELETE pipeline revalidates all restrictions and does not trust the earlier `CanDelete` result

### Requirement: Stable operational errors
The operational API MUST return sanitized `AppResponses<T>` errors with a functional `Code`, safe `UserMessage` and `requestId`.

#### Scenario: Operational query fails
- **WHEN** validation, authorization, resolution, scope or infrastructure fails
- **THEN** the response uses the implemented mapping among HTTP 400, 403, 404, 409, 422 and 500 and never exposes raw SQL, paths, secrets, JWT data or stack traces

### Requirement: Frontend integration contract without React changes
The backend documentation MUST describe separate CONSULTA and operational integration contracts so a future frontend change can select the endpoint by screen intent rather than by a manipulable source field alone. This change MUST NOT modify `DocuArchiCore.react`.

#### Scenario: Consumers are documented for later integration
- **WHEN** the technical documentation classifies Gestión de Respuesta, Radicación and Consulta Previa
- **THEN** it records the intended endpoint and required context without changing React code or claiming that frontend integration is already implemented

### Requirement: Real end-to-end certification
Completion MUST include live API E2E evidence using real login/JWT, deployed backend, Services, Repository and MySQL; mocks, in-memory repositories and direct service calls do not satisfy this requirement. UI E2E is outside this change because React must not be modified.

#### Scenario: E2E environment is unavailable
- **WHEN** the required real environment or safe disposable delete fixture is unavailable
- **THEN** the change remains blocked for E2E certification and no partial or mocked execution is reported as passing

