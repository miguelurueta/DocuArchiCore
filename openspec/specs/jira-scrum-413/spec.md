# jira-scrum-413 Specification

## Purpose
TBD - created by archiving change scrum-413-actualizacion-contrato-guardar-editor. Update Purpose after archive.
## Requirements
### Requirement: Resolve exposes coherent template metadata

The system MUST return the real template definition and version used by the editor document, without manufactured defaults.

#### Scenario: Existing document
- **WHEN** an active document exists for `contextCode + entityId`
- **THEN** resolve returns `mode=existing`, the positive persisted `documentId`, and the persisted `TemplateId`/`TemplateVersion`
- **AND** it returns the persisted HTML and images

#### Scenario: Initial document
- **WHEN** no document exists and initial content resolves a template
- **THEN** resolve returns `documentId=null`, the real positive template definition ID and the actual version used for the HTML

#### Scenario: Document without template
- **WHEN** the context legitimately produces a document without a template
- **THEN** both `templateDefinitionId` and `templateVersion` are `null`

#### Scenario: Partial or unresolved template
- **WHEN** only one member of the template pair exists or its definition cannot be resolved
- **THEN** the operation fails with `GD_EDITOR_TEMPLATE_RESOLUTION_INVALID`
- **AND** it never returns `0` or assumes `1`

### Requirement: Full-save uses trusted audit identity

The system MUST derive the audit actor from the authenticated `usuarioid` claim and MUST NOT trust audit fields in the request body.

#### Scenario: Create
- **WHEN** an authenticated actor creates a document
- **THEN** both `CreatedBy` and `UpdatedBy` equal the normalized `usuarioid`

#### Scenario: Update
- **WHEN** an authenticated actor updates an existing document
- **THEN** the persisted creator is preserved and only `UpdatedBy` changes to the actor

#### Scenario: Malicious body
- **WHEN** the body supplies different `createdBy` or `updatedBy` values
- **THEN** those values are ignored

#### Scenario: Missing actor
- **WHEN** `usuarioid` is missing or invalid
- **THEN** the controller rejects the write before calling the service

### Requirement: Full-save preserves context and template integrity

The system MUST keep document, context and images atomic and MUST prevent a known document ID from updating a different context.

#### Scenario: Omitted metadata on update
- **WHEN** an update omits both template fields
- **THEN** the service preserves the persisted template pair

#### Scenario: Unauthorized template change
- **WHEN** an update sends a different template pair
- **THEN** it fails with `GD_EDITOR_TEMPLATE_CHANGE_FORBIDDEN`

#### Scenario: Context mismatch
- **WHEN** `documentId` does not belong to `contextCode + entityId`
- **THEN** it fails before writing with `GD_EDITOR_DOCUMENT_CONTEXT_MISMATCH`

#### Scenario: Successful save
- **WHEN** all document, context and image operations succeed
- **THEN** the transaction commits and the response contains non-null data with `documentId > 0`

#### Scenario: Partial failure
- **WHEN** any document, context or image operation fails
- **THEN** the transaction rolls back and the response exposes a sanitized functional error

### Requirement: Stable API and error contract

The system MUST keep the public routes, JWT authorization, camelCase payload, `AppResponses<T>` envelope and cancellation support.

#### Scenario: JSON serialization
- **WHEN** the resolve DTO is serialized with the web JSON policy
- **THEN** the fields are named `documentId`, `templateDefinitionId` and `templateVersion`

#### Scenario: Functional failure
- **WHEN** resolve or full-save fails
- **THEN** the response includes safe `Code`, `UserMessage`, `meta.Status` and `meta.RequestId`
- **AND** no raw exception, SQL, path, token, connection or document content is returned

