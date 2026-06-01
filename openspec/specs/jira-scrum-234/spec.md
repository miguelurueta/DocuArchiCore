# jira-scrum-234 Specification

## Purpose
TBD - created by archiving change scrum-234-implementacion-normalizacion-errores-alm. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The change MUST keep traceability between OpenSpec artifacts and Jira issue SCRUM-234.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens proposal, design, tasks or specs
- **THEN** the artifacts identify Jira issue SCRUM-234 and the storage error normalization scope

### Requirement: Storage error contract compatibility
The storage API MUST preserve the base `AppResponses` response shape while enriching controlled errors with stable metadata.

#### Scenario: Controlled error keeps AppResponses shape
- **WHEN** `POST /api/gestor-documental/almacenamiento` returns a controlled error
- **THEN** the response contains `success`, `message`, `data`, `meta` and `errors`
- **AND** no base property is renamed or removed
- **AND** `success` is `false`
- **AND** `errors` is not null

#### Scenario: Frontend can keep reading user message
- **WHEN** the frontend reads `errors[0].message`
- **THEN** the value is a user-friendly message
- **AND** it does not require parsing the technical `message` field

### Requirement: Technical and user messages are separated
The storage API MUST separate backend technical diagnostics from user-facing messages.

#### Scenario: Validation error separates messages
- **WHEN** a required storage field is missing
- **THEN** `message` contains a concise technical diagnostic with `requestId`
- **AND** `errors[0].Message` contains a clear user-facing message
- **AND** `errors[0].Code` contains a stable `STO-*` code

#### Scenario: Infrastructure error is safe for the user
- **WHEN** DB, filesystem, XML or compensation fails
- **THEN** `errors[0].Message` does not expose internal technical detail
- **AND** `message` remains sanitized
- **AND** the full exception detail is only available in structured logs

### Requirement: Centralized STO error catalog
Storage errors MUST be defined in a centralized catalog instead of being hardcoded across layers.

#### Scenario: Error descriptor is complete
- **WHEN** an implementation or test resolves a `STO-*` code
- **THEN** the descriptor includes code, type, phase, technical message, user message, probable cause, suggested action, HTTP status and `meta.status`

#### Scenario: Duplicate codes are rejected by tests
- **WHEN** catalog tests enumerate all descriptors
- **THEN** no duplicate code exists
- **AND** no descriptor has an empty user message, probable cause or suggested action

### Requirement: Mandatory storage error codes
The implementation MUST provide the minimum official `STO-*` code set for storage errors.

#### Scenario: Minimum codes exist
- **WHEN** catalog tests enumerate descriptors
- **THEN** these codes exist:
  - `STO-VAL-REQUEST-NULL`
  - `STO-AUTH-ALIAS-REQUIRED`
  - `STO-AUTH-USER-UNRESOLVED`
  - `STO-BIZ-FEATURE-DISABLED`
  - `STO-VAL-GABINETE-REQUIRED`
  - `STO-VAL-DOCUMENTOS-REQUIRED`
  - `STO-TMP-ROUTE-REQUIRED`
  - `STO-TMP-FILE-NOT-FOUND`
  - `STO-VAL-CAMPO-OBLIGATORIO`
  - `STO-META-CAMPO-TIPO-INVALIDO`
  - `STO-BIZ-EXTENSION-NOT-ALLOWED`
  - `STO-BIZ-TRD-REQUIRED`
  - `STO-BIZ-EXPEDIENTE-REQUIRED`
  - `STO-DB-TRANSACTION-FAILED`
  - `STO-FS-COPY-FAILED`
  - `STO-XML-WRITE-FAILED`
  - `STO-COMP-PERSISTED`
  - `STO-COMP-FAILED`
  - `STO-UNEXPECTED-ERROR`

### Requirement: Runtime validation returns normalized errors
Runtime validations in the storage use case and controller MUST return normalized `STO-*` responses.

#### Scenario: Null request
- **WHEN** the storage request body is null
- **THEN** the response code is `STO-VAL-REQUEST-NULL`
- **AND** `meta.status` is `validation`

#### Scenario: Missing gabinete
- **WHEN** `nombreGabinete` is empty
- **THEN** the response code is `STO-VAL-GABINETE-REQUIRED`
- **AND** the user message explains that the gabinete must be provided

#### Scenario: Missing documents
- **WHEN** `documentos` is null or empty
- **THEN** the response code is `STO-VAL-DOCUMENTOS-REQUIRED`
- **AND** the user message explains that at least one document is required

#### Scenario: Missing temporary route
- **WHEN** `rutaTemporalId` is empty
- **THEN** the response code is `STO-TMP-ROUTE-REQUIRED`
- **AND** `meta.status` is `validation`

### Requirement: Storage exceptions are mapped safely
StorageEngine exceptions MUST be converted to safe normalized responses.

#### Scenario: Validation pipeline error
- **WHEN** `StorageValidationException` is thrown
- **THEN** each error is mapped to a `STO-*` code when possible
- **AND** legacy codes are not placed inside the user message as free text

#### Scenario: Transaction error
- **WHEN** `StorageTransactionException` is thrown
- **THEN** the response code is `STO-DB-TRANSACTION-FAILED`
- **AND** `meta.status` is `error`

#### Scenario: Physical/XML error
- **WHEN** `StoragePhysicalException` is thrown
- **THEN** the response code is `STO-FS-COPY-FAILED` or `STO-XML-WRITE-FAILED` according to available context
- **AND** physical paths are not exposed

#### Scenario: Unexpected error fallback
- **WHEN** an unhandled exception occurs
- **THEN** the response code is `STO-UNEXPECTED-ERROR`
- **AND** `errors` contains a user-friendly fallback message

### Requirement: Response security sanitization
Storage error responses MUST NOT expose sensitive implementation details.

#### Scenario: Technical details are sanitized
- **WHEN** an exception message contains a physical path, stacktrace, SQL fragment, connection string, token or password
- **THEN** neither `message` nor `errors[].Message` exposes that sensitive content

### Requirement: Frontend meta.status mapping remains stable
The API MUST maintain existing frontend toast semantics through `meta.status`.

#### Scenario: Validation or business warning
- **WHEN** the error is validation or business-related
- **THEN** `meta.status` is `validation` or `business`
- **AND** the response can be shown as warning by the frontend

#### Scenario: Infrastructure error
- **WHEN** the error is DB, filesystem, XML, compensation or unexpected
- **THEN** `meta.status` is `error`
- **AND** the response can be shown as error by the frontend

### Requirement: Upload temporal errors are normalized
Temporary upload endpoints in `AlmacenamientoDocumentalController` MUST use the same storage error normalization rules.

#### Scenario: Invalid upload chunk
- **WHEN** a chunk request is missing `Content-Length` or `X-Total-Chunks`
- **THEN** the response contains a `STO-TMP-*` code
- **AND** the user message is clear and safe

#### Scenario: Upload service fails
- **WHEN** init, status, complete or cancel fails
- **THEN** the response is normalized with `AppResponses`
- **AND** it does not expose raw exception text to the user

### Requirement: Error documentation is audit-ready
Technical documentation MUST describe the official storage error contract and the cause of each code.

#### Scenario: Catalog documentation exists
- **WHEN** documentation is reviewed
- **THEN** `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-234-Catalogo-Codigos-Error-Almacenamiento.md` exists
- **AND** it includes a table with code, type, probable cause, technical message, user message, phase, HTTP, `meta.status` and suggested action

#### Scenario: Frontend documentation exists
- **WHEN** frontend integration documentation is reviewed
- **THEN** it explains how to read `errors[0].message`, `errors[0].code` and `meta.status`
- **AND** it documents warning/error toast behavior

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Missing implementation constraints
- **WHEN** proposal, design or tasks are reviewed
- **THEN** they include route confirmation, interface policy, DI registration if needed, `AppResponses` compatibility, try/catch handling and test requirements

